namespace RevitQaQcExporter.Models.DTOs
{
    public class LinkSnapshotDto : BaseSnapshotDto
    {
        public int LinkElementId { get; set; }
        public string LinkType { get; set; }
        public string LinkName { get; set; }
        public string LinkPath { get; set; }
        public bool IsLoaded { get; set; }
        public bool IsImported { get; set; }
        public string CategoryName { get; set; }
        public string FileExtension { get; set; }
        public string LinkStatus { get; set; }
    }
}
