using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class WarningsExtractor : IDataExtractor<WarningSnapshotDto>
    {
        public string GetOutputFileName() => "warning_snapshot.csv";

        public IEnumerable<WarningSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<WarningSnapshotDto>();

            try
            {
                var warnings = document.GetWarnings();

                int index = 0;
                foreach (var warning in warnings)
                {
                    try
                    {
                        var dto = new WarningSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.WarningIndex = index++;
                        dto.FailureDefinitionId = warning.GetFailureDefinitionId()?.Guid.ToString() ?? string.Empty;
                        dto.Severity = warning.GetSeverity().ToString();
                        dto.Description = warning.GetDescriptionText();

                        var failingIds = warning.GetFailingElements();
                        dto.FailingElementIds = failingIds != null && failingIds.Any() 
                            ? string.Join(";", failingIds.Select(id => id.IntegerValue.ToString())) 
                            : string.Empty;

                        var additionalIds = warning.GetAdditionalElements();
                        dto.AdditionalElementIds = additionalIds != null && additionalIds.Any() 
                            ? string.Join(";", additionalIds.Select(id => id.IntegerValue.ToString())) 
                            : string.Empty;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract warning {index}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} warnings");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract warnings", ex);
            }

            return results;
        }
    }
}
