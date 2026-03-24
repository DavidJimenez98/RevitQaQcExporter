using System;
using System.Collections.Generic;

namespace RevitQaQcExporter.Models.Metadata
{
    /// <summary>
    /// Metadata generated after each export run summarizing the export process.
    /// </summary>
    public class ExportMetadata
    {
        public string RunId { get; set; }
        public DateTime ExportedAtUtc { get; set; }
        public DateTime ExportedAtLocal { get; set; }
        public string ProjectCode { get; set; }
        public string Discipline { get; set; }
        public string ModelName { get; set; }
        public string ModelPath { get; set; }
        public string RevitVersion { get; set; }
        public string PluginVersion { get; set; }
        public string RulesVersion { get; set; }
        public string UserName { get; set; }
        public string MachineName { get; set; }
        public string OutputFolder { get; set; }
        public List<string> ExportedFiles { get; set; } = new List<string>();
        public double DurationSeconds { get; set; }
        public string Status { get; set; }
        public int ErrorCount { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
    }
}
