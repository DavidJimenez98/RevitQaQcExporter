# Ejemplos de Análisis QA/QC con Python

Este documento muestra cómo analizar los datos exportados del plugin de Revit usando Python y Pandas.

## Instalación de Dependencias

```bash
pip install pandas numpy matplotlib seaborn openpyxl
```

## 1. Carga de Datos

```python
import pandas as pd
import numpy as np
from pathlib import Path

# Ruta base de exportación
export_path = Path(r"C:\RevitQAExports\exports\PRJ001\Architecture\MyModel\Run_20250101_143025_123")

# Cargar todos los datasets
run = pd.read_csv(export_path / 'run.csv')
model = pd.read_csv(export_path / 'model.csv')
levels = pd.read_csv(export_path / 'level_snapshot.csv')
grids = pd.read_csv(export_path / 'grid_snapshot.csv')
families = pd.read_csv(export_path / 'family_catalog.csv')
types = pd.read_csv(export_path / 'type_catalog.csv')
type_usage = pd.read_csv(export_path / 'type_usage_snapshot.csv')
elements = pd.read_csv(export_path / 'element_snapshot.csv')
parameters = pd.read_csv(export_path / 'paramvalue_snapshot.csv')
worksets = pd.read_csv(export_path / 'workset_snapshot.csv')
views = pd.read_csv(export_path / 'view_snapshot.csv')
sheets = pd.read_csv(export_path / 'sheet_snapshot.csv')
warnings = pd.read_csv(export_path / 'warning_snapshot.csv')
links = pd.read_csv(export_path / 'link_snapshot.csv')
metrics = pd.read_csv(export_path / 'model_metrics_snapshot.csv')
```

## 2. KPIs de Modelado

```python
# KPI 1: Ratio de tipos no utilizados
purge_candidates = type_usage[type_usage['IsPurgeCandidate'] == True]
total_types = len(type_usage)
unused_types = len(purge_candidates)
purge_ratio = (unused_types / total_types) * 100

print(f"Tipos no utilizados: {unused_types}/{total_types} ({purge_ratio:.2f}%)")

# KPI 2: Elementos sin nivel asignado
elements_without_level = elements[elements['LevelId'] == -1]
orphan_ratio = (len(elements_without_level) / len(elements)) * 100

print(f"Elementos sin nivel: {len(elements_without_level)}/{len(elements)} ({orphan_ratio:.2f}%)")

# KPI 3: Ratio de advertencias críticas
critical_warnings = warnings[warnings['Severity'] == 'Warning']
warning_ratio = len(critical_warnings) / metrics['TotalElements'].iloc[0]

print(f"Warnings críticos: {len(critical_warnings)} ({warning_ratio*1000:.2f} por 1000 elementos)")
```

## 3. Análisis de Worksets

```python
# Distribución de elementos por workset
workset_distribution = worksets.sort_values('UsedElementCount', ascending=False)

print("\nTop 10 Worksets por elementos:")
print(workset_distribution[['WorksetName', 'UsedElementCount']].head(10))

# Worksets vacíos
empty_worksets = worksets[worksets['UsedElementCount'] == 0]
print(f"\nWorksets vacíos: {len(empty_worksets)}")
```

## 4. Análisis de Vistas y Planos

```python
# KPI 4: Ratio de vistas colocadas en planos
total_views = len(views)
placed_views = len(views[views['IsPlacedOnSheet'] == True])
placement_ratio = (placed_views / total_views) * 100

print(f"Vistas en planos: {placed_views}/{total_views} ({placement_ratio:.2f}%)")

# KPI 5: Vistas sin template
views_without_template = views[views['HasViewTemplateApplied'] == False]
no_template_ratio = (len(views_without_template) / total_views) * 100

print(f"Vistas sin template: {len(views_without_template)}/{total_views} ({no_template_ratio:.2f}%)")

# Vistas en grupos de impresión
print_views = views[views['IsInPrintBrowserGroup'] == True]
print(f"Vistas en grupos PRINT: {len(print_views)}")
```

## 5. Análisis de Familias

```python
# Tipos de familias
family_types = families['SourceKind'].value_counts()
print("\nDistribución de familias por tipo:")
print(family_types)

# Familias In-Place (advertencia de buen modelado)
inplace_families = families[families['IsInPlace'] == True]
inplace_ratio = (len(inplace_families) / len(families)) * 100

print(f"\nFamilias In-Place: {len(inplace_families)} ({inplace_ratio:.2f}%)")
if inplace_ratio > 5:
    print("⚠️ ALERTA: Más del 5% de familias son In-Place")
```

## 6. Análisis de Parámetros

```python
# Parámetros vacíos
params_without_value = parameters[parameters['HasValue'] == False]
no_value_ratio = (len(params_without_value) / len(parameters)) * 100

print(f"Parámetros sin valor: {len(params_without_value)}/{len(parameters)} ({no_value_ratio:.2f}%)")

# Parámetros NDI (ejemplo de clasificación)
ndi_params = parameters[parameters['ParameterClassification'] == 'NDI']
print(f"Parámetros NDI encontrados: {len(ndi_params)}")

# Parámetros por elemento (elementos con más parámetros poblados)
params_by_element = parameters[parameters['HasValue'] == True].groupby('ElementId').size()
print(f"\nPromedio de parámetros poblados por elemento: {params_by_element.mean():.2f}")
```

## 7. Análisis de Niveles y Ejes

```python
# Verificar niveles oficiales
from config import OFFICIAL_LEVELS  # Lista configurada

official_level_names = set(OFFICIAL_LEVELS)
current_level_names = set(levels['LevelName'])

missing_levels = official_level_names - current_level_names
extra_levels = current_level_names - official_level_names

if missing_levels:
    print(f"⚠️ Niveles faltantes: {missing_levels}")
if extra_levels:
    print(f"⚠️ Niveles no oficiales: {extra_levels}")

# Verificar ejes oficiales
from config import OFFICIAL_GRIDS

official_grid_names = set(OFFICIAL_GRIDS)
current_grid_names = set(grids['GridName'])

missing_grids = official_grid_names - current_grid_names
extra_grids = current_grid_names - official_grid_names

if missing_grids:
    print(f"⚠️ Ejes faltantes: {missing_grids}")
if extra_grids:
    print(f"⚠️ Ejes no oficiales: {extra_grids}")
```

## 8. Análisis de Links

```python
# Distribución de links por tipo
link_distribution = links['LinkType'].value_counts()
print("\nDistribución de links:")
print(link_distribution)

# Links no cargados
unloaded_links = links[links['IsLoaded'] == False]
if len(unloaded_links) > 0:
    print(f"\n⚠️ Links no cargados: {len(unloaded_links)}")
    print(unloaded_links[['LinkName', 'LinkType', 'LinkStatus']])
```

## 9. Dashboard de Resumen QA/QC

```python
def generate_qa_summary(export_path):
    """
    Genera un resumen completo de QA/QC del modelo.
    """
    # Cargar datasets necesarios
    metrics = pd.read_csv(export_path / 'model_metrics_snapshot.csv')
    warnings = pd.read_csv(export_path / 'warning_snapshot.csv')
    type_usage = pd.read_csv(export_path / 'type_usage_snapshot.csv')
    views = pd.read_csv(export_path / 'view_snapshot.csv')
    elements = pd.read_csv(export_path / 'element_snapshot.csv')
    
    summary = {
        'ModelName': metrics['ModelName'].iloc[0],
        'ProjectCode': metrics['ProjectCode'].iloc[0],
        'Discipline': metrics['Discipline'].iloc[0],
        'ExportDate': metrics['ExportedAtLocal'].iloc[0],
        
        # Métricas generales
        'FileSizeMB': metrics['FileSizeMB'].iloc[0],
        'TotalElements': metrics['TotalElements'].iloc[0],
        'TotalWarnings': metrics['TotalWarnings'].iloc[0],
        
        # KPIs calculados
        'WarningsPerElement': metrics['TotalWarnings'].iloc[0] / metrics['TotalElements'].iloc[0],
        'UnusedTypesCount': len(type_usage[type_usage['IsPurgeCandidate'] == True]),
        'UnusedTypesRatio': len(type_usage[type_usage['IsPurgeCandidate'] == True]) / len(type_usage) * 100,
        'ViewsPlacedOnSheets': len(views[views['IsPlacedOnSheet'] == True]),
        'ViewPlacementRatio': len(views[views['IsPlacedOnSheet'] == True]) / len(views) * 100,
        'ElementsWithoutLevel': len(elements[elements['LevelId'] == -1]),
        'OrphanElementsRatio': len(elements[elements['LevelId'] == -1]) / len(elements) * 100,
    }
    
    return pd.DataFrame([summary])

# Generar resumen
summary_df = generate_qa_summary(export_path)
print("\n=== RESUMEN QA/QC ===")
print(summary_df.T)

# Guardar resumen
summary_df.to_csv(export_path / 'qa_summary.csv', index=False)
```

## 10. Comparación Temporal (Múltiples Runs)

```python
def compare_runs(base_path, run_ids):
    """
    Compara múltiples exportaciones del mismo modelo.
    """
    summaries = []
    
    for run_id in run_ids:
        run_path = base_path / run_id
        summary = generate_qa_summary(run_path)
        summary['RunId'] = run_id
        summaries.append(summary)
    
    comparison = pd.concat(summaries, ignore_index=True)
    
    # Análisis de tendencias
    comparison['WarningsChange'] = comparison['TotalWarnings'].diff()
    comparison['TypesPurgedChange'] = comparison['UnusedTypesCount'].diff()
    
    return comparison

# Ejemplo de comparación
run_ids = [
    'Run_20250101_100000_000',
    'Run_20250102_100000_000',
    'Run_20250103_100000_000'
]

trend_df = compare_runs(base_path, run_ids)
print("\n=== TENDENCIAS QA/QC ===")
print(trend_df[['RunId', 'TotalWarnings', 'WarningsChange', 'UnusedTypesCount', 'TypesPurgedChange']])
```

## 11. Exportar a Excel con Formato

```python
def export_to_excel(export_path, output_file='QA_Report.xlsx'):
    """
    Exporta un reporte QA/QC formateado en Excel.
    """
    with pd.ExcelWriter(output_file, engine='openpyxl') as writer:
        # Resumen
        summary = generate_qa_summary(export_path)
        summary.to_excel(writer, sheet_name='Summary', index=False)
        
        # Warnings
        warnings = pd.read_csv(export_path / 'warning_snapshot.csv')
        warnings.to_excel(writer, sheet_name='Warnings', index=False)
        
        # Tipos no utilizados
        type_usage = pd.read_csv(export_path / 'type_usage_snapshot.csv')
        purge = type_usage[type_usage['IsPurgeCandidate'] == True]
        purge.to_excel(writer, sheet_name='Purge Candidates', index=False)
        
        # Vistas sin template
        views = pd.read_csv(export_path / 'view_snapshot.csv')
        no_template = views[views['HasViewTemplateApplied'] == False]
        no_template.to_excel(writer, sheet_name='Views No Template', index=False)
    
    print(f"Reporte exportado: {output_file}")

export_to_excel(export_path)
```

## 12. Visualizaciones

```python
import matplotlib.pyplot as plt
import seaborn as sns

# Gráfico de warnings por severidad
warnings_by_severity = warnings['Severity'].value_counts()
plt.figure(figsize=(10, 6))
warnings_by_severity.plot(kind='bar', color='coral')
plt.title('Warnings por Severidad')
plt.xlabel('Severidad')
plt.ylabel('Cantidad')
plt.xticks(rotation=45)
plt.tight_layout()
plt.savefig(export_path / 'warnings_chart.png')
plt.close()

# Gráfico de distribución de worksets
top_worksets = worksets.sort_values('UsedElementCount', ascending=False).head(10)
plt.figure(figsize=(12, 6))
plt.barh(top_worksets['WorksetName'], top_worksets['UsedElementCount'])
plt.title('Top 10 Worksets por Elementos')
plt.xlabel('Cantidad de Elementos')
plt.tight_layout()
plt.savefig(export_path / 'worksets_chart.png')
plt.close()

print("Gráficos generados")
```

## Conclusión

Este script proporciona un framework completo para analizar los datos exportados por el plugin de Revit. Puedes adaptarlo según tus necesidades específicas de QA/QC y crear dashboards personalizados.

Para análisis más avanzado, considera usar:
- **Jupyter Notebooks** para análisis interactivo
- **Power BI** para dashboards corporativos
- **SQL Database** para análisis histórico de múltiples proyectos
