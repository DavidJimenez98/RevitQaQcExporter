using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class SheetViewPlacementsExtractor : IDataExtractor<SheetViewPlacementSnapshotDto>
    {
        public string GetOutputFileName() => "sheet_view_placement_snapshot.csv";

        public IEnumerable<SheetViewPlacementSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<SheetViewPlacementSnapshotDto>();

            try
            {
                var sheets = new FilteredElementCollector(document)
                    .OfClass(typeof(ViewSheet))
                    .Cast<ViewSheet>();

                foreach (var sheet in sheets)
                {
                    try
                    {
                        var placedViewIds = sheet.GetAllPlacedViews();
                        if (placedViewIds == null || placedViewIds.Count == 0)
                            continue;

                        foreach (var viewId in placedViewIds)
                        {
                            try
                            {
                                var view = document.GetElement(viewId) as View;
                                if (view == null) continue;

                                var dto = new SheetViewPlacementSnapshotDto();
                                context.PopulateBaseFields(dto);

                                dto.SheetId = sheet.Id.IntegerValue;
                                dto.SheetNumber = sheet.SheetNumber;
                                dto.ViewId = view.Id.IntegerValue;
                                dto.ViewName = view.Name;
                                dto.ViewType = view.ViewType.ToString();

                                results.Add(dto);
                            }
                            catch (Exception ex)
                            {
                                context.LogWarning($"Failed to extract view placement for view {viewId} on sheet {sheet.Id}: {ex.Message}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract view placements from sheet {sheet.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} sheet view placements");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract sheet view placements", ex);
            }

            return results;
        }
    }
}
