namespace RevitQaQcExporter.Models.DTOs
{
    public class TypeUsageSnapshotDto : BaseSnapshotDto
    {
        public int TypeId { get; set; }
        public int FamilyId { get; set; }
        public string CategoryName { get; set; }
        public string FamilyName { get; set; }
        public string TypeName { get; set; }
        public int InstanceCount { get; set; }
        public bool IsPurgeCandidate { get; set; }
    }
}
