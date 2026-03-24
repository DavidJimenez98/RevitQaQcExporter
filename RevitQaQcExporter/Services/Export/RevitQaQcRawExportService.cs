using System;
using System.Diagnostics;
using Autodesk.Revit.DB;
using RevitQaQcExporter.Services.Extractors;

namespace RevitQaQcExporter.Services.Export
{
    /// <summary>
    /// Main orchestrator service that coordinates all extractors and exporters.
    /// Executes the complete raw data export pipeline without calculating QA/QC KPIs.
    /// </summary>
    public class RevitQaQcRawExportService
    {
        private readonly ExportContext _context;
        private readonly CsvExportService _csvExporter;
        private readonly JsonExportService _jsonExporter;

        public RevitQaQcRawExportService(ExportContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _csvExporter = new CsvExportService(context);
            _jsonExporter = new JsonExportService(context);
        }

        /// <summary>
        /// Executes the complete export process orchestrating all extractors.
        /// </summary>
        public bool ExecuteExport()
        {
            try
            {
                _context.LogInfo("=== Starting QA/QC Raw Data Export ===");

                var document = _context.Document;
                var sw = Stopwatch.StartNew();

                ExtractAndExport(new RunExtractor(), document);
                ExtractAndExport(new ModelExtractor(), document);
                ExtractAndExport(new LevelsExtractor(), document);
                ExtractAndExport(new GridsExtractor(), document);
                ExtractAndExport(new FamiliesExtractor(), document);
                ExtractAndExport(new TypesExtractor(), document);
                ExtractAndExport(new TypeUsageExtractor(), document);
                ExtractAndExport(new ElementsExtractor(), document);
                ExtractAndExport(new ParametersExtractor(), document);
                ExtractAndExport(new WorksetsExtractor(), document);
                ExtractAndExport(new SystemsExtractor(), document);
                ExtractAndExport(new MaterialsExtractor(), document);
                ExtractAndExport(new MaterialAssignmentsExtractor(), document);
                ExtractAndExport(new ViewsExtractor(), document);
                ExtractAndExport(new SheetsExtractor(), document);
                ExtractAndExport(new SheetViewPlacementsExtractor(), document);
                ExtractAndExport(new TitleBlocksExtractor(), document);
                ExtractAndExport(new ViewTemplatesExtractor(), document);
                ExtractAndExport(new ViewFiltersExtractor(), document);
                ExtractAndExport(new ScopeBoxesExtractor(), document);
                ExtractAndExport(new WarningsExtractor(), document);
                ExtractAndExport(new LinksExtractor(), document);
                ExtractAndExport(new CoordinatesExtractor(), document);
                ExtractAndExport(new ModelMetricsExtractor(), document);

                sw.Stop();
                _context.LogInfo($"=== Export Completed in {sw.Elapsed.TotalSeconds:F2} seconds ===");

                _jsonExporter.ExportMetadata();

                _context.Finalize(true);

                return true;
            }
            catch (Exception ex)
            {
                _context.LogError("Critical error during export", ex);
                _context.Finalize(false);
                return false;
            }
        }

        /// <summary>
        /// Generic method to extract and export data from any extractor.
        /// Continues execution even if individual extractors fail.
        /// </summary>
        private void ExtractAndExport<T>(IDataExtractor<T> extractor, Document document)
        {
            try
            {
                _context.LogInfo($"Extracting: {extractor.GetOutputFileName()}");
                var data = extractor.Extract(document, _context);
                _csvExporter.ExportToCsv(data, extractor.GetOutputFileName());
            }
            catch (Exception ex)
            {
                _context.LogError($"Failed to extract {extractor.GetOutputFileName()}", ex);
            }
            finally
            {
                // Release any short-lived objects from this extractor before the next one runs
                GC.Collect(0, GCCollectionMode.Optimized);
            }
        }
    }
}
