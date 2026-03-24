using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class WorksetsExtractor : IDataExtractor<WorksetSnapshotDto>
    {
        public string GetOutputFileName() => "workset_snapshot.csv";

        public IEnumerable<WorksetSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<WorksetSnapshotDto>();

            try
            {
                if (!document.IsWorkshared)
                {
                    context.LogInfo("Model is not workshared, skipping workset extraction");
                    return results;
                }

                var worksetTable = document.GetWorksetTable();
                var worksets = new FilteredWorksetCollector(document).OfKind(WorksetKind.UserWorkset).ToList();

                foreach (var workset in worksets)
                {
                    try
                    {
                        var dto = new WorksetSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.WorksetId = workset.Id.IntegerValue;
                        dto.WorksetName = workset.Name;
                        dto.WorksetKind = workset.Kind.ToString();
                        dto.IsOpen = workset.IsOpen;
                        dto.IsVisibleByDefault = workset.IsVisibleByDefault;

                        var elementsInWorkset = new FilteredElementCollector(document)
                            .WhereElementIsNotElementType()
                            .Where(e => e.WorksetId == workset.Id)
                            .ToList();

                        dto.UsedElementCount = elementsInWorkset.Count;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract workset {workset.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} worksets");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract worksets", ex);
            }

            return results;
        }
    }
}
