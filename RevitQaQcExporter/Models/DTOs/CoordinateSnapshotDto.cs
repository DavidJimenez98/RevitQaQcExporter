namespace RevitQaQcExporter.Models.DTOs
{
    public class CoordinateSnapshotDto : BaseSnapshotDto
    {
        public double BasePointEastWest { get; set; }
        public double BasePointNorthSouth { get; set; }
        public double BasePointElevation { get; set; }
        public double SurveyPointEastWest { get; set; }
        public double SurveyPointNorthSouth { get; set; }
        public double SurveyPointElevation { get; set; }
        public double SurveyPointAngleToTrueNorth { get; set; }
        public string SharedSiteName { get; set; }
    }
}
