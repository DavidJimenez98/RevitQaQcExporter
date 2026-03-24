using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class TypeUsageExtractor : IDataExtractor<TypeUsageSnapshotDto>
    {
        public string GetOutputFileName() => "type_usage_snapshot.csv";

        public IEnumerable<TypeUsageSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<TypeUsageSnapshotDto>();

            try
            {
                var elementTypes = new FilteredElementCollector(document)
                    .WhereElementIsElementType()
                    .Cast<ElementType>();

                foreach (var elementType in elementTypes)
                {
                    try
                    {
                        var dto = new TypeUsageSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.TypeId = elementType.Id.IntegerValue;
                        dto.CategoryName = elementType.Category?.Name ?? "Unknown";
                        dto.TypeName = elementType.Name;
                        dto.FamilyName = elementType.FamilyName ?? "N/A";
                        dto.FamilyId = -1;

                        var instances = new FilteredElementCollector(document)
                            .WhereElementIsNotElementType()
                            .Where(e => e.GetTypeId() == elementType.Id)
                            .ToList();

                        dto.InstanceCount = instances.Count;
                        dto.IsPurgeCandidate = dto.InstanceCount == 0;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract type usage {elementType.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} type usage records");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract type usage", ex);
            }

            return results;
        }
    }
}
