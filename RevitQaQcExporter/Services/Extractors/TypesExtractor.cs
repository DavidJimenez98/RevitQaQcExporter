using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class TypesExtractor : IDataExtractor<TypeCatalogDto>
    {
        public string GetOutputFileName() => "type_catalog.csv";

        public IEnumerable<TypeCatalogDto> Extract(Document document, ExportContext context)
        {
            var results = new List<TypeCatalogDto>();

            try
            {
                var elementTypes = new FilteredElementCollector(document)
                    .WhereElementIsElementType()
                    .Cast<ElementType>();

                foreach (var elementType in elementTypes)
                {
                    try
                    {
                        var dto = new TypeCatalogDto();
                        context.PopulateBaseFields(dto);

                        dto.TypeId = elementType.Id.IntegerValue;
                        dto.TypeUniqueId = elementType.UniqueId;
                        dto.CategoryName = elementType.Category?.Name ?? "Unknown";
                        dto.TypeName = elementType.Name;
                        dto.IsElementType = true;

                        dto.FamilyId = elementType.FamilyName != null ? elementType.Id.IntegerValue : -1;
                        dto.FamilyName = elementType.FamilyName ?? "N/A";

                        results.Add(dto);
                    }
                    catch (Exception ex)
                    {
                        context.LogWarning($"Failed to extract type {elementType.Id}: {ex.Message}");
                    }
                }

                context.LogInfo($"Extracted {results.Count} types");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract types", ex);
            }

            return results;
        }
    }
}
