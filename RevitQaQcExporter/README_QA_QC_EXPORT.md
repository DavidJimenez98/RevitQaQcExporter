# Revit QA/QC Raw Data Export Plugin

## DESCRIPCIÓN

Plugin de Revit desarrollado para extraer una base de datos QA/QC cruda y neutral desde modelos de Revit sin calcular KPIs ni aplicar reglas dentro de Revit. Toda la data extraída es procesada externamente en Python, Power BI o sistemas de análisis histórico.

## PRINCIPIOS DE DISEÑO

- **Revit como fuente de datos**: Revit solo extrae información, no calcula indicadores
- **Exportación cruda**: No genera summary, KPIs, ratios ni semáforos
- **Trazabilidad completa**: Cada exportación tiene RunId único y metadata completa
- **Procesamiento externo**: Todo análisis se hace fuera de Revit
- **Read-only**: El plugin no modifica el modelo
- **Arquitectura en capas**: Separación clara entre extracción, exportación y configuración

## ESTRUCTURA DE SALIDA

```
exports/
  {ProjectCode}/
    {Discipline}/
      {ModelName}/
        {RunId}/
          metadata.json
          run.csv
          model.csv
          level_snapshot.csv
          grid_snapshot.csv
          family_catalog.csv
          type_catalog.csv
          type_usage_snapshot.csv
          element_snapshot.csv
          paramvalue_snapshot.csv
          workset_snapshot.csv
          system_snapshot.csv
          material_snapshot.csv
          material_assignment_snapshot.csv
          view_snapshot.csv
          sheet_snapshot.csv
          sheet_view_placement_snapshot.csv
          titleblock_snapshot.csv
          view_template_snapshot.csv
          view_filter_snapshot.csv
          scopebox_snapshot.csv
          warning_snapshot.csv
          link_snapshot.csv
          coordinate_snapshot.csv
          model_metrics_snapshot.csv
          export_log.txt
```

## DATASETS EXPORTADOS

### 1. run.csv
Metadata de la ejecución del export.

### 2. model.csv
Información general del modelo.

### 3. level_snapshot.csv
Todos los niveles con elevaciones y propiedades.

### 4. grid_snapshot.csv
Todos los ejes con propiedades.

### 5. family_catalog.csv
Catálogo de todas las familias (loadable, system, in-place).

### 6. type_catalog.csv
Catálogo de todos los tipos de elementos.

### 7. type_usage_snapshot.csv
Uso de tipos con conteo de instancias.

### 8. element_snapshot.csv
Snapshot de todos los elementos del modelo con categoría, tipo, workset, nivel, fase, sistema, room/space assignment.

### 9. paramvalue_snapshot.csv
Valores de parámetros de elementos (limitado a 10,000 elementos).

### 10. workset_snapshot.csv
Worksets con conteo de elementos.

### 11. system_snapshot.csv
Sistemas MEP con clasificación.

### 12. material_snapshot.csv
Materiales con conteo de uso.

### 13. material_assignment_snapshot.csv
Asignación de materiales a elementos (limitado a 5,000 elementos).

### 14. view_snapshot.csv
Vistas con templates, scope boxes, disciplina, colocación en planos.

### 15. sheet_snapshot.csv
Planos con viñetas y conteo de vistas.

### 16. sheet_view_placement_snapshot.csv
Relación vista-plano.

### 17. titleblock_snapshot.csv
Viñetas colocadas en planos.

### 18. view_template_snapshot.csv
Plantillas de vista con conteo de uso.

### 19. view_filter_snapshot.csv
Filtros de vista con conteo de uso.

### 20. scopebox_snapshot.csv
Scope boxes con conteo de uso.

### 21. warning_snapshot.csv
Todas las advertencias del modelo.

### 22. link_snapshot.csv
Links externos (RVT, DWG, PDF, imágenes).

### 23. coordinate_snapshot.csv
Sistema de coordenadas (base point, survey point, ángulo norte real).

### 24. model_metrics_snapshot.csv
Métricas crudas de conteo (NO es summary de QA/QC).

### 25. metadata.json
Resumen de la exportación con lista de archivos, errores y duración.

## CONFIGURACIÓN EXTERNA

El plugin utiliza un archivo **export_config.json** que debe estar en el mismo directorio que el DLL del plugin.

### Ejemplo de Configuración

```json
{
  "projectCode": "PRJ001",
  "discipline": "Architecture",
  "rulesVersion": "1.0",
  "outputBasePath": "C:\\RevitQAExports",
  "ndiParameters": ["NDI_Status", "NDI_Classification"],
  "generalParameters": ["Comments", "Mark", "Description"],
  "budgetParameters": ["Cost", "Budget_Code"],
  "browserPrintGroupNames": ["PRINT", "CD SET"],
  "officialLevels": ["Level 1", "Level 2"],
  "officialGrids": ["A", "B", "1", "2"],
  "officialWorksets": ["A-Architectural", "S-Structure"],
  "requiredScopeBoxes": ["Building A", "Site"],
  "requiredSheetParameters": ["Sheet Number", "Sheet Name"],
  "criticalWarningIds": []
}
```

Este archivo NO se usa para calcular KPIs, solo para etiquetar o clasificar campos exportados.

## USO

### Desde Revit

1. Abrir un modelo de Revit
2. Ejecutar el comando `ExportQaQcRawDatabaseCommand`
3. El plugin carga la configuración desde `export_config.json`
4. Se solicita carpeta de salida
5. Se ejecuta la exportación completa
6. Al finalizar, se muestra el resumen y se puede abrir la carpeta de salida

### Desde Código

```csharp
// Configuración
var configService = new ConfigurationService();
var config = configService.LoadConfiguration();

// Contexto
var context = new ExportContext(document, config, outputBasePath);

// Servicio principal
var exportService = new RevitQaQcRawExportService(context);
var success = exportService.ExecuteExport();

// Metadata final
var metadata = context.Metadata;
```

## ARQUITECTURA DEL CÓDIGO

### Capas

```
Commands/
  ExportQaQcRawDatabaseCommand.cs       - Comando Revit

Models/
  DTOs/                                  - 24 DTOs de datos
  Configuration/ExportConfiguration.cs   - Modelo de configuración
  Metadata/ExportMetadata.cs            - Modelo de metadata

Services/
  Export/
    ExportContext.cs                    - Contexto centralizado
    CsvExportService.cs                 - Servicio CSV
    JsonExportService.cs                - Servicio JSON
    RevitQaQcRawExportService.cs        - Orquestador principal
  
  Extractors/                           - 24 extractores especializados
    IDataExtractor.cs                   - Interfaz base
    RunExtractor.cs
    ModelExtractor.cs
    LevelsExtractor.cs
    ... (21 extractores más)
  
  Configuration/
    ConfigurationService.cs             - Carga configuración
```

### Flujo de Ejecución

1. **Comando** → Carga configuración
2. **Comando** → Crea `ExportContext`
3. **Comando** → Instancia `RevitQaQcRawExportService`
4. **Servicio** → Orquesta todos los extractores secuencialmente
5. **Extractor** → Extrae datos específicos
6. **Servicio** → Exporta CSV
7. **Servicio** → Exporta metadata.json
8. **Comando** → Muestra resultado al usuario

## DEPENDENCIAS

### NuGet Packages
- **Nice3point.Revit.Toolkit**: Framework base
- **Nice3point.Revit.Api.RevitAPI**: API de Revit
- **System.Text.Json**: Serialización JSON
- **System.Windows.Forms**: FolderBrowserDialog

### Revit API
- Compatible con Revit 2022-2026
- Target Framework: .NET Framework 4.8
- C# 10.0

## TRAZABILIDAD

Todos los snapshots incluyen estos campos:
- `RunId`: Identificador único de la ejecución
- `ModelId`: Identificador del modelo
- `ExportedAtUtc`: Fecha/hora UTC
- `RevitVersion`: Versión de Revit
- `ProjectCode`: Código del proyecto
- `Discipline`: Disciplina
- `ModelName`: Nombre del modelo

Esto permite comparar estados del modelo en el tiempo.

## LIMITACIONES Y OPTIMIZACIONES

- **element_snapshot.csv**: Extrae todos los elementos con categoría
- **paramvalue_snapshot.csv**: Limitado a 10,000 elementos (configurable)
- **material_assignment_snapshot.csv**: Limitado a 5,000 elementos (configurable)

Estas limitaciones previenen archivos CSV masivos y tiempos de exportación excesivos. Pueden ajustarse en el código según necesidad.

## MANEJO DE ERRORES

- Cada extractor captura errores sin detener la exportación completa
- Los errores se registran en `export_log.txt`
- El `metadata.json` incluye conteo de errores y lista de mensajes
- El status final puede ser: `Success`, `CompletedWithErrors`, o `Failed`

## EXTENSIBILIDAD

Para agregar un nuevo dataset:

1. Crear DTO en `Models/DTOs/`
2. Crear extractor en `Services/Extractors/` implementando `IDataExtractor<T>`
3. Registrar el extractor en `RevitQaQcRawExportService.ExecuteExport()`

Ejemplo:

```csharp
public class MyCustomExtractor : IDataExtractor<MyCustomDto>
{
    public string GetOutputFileName() => "my_custom_snapshot.csv";
    
    public List<MyCustomDto> Extract(Document document, ExportContext context)
    {
        var results = new List<MyCustomDto>();
        // Lógica de extracción
        return results;
    }
}
```

## ANÁLISIS EXTERNO

Los CSV exportados son neutrales y están diseñados para:

### Python
```python
import pandas as pd
run = pd.read_csv('run.csv')
elements = pd.read_csv('element_snapshot.csv')
metrics = pd.read_csv('model_metrics_snapshot.csv')

# Análisis QA/QC
total_warnings = metrics['TotalWarnings'].iloc[0]
purge_candidates = types[types['IsPurgeCandidate'] == True]
```

### Power BI
- Importar todos los CSV como tablas relacionadas
- Crear relaciones por RunId, ModelId, ElementId
- Diseñar dashboards con KPIs calculados
- Crear series temporales comparando múltiples runs

### SQL/Data Warehouse
- Importar CSV a tablas staging
- Transformar a modelo dimensional
- Crear vistas materializadas para KPIs
- Histórico de múltiples proyectos y disciplinas

## VERSIÓN

- **Plugin Version**: 1.0.0.0
- **Rules Version**: Configurable en export_config.json
- **Revit API**: 2022-2026

## AUTOR

David Ricardo
Arquitecto Senior de Software especializado en Revit API y C#

## LICENCIA

Este código es propiedad del proyecto y se proporciona como implementación de producción.
