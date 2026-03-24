using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ScopeBoxesExtractor : IDataExtractor<ScopeBoxSnapshotDto>
    {
        public string GetOutputFileName() => "scopebox_snapshot.csv";

        public IEnumerable<ScopeBoxSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<ScopeBoxSnapshotDto>();

            try
            {
                var scopeBoxes = new FilteredElementCollector(document)
                    .OfCategory(BuiltInCategory.OST_VolumeOfInterest)
                    .WhereElementIsNotElementType()
                    .Cast<Element>();

                foreach (var scopeBox in scopeBoxes)
                {
                    try
                    {
                        var dto = new ScopeBoxSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.ScopeBoxId = scopeBox.Id.IntegerValue;
                        dto.ScopeBoxUniqueId = scopeBox.UniqueId;
                        dto.ScopeBoxName = scopeBox.Name;

                        var viewsUsingScopeBox = new FilteredElementCollector(document)
                            .OfClass(typeof(View))
                            .Cast<View>()
                            .Where(v => 
                            {
                                try
                                {
                                    var scopeBoxParam = v.get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
                                    return scopeBoxParam != null && scopeBoxParam.AsElementId() == scopeBox.Id;
                                }
                                catch
                                {
                                    return false;
                                }
                            })
                            .ToList();

                        dto.UsedByViewsCount = viewsUsingScopeBox.Count;
                        dto.IsUsed = dto.UsedByViewsCount > 0;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract scope box {scopeBox.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} scope boxes");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract scope boxes", ex);
            }

            return results;
        }
    }
}
