using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ViewTemplatesExtractor : IDataExtractor<ViewTemplateSnapshotDto>
    {
        public string GetOutputFileName() => "view_template_snapshot.csv";

        public IEnumerable<ViewTemplateSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<ViewTemplateSnapshotDto>();

            try
            {
                var viewTemplates = new FilteredElementCollector(document)
                    .OfClass(typeof(View))
                    .Cast<View>()
                    .Where(v => v.IsTemplate);

                foreach (var template in viewTemplates)
                {
                    try
                    {
                        var dto = new ViewTemplateSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.ViewTemplateId = template.Id.IntegerValue;
                        dto.ViewTemplateName = template.Name;
                        dto.ViewType = template.ViewType.ToString();

                        var viewsUsingTemplate = new FilteredElementCollector(document)
                            .OfClass(typeof(View))
                            .Cast<View>()
                            .Where(v => !v.IsTemplate && v.ViewTemplateId == template.Id)
                            .ToList();

                        dto.AppliedViewCount = viewsUsingTemplate.Count;
                        dto.IsUsed = dto.AppliedViewCount > 0;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract view template {template.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} view templates");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract view templates", ex);
            }

            return results;
        }
    }
}
