namespace RevitQaQcExporter.Models.DTOs
{
    public class MaterialSnapshotDto : BaseSnapshotDto
    {
        public int MaterialId { get; set; }
        public string MaterialName { get; set; }
        public string MaterialClass { get; set; }
        public string MaterialCategory { get; set; }
        public int UsedElementCount { get; set; }
    }
}
