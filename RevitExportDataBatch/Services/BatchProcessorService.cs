using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitExportDataBatch.Models;

namespace RevitExportDataBatch.Services
{
    public class BatchProcessorService
    {
        private readonly UIApplication _uiApplication;
        private readonly HashSet<ElementData> _uniqueData;
        private int _processedFiles;
        private int _totalFiles;

        public BatchProcessorService(UIApplication uiApplication)
        {
            _uiApplication = uiApplication;
            _uniqueData = new HashSet<ElementData>();
        }

        public event EventHandler<string>? ProgressChanged;
        public event EventHandler<int>? PercentageChanged;

        public int TotalFiles
        {
            get => _totalFiles;
            set => _totalFiles = value;
        }

        public int ProcessedFiles => _processedFiles;

        public void InitializeProcessing(int totalFiles)
        {
            _uniqueData.Clear();
            _processedFiles = 0;
            _totalFiles = totalFiles;
            OnProgressChanged($"Se encontraron {_totalFiles} archivos RVT. Iniciando procesamiento...");
        }

        public void ProcessSingleFilePublic(string filePath)
        {
            ProcessSingleFile(filePath);
            _processedFiles++;
            UpdateProgress(filePath);
        }

        public void ExportToCsvPublic(string outputCsvPath)
        {
            ExportToCsv(outputCsvPath);
        }

        public void FinalizeProcessing()
        {
            _uniqueData.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            OnProgressChanged($"Proceso completado. {_processedFiles} archivos procesados.");
            OnPercentageChanged(100);
        }

        public void OnProgressChangedPublic(string message)
        {
            OnProgressChanged(message);
        }

        public void ProcessBatch(string inputFolder, string outputCsvPath)
        {
            _uniqueData.Clear();
            _processedFiles = 0;

            var rvtFiles = Directory.GetFiles(inputFolder, "*.rvt", SearchOption.AllDirectories).ToList();
            _totalFiles = rvtFiles.Count;

            if (_totalFiles == 0)
            {
                OnProgressChanged("No se encontraron archivos RVT en la carpeta seleccionada.");
                return;
            }

            OnProgressChanged($"Se encontraron {_totalFiles} archivos RVT. Iniciando procesamiento...");

            foreach (var rvtFilePath in rvtFiles)
            {
                ProcessSingleFile(rvtFilePath);
                _processedFiles++;
                UpdateProgress(rvtFilePath);
            }

            ExportToCsv(outputCsvPath);

            _uniqueData.Clear();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            OnProgressChanged($"Proceso completado. {_processedFiles} archivos procesados.");
            OnPercentageChanged(100);
        }

        private void ProcessSingleFile(string filePath)
        {
            Document? doc = null;
            try
            {
                OnProgressChanged($"Abriendo: {Path.GetFileName(filePath)}");

                // Verificar que el archivo existe y no está en uso
                if (!File.Exists(filePath))
                {
                    OnProgressChanged($"ERROR: El archivo no existe - {Path.GetFileName(filePath)}");
                    return;
                }

                // Configurar opciones para apertura RÁPIDA y OPTIMIZADA
                var openOptions = new OpenOptions
                {
                    // Detach del modelo central (modelos colaborados)
                    DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets,

                    // NO auditar (más rápido)
                    Audit = false,

                    // Permitir abrir archivos de otros usuarios
                    AllowOpeningLocalByWrongUser = true
                };

                // *** CRÍTICO: Configurar para que NO cargue worksets (vínculos) ***
                // Esto hace que la apertura sea MUY rápida
                var worksetConfig = new WorksetConfiguration(WorksetConfigurationOption.CloseAllWorksets);
                openOptions.SetOpenWorksetsConfiguration(worksetConfig);

                var modelPath = ModelPathUtils.ConvertUserVisiblePathToModelPath(filePath);

                OnProgressChanged($"Intentando abrir documento: {Path.GetFileName(filePath)}");
                doc = _uiApplication.Application.OpenDocumentFile(modelPath, openOptions);

                if (doc == null)
                {
                    OnProgressChanged($"ERROR: No se pudo abrir {Path.GetFileName(filePath)} - documento retornó null");
                    return;
                }

                OnProgressChanged($"✓ Documento abierto exitosamente: {Path.GetFileName(filePath)}");
                OnProgressChanged($"Extrayendo datos de: {Path.GetFileName(filePath)}");

                // Pasar nombre sin extensión .rvt para la columna "RVT Link: File Name"
                var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(filePath);
                ExtractDataFromDocument(doc, fileNameWithoutExtension);

                OnProgressChanged($"✓ Datos extraídos de: {Path.GetFileName(filePath)}");
            }
            catch (Autodesk.Revit.Exceptions.FileAccessException fex)
            {
                OnProgressChanged($"ERROR DE ACCESO al archivo {Path.GetFileName(filePath)}: {fex.Message}");
            }
            catch (Autodesk.Revit.Exceptions.CorruptModelException cex)
            {
                OnProgressChanged($"ERROR: Modelo corrupto {Path.GetFileName(filePath)}: {cex.Message}");
            }
            catch (Autodesk.Revit.Exceptions.InvalidOperationException iex)
            {
                OnProgressChanged($"ERROR: Operación inválida en {Path.GetFileName(filePath)}: {iex.Message}");
            }
            catch (Exception ex)
            {
                OnProgressChanged($"ERROR procesando {Path.GetFileName(filePath)}: {ex.GetType().Name}");
                OnProgressChanged($"Mensaje: {ex.Message}");
                if (ex.InnerException != null)
                {
                    OnProgressChanged($"Inner Exception: {ex.InnerException.Message}");
                }
            }
            finally
            {
                if (doc != null && !doc.IsLinked)
                {
                    try
                    {
                        OnProgressChanged($"Cerrando documento: {Path.GetFileName(filePath)}");
                        doc.Close(false);
                        doc.Dispose();
                    }
                    catch (Exception ex)
                    {
                        OnProgressChanged($"Error al cerrar {Path.GetFileName(filePath)}: {ex.Message}");
                    }
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private void ExtractDataFromDocument(Document doc, string fileName)
        {
            // Obtener TODOS los elementos del modelo
            var collector = new FilteredElementCollector(doc)
                .WhereElementIsNotElementType();

            // Obtener IDs de elementos para procesamiento eficiente
            var elementIds = collector.ToElementIds();

            OnProgressChanged($"Analizando {elementIds.Count} elementos en {fileName}");

            // Cache de tipos ya procesados para evitar búsquedas repetidas
            var processedTypes = new HashSet<ElementId>();
            int processedCount = 0;

            foreach (var elementId in elementIds)
            {
                try
                {
                    var element = doc.GetElement(elementId);

                    if (element == null)
                        continue;

                    // Verificar que NO sea de un vínculo
                    if (element.Document.PathName != doc.PathName)
                        continue;

                    // Filtrar solo elementos con categoría válida
                    if (element.Category == null || element.Category.Id.Value == -1)
                        continue;

                    // *** FILTRO CLAVE: Solo categorías schedulable (Multi-Category Schedule) ***
                    // Excluye: Vistas, Planos, Schedules, RVT Links, CAD, Detail Items, Title Blocks, etc.
                    if (!IsSchedulableCategory(element.Category))
                        continue;

                    var typeId = element.GetTypeId();
                    if (typeId == null || typeId == ElementId.InvalidElementId)
                        continue;

                    // Si ya procesamos este tipo, skip (optimización)
                    if (processedTypes.Contains(typeId))
                        continue;

                    var elementType = doc.GetElement(typeId) as ElementType;
                    if (elementType == null)
                        continue;

                    var elementData = new ElementData
                    {
                        Category = element.Category?.Name ?? "N/A",
                        Family = elementType.FamilyName ?? "N/A",
                        Type = elementType.Name ?? "N/A",
                        RvtLinkFileName = fileName,
                        GEN_FAM_EspecialidadNumero = GetParameterValue(elementType, "GEN_FAM_EspecialidadNumero"),
                        GEN_FAM_EspecialidadCodigo = GetParameterValue(elementType, "GEN_FAM_EspecialidadCodigo"),
                        GEN_FAM_Clasificacion = GetParameterValue(elementType, "GEN_FAM_Clasificacion"),
                        TypeMark = GetParameterValue(elementType, "Type Mark"),
                        GEN_FAM_DescripcionFamilia = GetParameterValue(elementType, "GEN_FAM_DescripcionFamilia"),
                        GEN_FAM_DescripcionTipo = GetParameterValue(elementType, "GEN_FAM_DescripcionTipo")
                    };

                    if (_uniqueData.Add(elementData))
                    {
                        processedTypes.Add(typeId);
                        processedCount++;
                    }
                }
                catch
                {
                    // Ignorar elementos con problemas
                }
            }

            OnProgressChanged($"✓ Extraídos {processedCount} tipos únicos de {fileName}");

            // Limpiar
            elementIds.Clear();
            processedTypes.Clear();
        }

        private bool IsSchedulableCategory(Category category)
        {
            try
            {
                // Filtrar por CategoryType = Model (excluye Annotation, Internal, etc.)
                if (category.CategoryType != CategoryType.Model)
                    return false;

                // Excluir categorías específicas que no son schedulable
                var categoryId = category.Id.Value;

                // Categorías a EXCLUIR (no schedulables):
                var excludedCategories = new[]
                {
                    (long)BuiltInCategory.OST_Views,              // Vistas
                    (long)BuiltInCategory.OST_Sheets,             // Planos/Hojas
                    (long)BuiltInCategory.OST_Schedules,          // Schedules
                    (long)BuiltInCategory.OST_RvtLinks,           // Vínculos de Revit
                    (long)BuiltInCategory.OST_ImportObjectStyles, // Estilos de objetos importados
                    (long)BuiltInCategory.OST_TitleBlocks,        // Bloques de título
                    (long)BuiltInCategory.OST_Viewports,          // Viewports
                    (long)BuiltInCategory.OST_Lines,              // Líneas
                    (long)BuiltInCategory.OST_DetailComponents,   // Componentes de detalle (Detail Items)
                    (long)BuiltInCategory.OST_GenericAnnotation,  // Anotaciones genéricas
                    (long)BuiltInCategory.OST_TextNotes,          // Notas de texto
                    (long)BuiltInCategory.OST_Dimensions,         // Dimensiones
                    (long)BuiltInCategory.OST_Tags,               // Etiquetas
                    (long)BuiltInCategory.OST_Grids,              // Ejes
                    (long)BuiltInCategory.OST_Levels,             // Niveles
                    (long)BuiltInCategory.OST_Matchline,          // Líneas de correspondencia
                    (long)BuiltInCategory.OST_SectionBox,         // Cajas de sección
                    (long)BuiltInCategory.OST_Cameras,            // Cámaras
                    (long)BuiltInCategory.OST_ReferencePoints,    // Puntos de referencia
                    (long)BuiltInCategory.OST_AnalyticalNodes,    // Nodos analíticos
                    (long)BuiltInCategory.OST_Revisions,          // Revisiones
                    (long)BuiltInCategory.OST_RevisionClouds      // Nubes de revisión
                };

                if (excludedCategories.Contains(categoryId))
                    return false;

                // Si tiene parámetros de instancia, es schedulable
                if (category.AllowsBoundParameters)
                    return true;

                return false;
            }
            catch
            {
                return false;
            }
        }

        private string GetParameterValue(Element element, string parameterName)
        {
            try
            {
                var parameter = element.LookupParameter(parameterName);
                if (parameter == null || !parameter.HasValue)
                    return string.Empty;

                return parameter.StorageType switch
                {
                    StorageType.String => parameter.AsString() ?? string.Empty,
                    StorageType.Integer => parameter.AsInteger().ToString(),
                    StorageType.Double => parameter.AsDouble().ToString(CultureInfo.InvariantCulture),
                    StorageType.ElementId => parameter.AsElementId()?.Value.ToString() ?? string.Empty,
                    _ => string.Empty
                };
            }
            catch
            {
                return string.Empty;
            }
        }

        private void ExportToCsv(string outputPath)
        {
            OnProgressChanged("Exportando datos a CSV...");

            var sortedData = _uniqueData
                .OrderBy(d => d.Category)
                .ThenBy(d => d.Family)
                .ThenBy(d => d.Type)
                .ThenBy(d => d.RvtLinkFileName)
                .ToList();

            var csv = new StringBuilder();
            // Header con separador punto y coma (;)
            csv.AppendLine("Category;Family;Type;RVT Link: File Name;GEN_FAM_EspecialidadNumero;GEN_FAM_EspecialidadCodigo;GEN_FAM_Clasificacion;Type Mark;GEN_FAM_DescripcionFamilia;GEN_FAM_DescripcionTipo");

            foreach (var data in sortedData)
            {
                // Datos con separador punto y coma (;)
                csv.AppendLine($"{EscapeCsv(data.Category)};{EscapeCsv(data.Family)};{EscapeCsv(data.Type)};{EscapeCsv(data.RvtLinkFileName)};{EscapeCsv(data.GEN_FAM_EspecialidadNumero)};{EscapeCsv(data.GEN_FAM_EspecialidadCodigo)};{EscapeCsv(data.GEN_FAM_Clasificacion)};{EscapeCsv(data.TypeMark)};{EscapeCsv(data.GEN_FAM_DescripcionFamilia)};{EscapeCsv(data.GEN_FAM_DescripcionTipo)}");
            }

            File.WriteAllText(outputPath, csv.ToString(), Encoding.UTF8);
            OnProgressChanged($"CSV exportado exitosamente: {outputPath}");
            OnProgressChanged($"Total de registros únicos: {sortedData.Count}");
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            // Verificar si contiene punto y coma (;), comillas o saltos de línea
            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n"))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }

            return value;
        }

        private void UpdateProgress(string currentFile)
        {
            var percentage = (_processedFiles * 100) / _totalFiles;
            OnPercentageChanged(percentage);
            OnProgressChanged($"Progreso: {_processedFiles}/{_totalFiles} archivos procesados");
        }

        protected virtual void OnProgressChanged(string message)
        {
            ProgressChanged?.Invoke(this, message);
        }

        protected virtual void OnPercentageChanged(int percentage)
        {
            PercentageChanged?.Invoke(this, percentage);
        }
    }
}
