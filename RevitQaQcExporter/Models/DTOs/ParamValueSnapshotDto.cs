namespace RevitQaQcExporter.Models.DTOs
{
    public class ParamValueSnapshotDto : BaseSnapshotDto
    {
        public int ElementId { get; set; }
        public string UniqueId { get; set; }
        public string ParameterName { get; set; }
        public string ParameterGuid { get; set; }
        public string ParameterGroup { get; set; }
        public string ScopeType { get; set; }
        public string StorageType { get; set; }
        public bool IsShared { get; set; }
        public bool IsBuiltIn { get; set; }
        public bool HasValue { get; set; }
        public string ValueAsString { get; set; }
        public double? ValueAsDouble { get; set; }
        public int? ValueAsInteger { get; set; }
        public int? ValueAsElementId { get; set; }
        public string ParameterClassification { get; set; }
    }
}
