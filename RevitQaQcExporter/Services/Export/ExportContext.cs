using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Models.Configuration;
using RevitQaQcExporter.Models.Metadata;

namespace RevitQaQcExporter.Services.Export
{
    /// <summary>
    /// Centralized context for export operations containing all necessary metadata,
    /// configuration, and shared state across extractors and exporters.
    /// </summary>
    public class ExportContext
    {
        public string RunId { get; }
        public DateTime ExportedAtUtc { get; }
        public DateTime ExportedAtLocal { get; }
        
        public Document Document { get; }
        public string ModelId { get; }
        public string ModelName { get; }
        public string ModelPath { get; }
        public string CentralPath { get; }
        
        public ExportConfiguration Configuration { get; }
        
        public string RevitVersion { get; }
        public string UserName { get; }
        public string MachineName { get; }
        public string PluginVersion { get; }
        
        public string OutputRootFolder { get; }
        public string OutputRunFolder { get; }
        public string ExportLogPath { get; }
        
        public ExportMetadata Metadata { get; }
        
        public List<string> Errors { get; }
        
        private readonly DateTime _startTime;

        public ExportContext(Document document, ExportConfiguration configuration, string outputBasePath)
        {
            if (document == null) throw new ArgumentNullException(nameof(document));
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));
            if (string.IsNullOrWhiteSpace(outputBasePath)) throw new ArgumentException("Output base path cannot be empty", nameof(outputBasePath));

            RunId = GenerateRunId();
            ExportedAtUtc = DateTime.UtcNow;
            ExportedAtLocal = DateTime.Now;
            _startTime = DateTime.Now;
            
            Document = document;
            ModelPath = document.PathName;
            ModelName = string.IsNullOrEmpty(ModelPath) ? "Unsaved_Model" : Path.GetFileNameWithoutExtension(ModelPath);
            CentralPath = document.IsWorkshared && document.GetWorksharingCentralModelPath() != null 
                ? ModelPathUtils.ConvertModelPathToUserVisiblePath(document.GetWorksharingCentralModelPath()) 
                : string.Empty;
            ModelId = GenerateModelId();
            
            Configuration = configuration;
            
            RevitVersion = document.Application.VersionNumber;
            UserName = Environment.UserName;
            MachineName = Environment.MachineName;
            PluginVersion = GetPluginVersion();
            
            OutputRootFolder = Path.Combine(outputBasePath, "exports", SanitizeFolderName(configuration.ProjectCode),
                SanitizeFolderName(configuration.Discipline), SanitizeFolderName(ModelName), RunId);
            
            OutputRunFolder = OutputRootFolder;
            ExportLogPath = Path.Combine(OutputRunFolder, "export_log.txt");
            
            Directory.CreateDirectory(OutputRunFolder);
            
            Metadata = new ExportMetadata
            {
                RunId = RunId,
                ExportedAtUtc = ExportedAtUtc,
                ExportedAtLocal = ExportedAtLocal,
                ProjectCode = configuration.ProjectCode,
                Discipline = configuration.Discipline,
                ModelName = ModelName,
                ModelPath = ModelPath,
                RevitVersion = RevitVersion,
                PluginVersion = PluginVersion,
                RulesVersion = configuration.RulesVersion,
                UserName = UserName,
                MachineName = MachineName,
                OutputFolder = OutputRunFolder,
                Status = "InProgress"
            };
            
            Errors = new List<string>();
            
            LogInfo($"Export started - RunId: {RunId}");
            LogInfo($"Model: {ModelName}");
            LogInfo($"Output: {OutputRunFolder}");
        }

        private string GenerateRunId()
        {
            return $"Run_{DateTime.Now:yyyyMMdd_HHmmss_fff}";
        }

        private string GenerateModelId()
        {
            var baseName = string.IsNullOrEmpty(ModelPath) ? "UnsavedModel" : Path.GetFileNameWithoutExtension(ModelPath);
            var pathHash = string.IsNullOrEmpty(ModelPath) ? "00000" : Math.Abs(ModelPath.GetHashCode()).ToString().Substring(0, 5);
            return $"{baseName}_{pathHash}";
        }

        private string GetPluginVersion()
        {
            try
            {
                var version = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                return version?.ToString() ?? "1.0.0.0";
            }
            catch
            {
                return "1.0.0.0";
            }
        }

        private string SanitizeFolderName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "Unknown";
            
            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (var c in invalidChars)
            {
                name = name.Replace(c, '_');
            }
            return name.Trim();
        }

        public void LogInfo(string message)
        {
            Log("INFO", message);
        }

        public void LogError(string message, Exception ex = null)
        {
            var fullMessage = ex != null ? $"{message} - Exception: {ex.Message}" : message;
            Log("ERROR", fullMessage);
            Errors.Add(fullMessage);
            Metadata.ErrorCount++;
            Metadata.Errors.Add(fullMessage);
        }

        public void LogWarning(string message)
        {
            Log("WARNING", message);
        }

        private void Log(string level, string message)
        {
            try
            {
                var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
                File.AppendAllText(ExportLogPath, logMessage + Environment.NewLine);
            }
            catch
            {
            }
        }

        public void RegisterExportedFile(string fileName)
        {
            Metadata.ExportedFiles.Add(fileName);
        }

        public void Finalize(bool success)
        {
            var endTime = DateTime.Now;
            Metadata.DurationSeconds = (endTime - _startTime).TotalSeconds;
            Metadata.Status = success && Errors.Count == 0 ? "Success" : (Errors.Count > 0 ? "CompletedWithErrors" : "Failed");
            
            LogInfo($"Export completed - Status: {Metadata.Status}, Duration: {Metadata.DurationSeconds:F2}s, Errors: {Errors.Count}");
        }

        public void PopulateBaseFields<T>(T dto) where T : Models.DTOs.BaseSnapshotDto
        {
            dto.RunId = RunId;
            dto.ModelId = ModelId;
            dto.ExportedAtUtc = ExportedAtUtc;
            dto.RevitVersion = RevitVersion;
            dto.ProjectCode = Configuration.ProjectCode;
            dto.Discipline = Configuration.Discipline;
            dto.ModelName = ModelName;
        }
    }
}
