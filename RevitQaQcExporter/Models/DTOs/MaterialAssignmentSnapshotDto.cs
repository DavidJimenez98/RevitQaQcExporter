namespace RevitQaQcExporter.Models.DTOs
{
    public class MaterialAssignmentSnapshotDto : BaseSnapshotDto
    {
        public int ElementId { get; set; }
        public string UniqueId { get; set; }
        public int MaterialId { get; set; }
        public string MaterialName { get; set; }
        public string SourceObject { get; set; }
        public string QuantityHint { get; set; }
    }
}
