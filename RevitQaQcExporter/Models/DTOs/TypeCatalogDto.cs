namespace RevitQaQcExporter.Models.DTOs
{
    public class TypeCatalogDto : BaseSnapshotDto
    {
        public int TypeId { get; set; }
        public string TypeUniqueId { get; set; }
        public int FamilyId { get; set; }
        public string CategoryName { get; set; }
        public string FamilyName { get; set; }
        public string TypeName { get; set; }
        public bool IsElementType { get; set; }
    }
}
