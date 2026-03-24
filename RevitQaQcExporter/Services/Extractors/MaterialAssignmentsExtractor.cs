using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class MaterialAssignmentsExtractor : IDataExtractor<MaterialAssignmentSnapshotDto>
    {
        public string GetOutputFileName() => "material_assignment_snapshot.csv";

        public IEnumerable<MaterialAssignmentSnapshotDto> Extract(Document document, ExportContext context)
        {
            FilteredElementCollector collector = null;
            Exception setupEx = null;
            try
            {
                collector = new FilteredElementCollector(document).WhereElementIsNotElementType();
                context.LogInfo("Streaming material assignments...");
            }
            catch (Exception ex) { setupEx = ex; }

            if (setupEx != null)
            {
                context.LogError("Failed to create material assignment collector", setupEx);
                yield break;
            }

            int count = 0;
            foreach (var element in collector)
            {
                if (element.Category == null) continue;

                ICollection<ElementId> materialIds = null;
                try { materialIds = element.GetMaterialIds(false); }
                catch { continue; }

                if (materialIds == null || materialIds.Count == 0) continue;

                foreach (var materialId in materialIds)
                {
                    MaterialAssignmentSnapshotDto dto = null;
                    Exception matEx = null;
                    try
                    {
                        var material = document.GetElement(materialId) as Material;
                        if (material == null) continue;

                        dto = new MaterialAssignmentSnapshotDto();
                        context.PopulateBaseFields(dto);
                        dto.ElementId    = element.Id.IntegerValue;
                        dto.UniqueId     = element.UniqueId;
                        dto.MaterialId   = material.Id.IntegerValue;
                        dto.MaterialName = material.Name;
                        dto.SourceObject = element.Category?.Name ?? "Unknown";
                        dto.QuantityHint = "Area/Volume";
                    }
                    catch (Exception ex) { matEx = ex; }

                    if (matEx != null)
                        context.LogWarning($"Failed material assignment for element {element.Id}, material {materialId}: {matEx.Message}");
                    else if (dto != null)
                    {
                        count++;
                        yield return dto;
                    }
                }
            }

            context.LogInfo($"Streamed {count} material assignments");
        }
    }
}
