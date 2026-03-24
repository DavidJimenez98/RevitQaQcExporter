using System;

namespace RevitQaQcExporter.Models.DTOs
{
    /// <summary>
    /// Base class for all snapshot DTOs containing common traceability fields.
    /// </summary>
    public abstract class BaseSnapshotDto
    {
        public string RunId { get; set; }
        public string ModelId { get; set; }
        public DateTime ExportedAtUtc { get; set; }
        public string RevitVersion { get; set; }
        public string ProjectCode { get; set; }
        public string Discipline { get; set; }
        public string ModelName { get; set; }
    }
}
