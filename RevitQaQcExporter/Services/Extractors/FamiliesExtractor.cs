using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class FamiliesExtractor : IDataExtractor<FamilyCatalogDto>
    {
        public string GetOutputFileName() => "family_catalog.csv";

        public IEnumerable<FamilyCatalogDto> Extract(Document document, ExportContext context)
        {
            var results = new List<FamilyCatalogDto>();

            try
            {
                var families = new FilteredElementCollector(document)
                    .OfClass(typeof(Family))
                    .Cast<Family>();

                foreach (var family in families)
                {
                    try
                    {
                        var dto = new FamilyCatalogDto();
                        context.PopulateBaseFields(dto);

                        dto.FamilyId = family.Id.IntegerValue;
                        dto.FamilyUniqueId = family.UniqueId;
                        dto.FamilyName = family.Name;
                        dto.FamilyCategory = family.FamilyCategory?.Name ?? "Unknown";
                        dto.IsInPlace = family.IsInPlace;
                        dto.IsEditable = family.IsEditable;
                        
                        dto.IsSystemFamily = !family.IsEditable && !family.IsInPlace;
                        
                        if (family.IsEditable)
                        {
                            dto.SourceKind = "Loadable";
                        }
                        else if (family.IsInPlace)
                        {
                            dto.SourceKind = "InPlace";
                        }
                        else
                        {
                            dto.SourceKind = "System";
                        }

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract family {family.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} families");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract families", ex);
            }

            return results;
        }
    }
}
