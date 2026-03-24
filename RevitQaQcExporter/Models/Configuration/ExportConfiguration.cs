using System.Collections.Generic;

namespace RevitQaQcExporter.Models.Configuration
{
    /// <summary>
    /// External configuration model for classifying datasets without recompiling.
    /// This configuration does NOT calculate KPIs inside Revit; only labels/classifies exported fields.
    /// </summary>
    public class ExportConfiguration
    {
        public string ProjectCode { get; set; }
        public string Discipline { get; set; }
        public string RulesVersion { get; set; }
        public string OutputBasePath { get; set; }
        
        public List<string> NDIParameters { get; set; } = new List<string>();
        public List<string> GeneralParameters { get; set; } = new List<string>();
        public List<string> BudgetParameters { get; set; } = new List<string>();
        public List<string> BrowserPrintGroupNames { get; set; } = new List<string>();
        public List<string> OfficialLevels { get; set; } = new List<string>();
        public List<string> OfficialGrids { get; set; } = new List<string>();
        public List<string> OfficialWorksets { get; set; } = new List<string>();
        public List<string> RequiredScopeBoxes { get; set; } = new List<string>();
        public List<string> RequiredSheetParameters { get; set; } = new List<string>();
        public List<string> CriticalWarningIds { get; set; } = new List<string>();
    }
}
