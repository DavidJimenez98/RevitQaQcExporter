namespace RevitQaQcExporter.Models.DTOs
{
    public class ViewSnapshotDto : BaseSnapshotDto
    {
        public int ViewId { get; set; }
        public string ViewUniqueId { get; set; }
        public string ViewName { get; set; }
        public string ViewType { get; set; }
        public bool IsTemplate { get; set; }
        public string SheetNumber { get; set; }
        public string SheetName { get; set; }
        public string BrowserOrganizationGroup { get; set; }
        public int ViewTemplateId { get; set; }
        public string ViewTemplateName { get; set; }
        public int ScopeBoxId { get; set; }
        public string ScopeBoxName { get; set; }
        public string Discipline { get; set; }
        public string DetailLevel { get; set; }
        public bool IsPlacedOnSheet { get; set; }
        public bool IsInPrintBrowserGroup { get; set; }
        public bool HasViewTemplateApplied { get; set; }
    }
}
