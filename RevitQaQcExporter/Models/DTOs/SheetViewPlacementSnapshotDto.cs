namespace RevitQaQcExporter.Models.DTOs
{
    public class SheetViewPlacementSnapshotDto : BaseSnapshotDto
    {
        public int SheetId { get; set; }
        public string SheetNumber { get; set; }
        public int ViewId { get; set; }
        public string ViewName { get; set; }
        public string ViewType { get; set; }
    }
}
