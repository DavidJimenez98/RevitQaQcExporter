namespace RevitQaQcExporter.Models.DTOs
{
    public class SheetSnapshotDto : BaseSnapshotDto
    {
        public int SheetId { get; set; }
        public string SheetUniqueId { get; set; }
        public string SheetNumber { get; set; }
        public string SheetName { get; set; }
        public int TitleBlockTypeId { get; set; }
        public string TitleBlockFamilyName { get; set; }
        public string TitleBlockTypeName { get; set; }
        public int PlacedViewsCount { get; set; }
    }
}
