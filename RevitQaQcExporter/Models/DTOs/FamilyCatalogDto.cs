namespace RevitQaQcExporter.Models.DTOs
{
    public class FamilyCatalogDto : BaseSnapshotDto
    {
        public int FamilyId { get; set; }
        public string FamilyUniqueId { get; set; }
        public string FamilyName { get; set; }
        public string FamilyCategory { get; set; }
        public bool IsInPlace { get; set; }
        public bool IsEditable { get; set; }
        public bool IsSystemFamily { get; set; }
        public string SourceKind { get; set; }
    }
}
