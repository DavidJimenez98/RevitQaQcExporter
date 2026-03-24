namespace RevitQaQcExporter.Models.DTOs
{
    public class TitleBlockSnapshotDto : BaseSnapshotDto
    {
        public int SheetId { get; set; }
        public string SheetNumber { get; set; }
        public int TitleBlockInstanceId { get; set; }
        public int TitleBlockTypeId { get; set; }
        public string TitleBlockFamilyName { get; set; }
        public string TitleBlockTypeName { get; set; }
    }
}
