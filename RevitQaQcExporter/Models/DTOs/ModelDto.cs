namespace RevitQaQcExporter.Models.DTOs
{
    public class ModelDto : BaseSnapshotDto
    {
        public string ModelPath { get; set; }
        public string CentralPath { get; set; }
        public string ProjectInformation_Name { get; set; }
        public string ProjectInformation_Number { get; set; }
        public string ProjectAddress { get; set; }
        public string ClientName { get; set; }
        public string BuildingName { get; set; }
        public bool IsWorkshared { get; set; }
        public string ActiveWorksetName { get; set; }
        public double FileSizeMB { get; set; }
    }
}
