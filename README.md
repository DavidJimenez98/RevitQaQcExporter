# Revit Batch Export Data - Add-in

## Descripción
Add-in para Autodesk Revit 2025 (.NET Framework 4.8) que permite procesar múltiples archivos RVT en batch y exportar información específica de elementos a un archivo CSV consolidado.

## Características

### Funcionalidad Principal
- ✅ Selección de carpeta con modelos RVT (procesa 50-100 archivos aproximadamente)
- ✅ Selección de carpeta de salida para archivo CSV
- ✅ Procesamiento batch: abre y cierra modelos automáticamente
- ✅ Soporte para modelos colaborados (abre como detached/temporal)
- ✅ Exportación a CSV único con todos los datos
- ✅ Eliminación de registros duplicados
- ✅ Agrupación jerárquica: Category > Family > Type > RVT Link File Name
- ✅ No guarda cambios en los archivos RVT

### Optimización de Memoria
- ✅ Filtros rápidos de Revit (ElementCategoryFilter con LogicalOrFilter)
- ✅ Procesamiento elemento por elemento sin cargar todo en memoria
- ✅ Liberación de memoria después de cada archivo (GC.Collect)
- ✅ Uso de HashSet para evitar duplicados eficientemente
- ✅ Cierre y dispose de documentos después de cada procesamiento

### Datos Exportados
El archivo CSV contiene las siguientes columnas:
1. **Category** - Categoría del elemento
2. **Family** - Nombre de la familia
3. **Type** - Nombre del tipo
4. **RVT Link: File Name** - Nombre del archivo RVT de origen
5. **GEN_FAM_EspecialidadNumero** - Parámetro personalizado
6. **GEN_FAM_EspecialidadCodigo** - Parámetro personalizado
7. **GEN_FAM_Clasificacion** - Parámetro personalizado
8. **Type Mark** - Marca de tipo
9. **GEN_FAM_DescripcionFamilia** - Parámetro personalizado
10. **GEN_FAM_DescripcionTipo** - Parámetro personalizado

### Categorías Procesadas
El add-in procesa las siguientes categorías de elementos:
- Muros (Walls)
- Pisos (Floors)
- Techos (Roofs)
- Puertas (Doors)
- Ventanas (Windows)
- Columnas Estructurales
- Marcos Estructurales
- Cimentaciones Estructurales
- Mobiliario
- Modelos Genéricos
- Columnas Arquitectónicas
- Equipos Mecánicos
- Equipos Eléctricos
- Accesorios de Plomería
- Accesorios de Ductos
- Accesorios de Tuberías
- Sprinklers
- Luminarias
- Bandejas de Cables
- Conduits

## Interfaz de Usuario

### Controles
1. **Carpeta de Modelos RVT**: Botón "Examinar" para seleccionar carpeta con archivos .rvt
2. **Carpeta de Salida CSV**: Botón "Examinar" para seleccionar carpeta donde guardar el CSV
3. **Barra de Progreso**: Muestra el porcentaje de archivos procesados
4. **Log de Procesamiento**: Consola con información detallada del proceso
5. **Botón "Iniciar Proceso"**: Comienza el procesamiento batch

### Nombre del Archivo
El archivo CSV se genera con timestamp: `RevitExport_YYYYMMDD_HHmmss.csv`

## Requisitos Técnicos
- Revit 2022-2026 (configuraciones disponibles)
- .NET Framework 4.8
- Nice3point.Revit.Toolkit
- CommunityToolkit.Mvvm

## Uso
1. Abrir Revit
2. En el ribbon "RevitExportDataBatch", hacer clic en "Execute"
3. Seleccionar la carpeta con los modelos RVT
4. Seleccionar la carpeta de salida para el CSV
5. Hacer clic en "Iniciar Proceso"
6. Esperar a que el proceso complete
7. El archivo CSV estará disponible en la carpeta de salida

## Optimizaciones Implementadas
- **Filtros Rápidos**: Uso de `ElementCategoryFilter` con `LogicalOrFilter` para pre-filtrar elementos
- **Detached Models**: Apertura de modelos colaborados sin conexión a central
- **Memory Management**: Liberación explícita de memoria con GC después de cada archivo
- **No Transactions**: No se realizan transacciones ya que solo se lee información
- **HashSet**: Uso de HashSet para eliminar duplicados con complejidad O(1)
- **Close Without Save**: Cierre de documentos sin guardar cambios

## Estructura del Proyecto
```
RevitExportDataBatch/
├── Application.cs                  # Punto de entrada del add-in
├── Commands/
│   └── StartupCommand.cs           # Comando para abrir la UI
├── Models/
│   └── ElementData.cs              # Modelo de datos para exportación
├── Services/
│   └── BatchProcessorService.cs   # Lógica de procesamiento batch
├── ViewModels/
│   └── RevitExportDataBatchViewModel.cs  # ViewModel MVVM
├── Views/
│   └── RevitExportDataBatchView.xaml     # Interfaz de usuario
└── Converters/
    └── BooleanToVisibilityConverter.cs   # Converter WPF
```

## Notas Importantes
- Los modelos deben estar en formato .rvt
- El add-in no modifica los archivos originales
- Si un parámetro no existe en un elemento, se exporta como cadena vacía
- Los elementos sin tipo válido son ignorados
- Los valores CSV con comas o comillas son escapados correctamente
