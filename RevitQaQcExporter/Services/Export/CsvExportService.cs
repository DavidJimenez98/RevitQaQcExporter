using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace RevitQaQcExporter.Services.Export
{
    /// <summary>
    /// Simple, robust CSV export service without external dependencies.
    /// Handles proper escaping and formatting for Excel compatibility.
    /// </summary>
    public class CsvExportService
    {
        private readonly ExportContext _context;

        public CsvExportService(ExportContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void ExportToCsv<T>(IEnumerable<T> data, string fileName)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("File name cannot be empty", nameof(fileName));

            try
            {
                var filePath = Path.Combine(_context.OutputRunFolder, fileName);

                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance)
                    .Where(p => p.CanRead)
                    .ToList();

                if (properties.Count == 0)
                {
                    _context.LogWarning($"No properties found for type {typeof(T).Name}");
                    return;
                }

                int count = 0;
                using (var writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    var header = string.Join(",", properties.Select(p => EscapeCsvField(p.Name)));
                    writer.WriteLine(header);

                    foreach (var item in data)
                    {
                        var values = properties.Select(p => GetPropertyValueAsString(p, item));
                        var row = string.Join(",", values.Select(v => EscapeCsvField(v)));
                        writer.WriteLine(row);
                        count++;
                    }
                }

                _context.RegisterExportedFile(fileName);
                _context.LogInfo($"Exported {fileName}: {count} records");
            }
            catch (Exception ex)
            {
                _context.LogError($"Failed to export {fileName}", ex);
                throw;
            }
        }

        private string GetPropertyValueAsString(PropertyInfo property, object obj)
        {
            try
            {
                var value = property.GetValue(obj);

                if (value == null)
                    return string.Empty;

                if (value is DateTime dateTime)
                    return dateTime.ToString("yyyy-MM-dd HH:mm:ss");

                if (value is bool boolValue)
                    return boolValue ? "True" : "False";

                if (value is double doubleValue)
                    return doubleValue.ToString("G17");

                if (property.PropertyType.IsGenericType && 
                    property.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    return value.ToString();
                }

                return value.ToString();
            }
            catch
            {
                return string.Empty;
            }
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return string.Empty;

            bool needsEscaping = field.Contains(",") || 
                                 field.Contains("\"") || 
                                 field.Contains("\n") || 
                                 field.Contains("\r");

            if (!needsEscaping)
                return field;

            var escaped = field.Replace("\"", "\"\"");

            return $"\"{escaped}\"";
        }

        public void ExportBatch<T>(Dictionary<string, List<T>> datasets)
        {
            if (datasets == null) throw new ArgumentNullException(nameof(datasets));

            foreach (var kvp in datasets)
            {
                try
                {
                    ExportToCsv(kvp.Value, kvp.Key);
                }
                catch (Exception ex)
                {
                    _context.LogError($"Failed to export dataset {kvp.Key} in batch", ex);
                }
            }
        }
    }
}
