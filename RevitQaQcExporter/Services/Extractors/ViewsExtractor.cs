using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ViewsExtractor : IDataExtractor<ViewSnapshotDto>
    {
        public string GetOutputFileName() => "view_snapshot.csv";

        public IEnumerable<ViewSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<ViewSnapshotDto>();

            try
            {
                var views = new FilteredElementCollector(document)
                    .OfClass(typeof(View))
                    .Cast<View>()
                    .Where(v => !v.IsTemplate);

                foreach (var view in views)
                {
                    try
                    {
                        var dto = new ViewSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.ViewId = view.Id.IntegerValue;
                        dto.ViewUniqueId = view.UniqueId;
                        dto.ViewName = view.Name;
                        dto.ViewType = view.ViewType.ToString();
                        dto.IsTemplate = view.IsTemplate;
                        dto.DetailLevel = view.DetailLevel.ToString();

                        var sheetNumber = view.get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NUMBER);
                        dto.SheetNumber = sheetNumber?.AsString() ?? string.Empty;

                        var sheetName = view.get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NAME);
                        dto.SheetName = sheetName?.AsString() ?? string.Empty;

                        dto.IsPlacedOnSheet = !string.IsNullOrEmpty(dto.SheetNumber);

                        var browserOrg = view.get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
                        dto.BrowserOrganizationGroup = browserOrg?.AsValueString() ?? string.Empty;

                        dto.IsInPrintBrowserGroup = context.Configuration.BrowserPrintGroupNames
                            .Any(g => dto.BrowserOrganizationGroup.Contains(g, StringComparison.OrdinalIgnoreCase));

                        var viewTemplateId = view.ViewTemplateId;
                        if (viewTemplateId != null && viewTemplateId != ElementId.InvalidElementId)
                        {
                            dto.ViewTemplateId = viewTemplateId.IntegerValue;
                            var template = document.GetElement(viewTemplateId) as View;
                            dto.ViewTemplateName = template?.Name ?? string.Empty;
                            dto.HasViewTemplateApplied = true;
                        }
                        else
                        {
                            dto.ViewTemplateId = -1;
                            dto.HasViewTemplateApplied = false;
                        }

                        var scopeBoxParam = view.get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
                        if (scopeBoxParam != null && scopeBoxParam.HasValue)
                        {
                            var scopeBoxId = scopeBoxParam.AsElementId();
                            if (scopeBoxId != null && scopeBoxId != ElementId.InvalidElementId)
                            {
                                dto.ScopeBoxId = scopeBoxId.IntegerValue;
                                var scopeBox = document.GetElement(scopeBoxId);
                                dto.ScopeBoxName = scopeBox?.Name ?? string.Empty;
                            }
                        }

                        var disciplineParam = view.get_Parameter(BuiltInParameter.VIEW_DISCIPLINE);
                        dto.Discipline = disciplineParam?.AsValueString() ?? string.Empty;

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract view {view.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} views");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract views", ex);
            }

            return results;
        }
    }
}
