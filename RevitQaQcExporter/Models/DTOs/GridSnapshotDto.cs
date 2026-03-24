namespace RevitQaQcExporter.Models.DTOs
{
    public class GridSnapshotDto : BaseSnapshotDto
    {
        public int GridElementId { get; set; }
        public string GridUniqueId { get; set; }
        public string GridName { get; set; }
        public bool IsMonitored { get; set; }
        public bool IsPinned { get; set; }
        public string WorksetName { get; set; }
        public string Comments { get; set; }
    }
}
