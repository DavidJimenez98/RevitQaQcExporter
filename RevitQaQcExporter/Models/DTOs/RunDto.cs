using System;

namespace RevitQaQcExporter.Models.DTOs
{
    public class RunDto
    {
        public string RunId { get; set; }
        public string ProjectCode { get; set; }
        public string Discipline { get; set; }
        public string ModelName { get; set; }
        public string ModelPath { get; set; }
        public DateTime ExportedAtUtc { get; set; }
        public DateTime ExportedAtLocal { get; set; }
        public string RevitVersion { get; set; }
        public string UserName { get; set; }
        public string MachineName { get; set; }
        public string PluginVersion { get; set; }
        public string RulesVersion { get; set; }
        public bool IsWorkshared { get; set; }
        public string CentralPath { get; set; }
    }
}
