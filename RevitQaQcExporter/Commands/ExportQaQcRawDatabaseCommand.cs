using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitQaQcExporter.Models.Configuration;
using RevitQaQcExporter.Services.Configuration;
using RevitQaQcExporter.Services.Export;
using RevitQaQcExporter.Views;

namespace RevitQaQcExporter.Commands
{
    /// <summary>
    /// Batch export command: opens every .rvt in the selected folder with optimal
    /// settings (detached from central, all worksets closed), exports QA/QC data
    /// and closes each model without saving.
    /// </summary>
    [Transaction(TransactionMode.ReadOnly)]
    [Regeneration(RegenerationOption.Manual)]
    public class ExportQaQcRawDatabaseCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                var uiApp = commandData.Application;
                var app   = uiApp.Application;

                // ── Load configuration ────────────────────────────────────────
                ExportConfiguration config;
                try
                {
                    config = new ConfigurationService().LoadConfiguration();
                }
                catch (Exception ex)
                {
                    TaskDialog.Show("Configuration Error",
                        $"Failed to load configuration.\n\nError: {ex.Message}");
                    return Result.Cancelled;
                }

                // ── Default folders ───────────────────────────────────────────
                var defaultModels = string.Empty;
                var activeDoc = uiApp.ActiveUIDocument?.Document;
                if (activeDoc != null && !string.IsNullOrEmpty(activeDoc.PathName))
                    defaultModels = Path.GetDirectoryName(activeDoc.PathName);

                // ── Show settings dialog ──────────────────────────────────────
                string modelsFolder, outputFolder;
                using (var dlg = new ExportSettingsDialog(defaultModels, config.OutputBasePath))
                {
                    if (dlg.ShowDialog() != DialogResult.OK)
                        return Result.Cancelled;

                    modelsFolder = dlg.ModelsFolder;
                    outputFolder = dlg.OutputFolder;
                }

                // ── Discover .rvt files ───────────────────────────────────────
                var rvtFiles = Directory.GetFiles(modelsFolder, "*.rvt",
                                                  SearchOption.TopDirectoryOnly);
                if (rvtFiles.Length == 0)
                {
                    TaskDialog.Show("No Models Found",
                        $"No .rvt files found in:\n{modelsFolder}");
                    return Result.Cancelled;
                }

                // ── Confirm batch ─────────────────────────────────────────────
                var confirm = TaskDialog.Show(
                    "Confirm Batch Export",
                    $"Found {rvtFiles.Length} model(s).\n\n" +
                    $"Models folder:\n{modelsFolder}\n\n" +
                    $"Output folder:\n{outputFolder}\n\n" +
                    $"Start export?",
                    TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No);

                if (confirm != TaskDialogResult.Yes)
                    return Result.Cancelled;

                // ── Build open options ONCE (reused for every model) ──────────
                // • Detach from central  → no worksharing UI prompts, no save-back risk
                // • Close ALL worksets   → minimal geometry loaded = fastest open
                // • No audit             → skip integrity check on open
                var openOptions = new OpenOptions
                {
                    Audit = false,
                    DetachFromCentralOption = DetachFromCentralOption.DetachAndPreserveWorksets
                };
                openOptions.SetOpenWorksetsConfiguration(
                    new WorksetConfiguration(WorksetConfigurationOption.CloseAllWorksets));

                // ── Batch loop ────────────────────────────────────────────────
                var succeeded = new List<string>();
                var failed    = new Dictionary<string, string>();
                var totalSw   = Stopwatch.StartNew();

                foreach (var filePath in rvtFiles)
                {
                    var modelName = Path.GetFileNameWithoutExtension(filePath);
                    Document doc  = null;
                    try
                    {
                        var modelPath = ModelPathUtils.ConvertUserVisiblePathToModelPath(filePath);
                        doc = app.OpenDocumentFile(modelPath, openOptions);

                        if (doc == null)
                            throw new InvalidOperationException("OpenDocumentFile returned null.");

                        var context       = new ExportContext(doc, config, outputFolder);
                        var exportService = new RevitQaQcRawExportService(context);
                        exportService.ExecuteExport();

                        succeeded.Add(modelName);
                    }
                    catch (Exception ex)
                    {
                        failed[modelName] = ex.Message;
                    }
                    finally
                    {
                        // Always close without saving — even on error
                        try { doc?.Close(false); } catch { /* ignore close errors */ }
                        // Force GC after each model to free Revit-managed objects and DTO memory
                        GC.Collect(2, GCCollectionMode.Forced);
                        GC.WaitForPendingFinalizers();
                        GC.Collect(2, GCCollectionMode.Forced);
                    }
                }

                totalSw.Stop();

                // ── Summary ───────────────────────────────────────────────────
                ShowBatchSummary(succeeded, failed, outputFolder, totalSw.Elapsed);
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                TaskDialog.Show("Critical Error",
                    $"A critical error occurred:\n\n{ex.Message}");
                return Result.Failed;
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        private static void ShowBatchSummary(
            List<string> succeeded,
            Dictionary<string, string> failed,
            string outputFolder,
            TimeSpan elapsed)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Batch export completed in {elapsed.TotalSeconds:F1} s.");
            sb.AppendLine();
            sb.AppendLine($"✓  Succeeded : {succeeded.Count}");
            sb.AppendLine($"✗  Failed    : {failed.Count}");

            if (failed.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Failed models:");
                foreach (var kv in failed)
                    sb.AppendLine($"  • {kv.Key}: {kv.Value}");
            }

            if (succeeded.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine($"Output folder:\n{outputFolder}");
                sb.AppendLine("\nOpen output folder?");

                var btn = TaskDialog.Show("Batch Export Complete", sb.ToString(),
                    TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No);

                if (btn == TaskDialogResult.Yes)
                    Process.Start("explorer.exe", outputFolder);
            }
            else
            {
                TaskDialog.Show("Batch Export Complete", sb.ToString());
            }
        }
    }
}
