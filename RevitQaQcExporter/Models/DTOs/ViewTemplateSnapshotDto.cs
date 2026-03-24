namespace RevitQaQcExporter.Models.DTOs
{
    public class ViewTemplateSnapshotDto : BaseSnapshotDto
    {
        public int ViewTemplateId { get; set; }
        public string ViewTemplateName { get; set; }
        public string ViewType { get; set; }
        public bool IsUsed { get; set; }
        public int AppliedViewCount { get; set; }
    }
}
