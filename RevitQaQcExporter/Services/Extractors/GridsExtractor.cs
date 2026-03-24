using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class GridsExtractor : IDataExtractor<GridSnapshotDto>
    {
        public string GetOutputFileName() => "grid_snapshot.csv";

        public IEnumerable<GridSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<GridSnapshotDto>();

            try
            {
                var grids = new FilteredElementCollector(document)
                    .OfClass(typeof(Grid))
                    .Cast<Grid>();

                foreach (var grid in grids)
                {
                    try
                    {
                        var dto = new GridSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.GridElementId = grid.Id.IntegerValue;
                        dto.GridUniqueId = grid.UniqueId;
                        dto.GridName = grid.Name;
                        dto.IsMonitored = grid.IsMonitoringLinkElement();
                        dto.IsPinned = grid.Pinned;

                        if (document.IsWorkshared)
                        {
                            try
                            {
                                var worksetId = grid.WorksetId;
                                var workset = document.GetWorksetTable().GetWorkset(worksetId);
                                dto.WorksetName = workset?.Name ?? "Unknown";
                            }
                            catch
                            {
                                dto.WorksetName = "N/A";
                            }
                        }

                        var commentsParam = grid.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
                        dto.Comments = commentsParam?.AsString() ?? string.Empty;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract grid {grid.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} grids");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract grids", ex);
            }

            return results;
        }
    }
}
