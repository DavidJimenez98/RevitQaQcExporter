# Script de Verificación del Add-in
# Ejecutar este script para verificar que el add-in está correctamente instalado

Write-Host "=== VERIFICACIÓN DE INSTALACIÓN DEL ADD-IN ===" -ForegroundColor Cyan
Write-Host ""

# Variables
$addinPath = "$env:APPDATA\Autodesk\Revit\Addins\2025"
$addinFile = "$addinPath\RevitExportDataBatch.addin"
$dllPath = "$addinPath\RevitExportDataBatch\RevitExportDataBatch.dll"

# 1. Verificar archivo .addin
Write-Host "1. Verificando archivo .addin..." -ForegroundColor Yellow
if (Test-Path $addinFile) {
    Write-Host "   ✓ Archivo .addin encontrado" -ForegroundColor Green
    Write-Host "   Ubicación: $addinFile" -ForegroundColor Gray
    
    # Mostrar contenido
    Write-Host ""
    Write-Host "   Contenido del .addin:" -ForegroundColor Gray
    Get-Content $addinFile | ForEach-Object { Write-Host "   $_" -ForegroundColor DarkGray }
} else {
    Write-Host "   ✗ Archivo .addin NO encontrado" -ForegroundColor Red
    Write-Host "   Ejecuta 'Build' en Visual Studio primero" -ForegroundColor Yellow
}

Write-Host ""

# 2. Verificar DLL
Write-Host "2. Verificando DLL del add-in..." -ForegroundColor Yellow
if (Test-Path $dllPath) {
    Write-Host "   ✓ DLL encontrado" -ForegroundColor Green
    Write-Host "   Ubicación: $dllPath" -ForegroundColor Gray
    
    # Verificar fecha de modificación
    $dllInfo = Get-Item $dllPath
    Write-Host "   Fecha de compilación: $($dllInfo.LastWriteTime)" -ForegroundColor Gray
    Write-Host "   Tamaño: $([math]::Round($dllInfo.Length / 1KB, 2)) KB" -ForegroundColor Gray
} else {
    Write-Host "   ✗ DLL NO encontrado" -ForegroundColor Red
}

Write-Host ""

# 3. Verificar dependencias
Write-Host "3. Verificando dependencias..." -ForegroundColor Yellow
$dependencies = @(
    "Nice3point.Revit.Toolkit.dll",
    "Nice3point.Revit.Extensions.dll",
    "CommunityToolkit.Mvvm.dll"
)

foreach ($dep in $dependencies) {
    $depPath = "$addinPath\RevitExportDataBatch\$dep"
    if (Test-Path $depPath) {
        Write-Host "   ✓ $dep" -ForegroundColor Green
    } else {
        Write-Host "   ✗ $dep (faltante)" -ForegroundColor Red
    }
}

Write-Host ""

# 4. Verificar recursos
Write-Host "4. Verificando recursos (iconos)..." -ForegroundColor Yellow
$icon16 = "$addinPath\RevitExportDataBatch\Resources\Icons\RibbonIcon16.png"
$icon32 = "$addinPath\RevitExportDataBatch\Resources\Icons\RibbonIcon32.png"

if (Test-Path $icon16) {
    Write-Host "   ✓ RibbonIcon16.png" -ForegroundColor Green
} else {
    Write-Host "   ⚠ RibbonIcon16.png (opcional - faltante)" -ForegroundColor Yellow
}

if (Test-Path $icon32) {
    Write-Host "   ✓ RibbonIcon32.png" -ForegroundColor Green
} else {
    Write-Host "   ⚠ RibbonIcon32.png (opcional - faltante)" -ForegroundColor Yellow
}

Write-Host ""
Write-Host "=== FIN DE VERIFICACIÓN ===" -ForegroundColor Cyan
Write-Host ""

# 5. Verificar si Revit está ejecutándose
$revitProcess = Get-Process Revit -ErrorAction SilentlyContinue
if ($revitProcess) {
    Write-Host "⚠ ADVERTENCIA: Revit está actualmente ejecutándose" -ForegroundColor Yellow
    Write-Host "  Cierra Revit y vuelve a abrirlo para cargar la última versión del add-in" -ForegroundColor Yellow
} else {
    Write-Host "ℹ Revit no está ejecutándose. Puedes iniciarlo ahora." -ForegroundColor Cyan
}

Write-Host ""
Write-Host "Presiona Enter para cerrar..." -ForegroundColor Gray
Read-Host
