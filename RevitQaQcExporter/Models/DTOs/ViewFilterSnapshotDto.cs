namespace RevitQaQcExporter.Models.DTOs
{
    public class ViewFilterSnapshotDto : BaseSnapshotDto
    {
        public int FilterId { get; set; }
        public string FilterName { get; set; }
        public bool IsUsed { get; set; }
        public int AppliedViewCount { get; set; }
        public bool IsPurgeCandidate { get; set; }
    }
}
