using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace RevitExportDataBatch.Services
{
    public class BatchProcessorHandler : IExternalEventHandler
    {
        private BatchProcessorService? _processor;
        private Queue<string>? _filesToProcess;
        private string? _outputCsvPath;
        private bool _isProcessing;
        private int _totalFiles;

        public event EventHandler? ProcessingCompleted;
        public event EventHandler<string>? FileProcessed;

        public void Initialize(BatchProcessorService processor, Queue<string> files, string outputPath)
        {
            _processor = processor;
            _filesToProcess = files;
            _outputCsvPath = outputPath;
            _isProcessing = true;
            _totalFiles = files.Count;
        }

        public void Execute(UIApplication app)
        {
            if (!_isProcessing || _filesToProcess == null || _processor == null)
                return;

            try
            {
                // Procesar UN solo archivo
                if (_filesToProcess.Count > 0)
                {
                    var nextFile = _filesToProcess.Dequeue();
                    var filesRemaining = _filesToProcess.Count;
                    var filesProcessed = _totalFiles - filesRemaining - 1;

                    _processor.ProcessSingleFilePublic(nextFile);

                    FileProcessed?.Invoke(this, nextFile);
                }

                // Si quedan más archivos, continuar en el siguiente callback
                // Si no quedan más, exportar y finalizar
                if (_filesToProcess.Count == 0)
                {
                    if (_outputCsvPath != null)
                    {
                        _processor.ExportToCsvPublic(_outputCsvPath);
                    }

                    _processor.FinalizeProcessing();
                    _isProcessing = false;

                    ProcessingCompleted?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                _processor?.OnProgressChangedPublic($"ERROR CRÍTICO: {ex.Message}");
                _isProcessing = false;
                ProcessingCompleted?.Invoke(this, EventArgs.Empty);
            }
        }

        public string GetName()
        {
            return "BatchProcessorHandler";
        }

        public bool IsProcessing => _isProcessing;
        public int FilesRemaining => _filesToProcess?.Count ?? 0;
    }
}
