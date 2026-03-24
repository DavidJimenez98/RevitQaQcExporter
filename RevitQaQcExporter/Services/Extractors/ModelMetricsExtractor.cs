using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Mechanical;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class ModelMetricsExtractor : IDataExtractor<ModelMetricsSnapshotDto>
    {
        public string GetOutputFileName() => "model_metrics_snapshot.csv";

        public IEnumerable<ModelMetricsSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<ModelMetricsSnapshotDto>();

            try
            {
                var dto = new ModelMetricsSnapshotDto();
                context.PopulateBaseFields(dto);

                if (!string.IsNullOrEmpty(context.ModelPath) && File.Exists(context.ModelPath))
                {
                    var fileInfo = new FileInfo(context.ModelPath);
                    dto.FileSizeMB = fileInfo.Length / (1024.0 * 1024.0);
                }

                dto.TotalElements = new FilteredElementCollector(document)
                    .WhereElementIsNotElementType()
                    .GetElementCount();

                dto.TotalModelElements = new FilteredElementCollector(document)
                    .WhereElementIsNotElementType()
                    .Where(e => e.Category != null)
                    .Count();

                dto.TotalLevels = new FilteredElementCollector(document)
                    .OfClass(typeof(Level))
                    .GetElementCount();

                dto.TotalGrids = new FilteredElementCollector(document)
                    .OfClass(typeof(Grid))
                    .GetElementCount();

                dto.TotalViews = new FilteredElementCollector(document)
                    .OfClass(typeof(View))
                    .Cast<View>()
                    .Where(v => !v.IsTemplate)
                    .Count();

                dto.TotalSheets = new FilteredElementCollector(document)
                    .OfClass(typeof(ViewSheet))
                    .GetElementCount();

                dto.TotalScopeBoxes = new FilteredElementCollector(document)
                    .OfCategory(BuiltInCategory.OST_VolumeOfInterest)
                    .WhereElementIsNotElementType()
                    .GetElementCount();

                dto.TotalWarnings = document.GetWarnings().Count;

                dto.TotalFamilies = new FilteredElementCollector(document)
                    .OfClass(typeof(Family))
                    .GetElementCount();

                dto.TotalTypes = new FilteredElementCollector(document)
                    .WhereElementIsElementType()
                    .GetElementCount();

                if (document.IsWorkshared)
                {
                    dto.TotalWorksetsUsed = new FilteredWorksetCollector(document)
                        .OfKind(WorksetKind.UserWorkset)
                        .Count();
                }

                dto.TotalSystemsUsed = new FilteredElementCollector(document)
                    .OfClass(typeof(MEPSystem))
                    .GetElementCount();

                dto.TotalMaterialsUsed = new FilteredElementCollector(document)
                    .OfClass(typeof(Material))
                    .GetElementCount();

                var allViews = new FilteredElementCollector(document)
                    .OfClass(typeof(View))
                    .Cast<View>()
                    .Where(v => !v.IsTemplate)
                    .ToList();

                dto.TotalPrintViews = allViews.Count(v => 
                {
                    var browserOrg = v.get_Parameter(BuiltInParameter.VIEWER_VOLUME_OF_INTEREST_CROP);
                    var browserGroup = browserOrg?.AsValueString() ?? string.Empty;
                    return context.Configuration.BrowserPrintGroupNames.Any(g => 
                        browserGroup.Contains(g, StringComparison.OrdinalIgnoreCase));
                });

                dto.ViewsPlacedOnSheets = allViews.Count(v =>
                {
                    var sheetNumber = v.get_Parameter(BuiltInParameter.VIEWPORT_SHEET_NUMBER);
                    return !string.IsNullOrEmpty(sheetNumber?.AsString());
                });

                var allSheets = new FilteredElementCollector(document)
                    .OfClass(typeof(ViewSheet))
                    .Cast<ViewSheet>()
                    .ToList();

                dto.TotalPrintSheets = allSheets.Count;

                var links = new FilteredElementCollector(document)
                    .OfClass(typeof(RevitLinkInstance))
                    .Cast<RevitLinkInstance>();
                dto.RVTLinks = links.Count();

                var imports = new FilteredElementCollector(document)
                    .OfClass(typeof(ImportInstance))
                    .Cast<ImportInstance>()
                    .ToList();

                dto.DWGLinks = imports.Count(i =>
                {
                    var cadType = document.GetElement(i.GetTypeId()) as CADLinkType;
                    if (cadType == null) return false;
                    var path = ModelPathUtils.ConvertModelPathToUserVisiblePath(cadType.GetExternalFileReference().GetPath());
                    var ext = Path.GetExtension(path)?.ToLower();
                    return ext == ".dwg" || ext == ".dwf";
                });

                dto.PDFLinks = imports.Count(i =>
                {
                    var cadType = document.GetElement(i.GetTypeId()) as CADLinkType;
                    if (cadType == null) return false;
                    var path = ModelPathUtils.ConvertModelPathToUserVisiblePath(cadType.GetExternalFileReference().GetPath());
                    var ext = Path.GetExtension(path)?.ToLower();
                    return ext == ".pdf";
                });

                dto.ImageLinks = imports.Count(i =>
                {
                    var cadType = document.GetElement(i.GetTypeId()) as CADLinkType;
                    if (cadType == null) return false;
                    var path = ModelPathUtils.ConvertModelPathToUserVisiblePath(cadType.GetExternalFileReference().GetPath());
                    var ext = Path.GetExtension(path)?.ToLower();
                    return ext == ".jpg" || ext == ".png" || ext == ".bmp" || ext == ".tif";
                });

                results.Add(dto);

                context.LogInfo("Extracted model metrics");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract model metrics", ex);
            }

            return results;
        }
    }
}
