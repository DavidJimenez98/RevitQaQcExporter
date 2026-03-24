namespace RevitQaQcExporter.Models.DTOs
{
    public class WarningSnapshotDto : BaseSnapshotDto
    {
        public int WarningIndex { get; set; }
        public string FailureDefinitionId { get; set; }
        public string Severity { get; set; }
        public string Description { get; set; }
        public string FailingElementIds { get; set; }
        public string AdditionalElementIds { get; set; }
    }
}
