using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.DTOs;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    public class CoordinatesExtractor : IDataExtractor<CoordinateSnapshotDto>
    {
        public string GetOutputFileName() => "coordinate_snapshot.csv";

        public IEnumerable<CoordinateSnapshotDto> Extract(Document document, ExportContext context)
        {
            var results = new List<CoordinateSnapshotDto>();

            try
            {
                var dto = new CoordinateSnapshotDto();
                context.PopulateBaseFields(dto);

                var basePoint = new FilteredElementCollector(document)
                    .OfClass(typeof(BasePoint))
                    .Cast<BasePoint>()
                    .FirstOrDefault(bp => !bp.IsShared);

                if (basePoint != null)
                {
                    dto.BasePointEastWest = basePoint.get_Parameter(BuiltInParameter.BASEPOINT_EASTWEST_PARAM)?.AsDouble() ?? 0;
                    dto.BasePointNorthSouth = basePoint.get_Parameter(BuiltInParameter.BASEPOINT_NORTHSOUTH_PARAM)?.AsDouble() ?? 0;
                    dto.BasePointElevation = basePoint.get_Parameter(BuiltInParameter.BASEPOINT_ELEVATION_PARAM)?.AsDouble() ?? 0;
                }

                var surveyPoint = new FilteredElementCollector(document)
                    .OfClass(typeof(BasePoint))
                    .Cast<BasePoint>()
                    .FirstOrDefault(bp => bp.IsShared);

                if (surveyPoint != null)
                {
                    dto.SurveyPointEastWest = surveyPoint.get_Parameter(BuiltInParameter.BASEPOINT_EASTWEST_PARAM)?.AsDouble() ?? 0;
                    dto.SurveyPointNorthSouth = surveyPoint.get_Parameter(BuiltInParameter.BASEPOINT_NORTHSOUTH_PARAM)?.AsDouble() ?? 0;
                    dto.SurveyPointElevation = surveyPoint.get_Parameter(BuiltInParameter.BASEPOINT_ELEVATION_PARAM)?.AsDouble() ?? 0;
                    dto.SurveyPointAngleToTrueNorth = surveyPoint.get_Parameter(BuiltInParameter.BASEPOINT_ANGLETON_PARAM)?.AsDouble() ?? 0;
                }

                var projectLocation = document.ActiveProjectLocation;
                dto.SharedSiteName = projectLocation?.Name ?? "Internal";

                results.Add(dto);

                context.LogInfo("Extracted coordinate system information");
            }
            catch (Exception ex)
            {
                context.LogError("Failed to extract coordinates", ex);
            }

            return results;
        }
    }
}
