using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ViewFiltersExtractor : IDataExtractor<ViewFilterSnapshotDto>
    {
        public string GetOutputFileName() => "view_filter_snapshot.csv";

        public IEnumerable<ViewFilterSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<ViewFilterSnapshotDto>();

            try
            {
                var filters = new FilteredElementCollector(document)
                    .OfClass(typeof(ParameterFilterElement))
                    .Cast<ParameterFilterElement>();

                foreach (var filter in filters)
                {
                    try
                    {
                        var dto = new ViewFilterSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.FilterId = filter.Id.IntegerValue;
                        dto.FilterName = filter.Name;

                        var viewsUsingFilter = new FilteredElementCollector(document)
                            .OfClass(typeof(View))
                            .Cast<View>()
                            .Where(v => 
                            {
                                try
                                {
                                    return v.GetFilters().Contains(filter.Id);
                                }
                                catch
                                {
                                    return false;
                                }
                            })
                            .ToList();

                        dto.AppliedViewCount = viewsUsingFilter.Count;
                        dto.IsUsed = dto.AppliedViewCount > 0;
                        dto.IsPurgeCandidate = !dto.IsUsed;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract view filter {filter.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} view filters");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract view filters", ex);
            }

            return results;
        }
    }
}
