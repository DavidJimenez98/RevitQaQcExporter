namespace RevitQaQcExporter.Models.DTOs
{
    public class ScopeBoxSnapshotDto : BaseSnapshotDto
    {
        public int ScopeBoxId { get; set; }
        public string ScopeBoxUniqueId { get; set; }
        public string ScopeBoxName { get; set; }
        public bool IsUsed { get; set; }
        public int UsedByViewsCount { get; set; }
    }
}
