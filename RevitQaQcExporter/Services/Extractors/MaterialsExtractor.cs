using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class MaterialsExtractor : IDataExtractor<MaterialSnapshotDto>
    {
        public string GetOutputFileName() => "material_snapshot.csv";

        public IEnumerable<MaterialSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<MaterialSnapshotDto>();

            try
            {
                var materials = new FilteredElementCollector(document)
                    .OfClass(typeof(Material))
                    .Cast<Material>();

                foreach (var material in materials)
                {
                    try
                    {
                        var dto = new MaterialSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.MaterialId = material.Id.IntegerValue;
                        dto.MaterialName = material.Name;
                        dto.MaterialClass = material.MaterialClass ?? string.Empty;
                        dto.MaterialCategory = material.MaterialCategory ?? string.Empty;

                        var elementsUsingMaterial = new FilteredElementCollector(document)
                            .WhereElementIsNotElementType()
                            .Where(e => 
                            {
                                try
                                {
                                    var materialIds = e.GetMaterialIds(false);
                                    return materialIds != null && materialIds.Contains(material.Id);
                                }
                                catch
                                {
                                    return false;
                                }
                            })
                            .ToList();

                        dto.UsedElementCount = elementsUsingMaterial.Count;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract material {material.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} materials");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract materials", ex);
            }

            return results;
        }
    }
}
