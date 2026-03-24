using System.Collections.Generic;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Services.Export;

namespace RevitQaQcExporter.Services.Extractors
{
    /// <summary>
    /// Interface for all data extractors.
    /// Returns IEnumerable to allow streaming writes — only one record
    /// is held in memory at a time, avoiding RAM exhaustion on large models.
    /// </summary>
    public interface IDataExtractor<T>
    {
        IEnumerable<T> Extract(Document document, ExportContext context);
        string GetOutputFileName();
    }
}
