namespace RevitQaQcExporter.Models.DTOs
{
    public class WorksetSnapshotDto : BaseSnapshotDto
    {
        public int WorksetId { get; set; }
        public string WorksetName { get; set; }
        public string WorksetKind { get; set; }
        public bool IsOpen { get; set; }
        public bool IsVisibleByDefault { get; set; }
        public int UsedElementCount { get; set; }
    }
}
