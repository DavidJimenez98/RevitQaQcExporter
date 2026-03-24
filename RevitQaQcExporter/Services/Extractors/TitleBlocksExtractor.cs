using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class TitleBlocksExtractor : IDataExtractor<TitleBlockSnapshotDto>
    {
        public string GetOutputFileName() => "titleblock_snapshot.csv";

        public IEnumerable<TitleBlockSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<TitleBlockSnapshotDto>();

            try
            {
                var titleBlocks = new FilteredElementCollector(document)
                    .OfClass(typeof(FamilyInstance))
                    .OfCategory(BuiltInCategory.OST_TitleBlocks)
                    .Cast<FamilyInstance>();

                foreach (var titleBlock in titleBlocks)
                {
                    try
                    {
                        var dto = new TitleBlockSnapshotDto();
                        context.PopulateBaseFields(dto);

                        dto.TitleBlockInstanceId = titleBlock.Id.IntegerValue;
                        dto.TitleBlockTypeId = titleBlock.GetTypeId().IntegerValue;

                        var titleBlockType = document.GetElement(titleBlock.GetTypeId()) as ElementType;
                        dto.TitleBlockTypeName = titleBlockType?.Name ?? string.Empty;
                        dto.TitleBlockFamilyName = titleBlockType?.FamilyName ?? string.Empty;

                        var sheet = document.GetElement(titleBlock.OwnerViewId) as ViewSheet;
                        if (sheet != null)
                        {
                            dto.SheetId = sheet.Id.IntegerValue;
                            dto.SheetNumber = sheet.SheetNumber;
                        }

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract titleblock {titleBlock.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} titleblocks");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract titleblocks", ex);
            }

            return results;
        }
    }
}
