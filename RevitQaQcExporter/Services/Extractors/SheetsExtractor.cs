using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class SheetsExtractor : IDataExtractor<SheetSnapshotDto>
    {
        public string GetOutputFileName() => "sheet_snapshot.csv";

        public IEnumerable<SheetSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<SheetSnapshotDto>();

            try
            {
                var sheets = new FilteredElementCollector(document)
                    .OfClass(typeof(ViewSheet))
                    .Cast<ViewSheet>();

                foreach (var sheet in sheets)
                {
                    try
                    {
                        var dto = new SheetSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.SheetId = sheet.Id.IntegerValue;
                        dto.SheetUniqueId = sheet.UniqueId;
                        dto.SheetNumber = sheet.SheetNumber ?? string.Empty;
                        dto.SheetName = sheet.Name ?? string.Empty;

                        var titleblockIds = sheet.GetAllPlacedViews();
                        dto.PlacedViewsCount = titleblockIds?.Count ?? 0;

                        var titleblocks = new FilteredElementCollector(document)
                            .OfClass(typeof(FamilyInstance))
                            .OfCategory(BuiltInCategory.OST_TitleBlocks)
                            .Cast<FamilyInstance>()
                            .Where(tb => tb.OwnerViewId == sheet.Id)
                            .FirstOrDefault();

                        if (titleblocks != null)
                        {
                            dto.TitleBlockTypeId = titleblocks.GetTypeId().IntegerValue;
                            var titleBlockType = document.GetElement(titleblocks.GetTypeId()) as ElementType;
                            dto.TitleBlockTypeName = titleBlockType?.Name ?? string.Empty;
                            dto.TitleBlockFamilyName = titleBlockType?.FamilyName ?? string.Empty;
                        }

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract sheet {sheet.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} sheets");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract sheets", ex);
            }

            return results;
        }
    }
}
