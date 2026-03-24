namespace RevitQaQcExporter.Models.DTOs
{
    public class ElementSnapshotDto : BaseSnapshotDto
    {
        public int ElementId { get; set; }
        public string UniqueId { get; set; }
        public string CategoryName { get; set; }
        public int CategoryId { get; set; }
        public int FamilyId { get; set; }
        public string FamilyName { get; set; }
        public int TypeId { get; set; }
        public string TypeName { get; set; }
        public string ClassName { get; set; }
        public int WorksetId { get; set; }
        public string WorksetName { get; set; }
        public int LevelId { get; set; }
        public string LevelName { get; set; }
        public string DesignOption { get; set; }
        public string PhaseCreated { get; set; }
        public string PhaseDemolished { get; set; }
        public bool IsElementType { get; set; }
        public bool IsViewSpecific { get; set; }
        public bool IsPinned { get; set; }
        public int GroupId { get; set; }
        public int AssemblyId { get; set; }
        public int HostElementId { get; set; }
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public string RoomNumber { get; set; }
        public int SpaceId { get; set; }
        public string SpaceName { get; set; }
        public string SpaceNumber { get; set; }
        public int SystemId { get; set; }
        public string SystemName { get; set; }
        public string SystemClassification { get; set; }
    }
}
