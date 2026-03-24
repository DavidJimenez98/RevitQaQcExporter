namespace RevitQaQcExporter.Models.DTOs
{
    public class LevelSnapshotDto : BaseSnapshotDto
    {
        public int LevelElementId { get; set; }
        public string LevelUniqueId { get; set; }
        public string LevelName { get; set; }
        public double ElevationInternal { get; set; }
        public double ElevationProject { get; set; }
        public double ElevationShared { get; set; }
        public bool IsMonitored { get; set; }
        public bool IsPinned { get; set; }
        public string WorksetName { get; set; }
        public string HeightParameterValue { get; set; }
        public string Comments { get; set; }
    }
}
