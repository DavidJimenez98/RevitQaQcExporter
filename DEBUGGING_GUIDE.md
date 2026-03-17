# Guía de Depuración - Revit Export Data Batch

## ✅ Correcciones Realizadas

### 1. **Problema de .NET 8 con System.Windows.Forms**
- ❌ **Antes**: Usaba `System.Windows.Forms.FolderBrowserDialog` (no disponible en .NET 8 sin paquete adicional)
- ✅ **Después**: Implementado `FolderPickerHelper` con `OpenFolderDialog` de WPF (nativo en .NET 8)

### 2. **Problema de Nullability Warnings**
- ✅ Corregidos todos los warnings de nullability en .NET 8
- ✅ Inicialización de campos con valores por defecto
- ✅ Uso de nullable reference types (`?`) donde corresponde

### 3. **API Obsoleta de ElementId**
- ❌ **Antes**: `ElementId.IntegerValue` (obsoleto en Revit 2024+)
- ✅ **Después**: `ElementId.Value` (API actual)

### 4. **Problema de Ribbon Creation**
- ❌ **Antes**: Método `CreatePanel` no encontrado
- ✅ **Después**: Uso correcto de `Application.CreateRibbonPanel()` de UIControlledApplication

## 📋 Verificación del Despliegue

El add-in se despliega automáticamente en:
```
%APPDATA%\Autodesk\Revit\Addins\2025\RevitExportDataBatch.addin
%APPDATA%\Autodesk\Revit\Addins\2025\RevitExportDataBatch\RevitExportDataBatch.dll
```

### Verificar Instalación:
```powershell
# Verificar que el .addin existe
Test-Path "$env:APPDATA\Autodesk\Revit\Addins\2025\RevitExportDataBatch.addin"

# Ver contenido del .addin
Get-Content "$env:APPDATA\Autodesk\Revit\Addins\2025\RevitExportDataBatch.addin"

# Verificar que el DLL existe
Test-Path "$env:APPDATA\Autodesk\Revit\Addins\2025\RevitExportDataBatch\RevitExportDataBatch.dll"
```

## 🐛 Cómo Depurar en Revit

### Paso 1: Configurar Visual Studio
1. En Visual Studio, ve a `Debug` > `Options`
2. Desactiva "Just My Code" (opcional pero recomendado)
3. Asegúrate de que `LaunchRevit=true` esté en el .csproj (ya está configurado)

### Paso 2: Iniciar Depuración
1. Establece breakpoints en los puntos críticos:
   - `Application.OnStartup()` - línea 13
   - `StartupCommand.Execute()` - línea 17
   - `BatchProcessorService.ProcessBatch()` - línea 31

2. Presiona `F5` o `Debug > Start Debugging`
   - Visual Studio compilará y lanzará Revit automáticamente
   - Revit debe cargar con el add-in instalado

### Paso 3: Verificar que el Add-in Cargó
1. Al abrir Revit, busca el tab **"RevitExportDataBatch"** en el ribbon
2. Dentro del tab, busca el panel **"Commands"**
3. Debe aparecer un botón **"Execute"**

### Paso 4: Probar el Add-in
1. Haz clic en el botón "Execute"
2. Debe abrirse la ventana de interfaz
3. Selecciona las carpetas y ejecuta el proceso

## 🔍 Problemas Comunes y Soluciones

### Problema 1: El Tab no aparece en el Ribbon
**Causa**: El add-in no se cargó correctamente

**Solución**:
1. Verifica el archivo de log de Revit:
   ```
   %APPDATA%\Autodesk\Revit\Addins\2025\RevitExportDataBatch.log
   ```
2. Verifica que el .dll no esté bloqueado (Properties > Unblock)
3. Reinicia Revit completamente

### Problema 2: Error al abrir la ventana
**Causa**: UIApplication no se pasó correctamente

**Solución**: Ya está corregido - usamos `UiApplication` del contexto del comando

### Problema 3: No se pueden abrir los archivos RVT
**Causas posibles**:
- Los archivos están corruptos
- No tienes permisos de lectura
- Los archivos están en uso por otra instancia de Revit

**Solución**: El código ya maneja estos errores con try-catch y continúa con el siguiente archivo

### Problema 4: OpenFolderDialog no funciona
**Causa**: `OpenFolderDialog` es relativamente nuevo en WPF

**Alternativa**: Si tienes problemas, puedes usar Ookii.Dialogs.Wpf:
```xml
<PackageReference Include="Ookii.Dialogs.Wpf" Version="5.0.1" />
```

## 📊 Monitoreo de Memoria

El add-in ya implementa gestión de memoria óptima:
- ✅ Liberación de memoria después de cada archivo (`GC.Collect()`)
- ✅ Uso de filtros rápidos de Revit
- ✅ Cierre correcto de documentos
- ✅ HashSet para eliminar duplicados eficientemente

Para monitorear el uso de memoria durante la ejecución:
1. Abre el **Task Manager** (Ctrl+Shift+Esc)
2. Ve a la pestaña "Details"
3. Busca el proceso `Revit.exe`
4. Observa la columna "Memory" mientras se procesan los archivos

## 🚀 Optimizaciones Adicionales (Opcional)

Si necesitas procesar más de 100 archivos, considera:

1. **Procesamiento paralelo limitado** (cuidado con límites de Revit):
```csharp
Parallel.ForEach(rvtFiles, new ParallelOptions { MaxDegreeOfParallelism = 2 }, file => {
    // Cada instancia necesitaría su propia sesión de Revit
});
```

2. **Logging a archivo**:
```csharp
File.AppendAllText("log.txt", $"{DateTime.Now}: {message}\n");
```

3. **Checkpoint saves**:
```csharp
// Guardar CSV parcial cada 10 archivos por seguridad
if (_processedFiles % 10 == 0)
    ExportToCsv($"{outputPath}_checkpoint.csv");
```

## 📝 Notas Importantes

- ✅ El add-in está compilado para **Revit 2025** (.NET 8)
- ✅ También soporta Revit 2022-2026 con diferentes configuraciones
- ✅ No modifica los archivos RVT originales
- ✅ Maneja modelos colaborados (detached mode)
- ✅ Exporta solo registros únicos
- ✅ Orden jerárquico en el CSV

## 🎯 Para Cambiar la Versión de Revit

En Visual Studio, cambia la configuración de build:
- `Debug.R25` - Revit 2025
- `Debug.R24` - Revit 2024
- `Debug.R26` - Revit 2026

El SDK se encarga automáticamente de referenciar las APIs correctas.
