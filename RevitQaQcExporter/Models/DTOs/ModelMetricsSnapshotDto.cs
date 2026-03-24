namespace RevitQaQcExporter.Models.DTOs
{
    public class ModelMetricsSnapshotDto : BaseSnapshotDto
    {
        public double FileSizeMB { get; set; }
        public int TotalElements { get; set; }
        public int TotalModelElements { get; set; }
        public int TotalLevels { get; set; }
        public int TotalGrids { get; set; }
        public int TotalViews { get; set; }
        public int TotalSheets { get; set; }
        public int TotalScopeBoxes { get; set; }
        public int TotalWarnings { get; set; }
        public int TotalFamilies { get; set; }
        public int TotalTypes { get; set; }
        public int TotalWorksetsUsed { get; set; }
        public int TotalSystemsUsed { get; set; }
        public int TotalMaterialsUsed { get; set; }
        public int TotalPrintViews { get; set; }
        public int TotalPrintSheets { get; set; }
        public int ViewsPlacedOnSheets { get; set; }
        public int RVTLinks { get; set; }
        public int DWGLinks { get; set; }
        public int PDFLinks { get; set; }
        public int ImageLinks { get; set; }
    }
}
