using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace RevitQaQcExporter.Services.Export
{
    /// <summary>
    /// JSON export service using System.Text.Json for metadata and configuration serialization.
    /// </summary>
    public class JsonExportService
    {
        private readonly ExportContext _context;
        private readonly JsonSerializerOptions _options;

        public JsonExportService(ExportContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));

            _options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                Converters =
                {
                    new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
                }
            };
        }

        public void ExportToJson<T>(T data, string fileName)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name cannot be empty", nameof(fileName));

            try
            {
                var filePath = Path.Combine(_context.OutputRunFolder, fileName);
                
                _context.LogInfo($"Exporting JSON to {fileName}");

                var json = JsonSerializer.Serialize(data, _options);
                File.WriteAllText(filePath, json);

                _context.RegisterExportedFile(fileName);
                _context.LogInfo($"Successfully exported {fileName}");
            }
            catch (Exception ex)
            {
                _context.LogError($"Failed to export JSON {fileName}", ex);
                throw;
            }
        }

        public void ExportMetadata()
        {
            try
            {
                ExportToJson(_context.Metadata, "metadata.json");
            }
            catch (Exception ex)
            {
                _context.LogError("Failed to export metadata.json", ex);
            }
        }

        public T LoadFromJson<T>(string filePath)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Configuration file not found: {filePath}");

            try
            {
                var json = File.ReadAllText(filePath);
                return JsonSerializer.Deserialize<T>(json, _options);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load JSON from {filePath}", ex);
            }
        }
    }
}
