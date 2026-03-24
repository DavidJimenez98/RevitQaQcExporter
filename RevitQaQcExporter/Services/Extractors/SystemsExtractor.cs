using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using Autodesk.Revit.DB.Plumbing;
using Autodesk.Revit.DB.Electrical;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class SystemsExtractor : IDataExtractor<SystemSnapshotDto>
    {
        public string GetOutputFileName() => "system_snapshot.csv";

        public IEnumerable<SystemSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<SystemSnapshotDto>();

            try
            {
                var mepSystems = new FilteredElementCollector(document)
                    .OfClass(typeof(MEPSystem))
                    .Cast<MEPSystem>();

                foreach (var system in mepSystems)
                {
                    try
                    {
                        var dto = new SystemSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.SystemId = system.Id.IntegerValue;
                        dto.SystemName = system.Name;
                        dto.CategoryName = system.Category?.Name ?? "Unknown";

                        if (system is MechanicalSystem mechSystem)
                        {
                            dto.SystemClassification = mechSystem.SystemType.ToString();
                        }
                        else if (system is PipingSystem pipeSystem)
                        {
                            dto.SystemClassification = pipeSystem.SystemType.ToString();
                        }
                        else if (system is ElectricalSystem elecSystem)
                        {
                            dto.SystemClassification = elecSystem.SystemType.ToString();
                        }
                        else
                        {
                            dto.SystemClassification = system.GetType().Name;
                        }

                        var elementsSet = system.Elements;
                        dto.UsedElementCount = elementsSet?.Size ?? 0;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract system {system.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} systems");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract systems", ex);
            }

            return results;
        }
    }
}
