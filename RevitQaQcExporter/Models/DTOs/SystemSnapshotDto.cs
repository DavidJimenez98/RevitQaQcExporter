namespace RevitQaQcExporter.Models.DTOs
{
    public class SystemSnapshotDto : BaseSnapshotDto
    {
        public int SystemId { get; set; }
        public string SystemName { get; set; }
        public string SystemClassification { get; set; }
        public string CategoryName { get; set; }
        public int UsedElementCount { get; set; }
    }
}
