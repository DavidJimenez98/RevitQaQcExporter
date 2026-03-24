using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class LevelsExtractor : IDataExtractor<LevelSnapshotDto>
    {
        public string GetOutputFileName() => "level_snapshot.csv";

        public IEnumerable<LevelSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<LevelSnapshotDto>();

            try
            {
                var levels = new FilteredElementCollector(document)
                    .OfClass(typeof(Level))
                    .Cast<Level>();

                foreach (var level in levels)
                {
                    try
                    {
                        var dto = new LevelSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.LevelElementId = level.Id.IntegerValue;
                        dto.LevelUniqueId = level.UniqueId;
                        dto.LevelName = level.Name;
                        dto.ElevationInternal = level.Elevation;
                        dto.ElevationProject = level.ProjectElevation;
                        
                        try
                        {
                            var sharedParam = level.get_Parameter(BuiltInParameter.LEVEL_ELEV);
                            dto.ElevationShared = sharedParam?.AsDouble() ?? level.Elevation;
                        }
                        catch
                        {
                            dto.ElevationShared = level.Elevation;
                        }

                        dto.IsMonitored = level.IsMonitoringLinkElement();
                        dto.IsPinned = level.Pinned;

                        if (document.IsWorkshared)
                        {
                            try
                            {
                                var worksetId = level.WorksetId;
                                var workset = document.GetWorksetTable().GetWorkset(worksetId);
                                dto.WorksetName = workset?.Name ?? "Unknown";
                            }
                            catch
                            {
                                dto.WorksetName = "N/A";
                            }
                        }

                        var heightParam = level.LookupParameter("Height");
                        dto.HeightParameterValue = heightParam?.AsValueString() ?? string.Empty;

                        var commentsParam = level.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS);
                        dto.Comments = commentsParam?.AsString() ?? string.Empty;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract level {level.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} levels");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract levels", ex);
            }

            return results;
        }
    }
}
