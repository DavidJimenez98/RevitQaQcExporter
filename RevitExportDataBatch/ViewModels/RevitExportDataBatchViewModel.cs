using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Autodesk.Revit.UI;
using CommunityToolkit.Mvvm.Input;
using RevitExportDataBatch.Helpers;
using RevitExportDataBatch.Services;

namespace RevitExportDataBatch.ViewModels
{
    public sealed class RevitExportDataBatchViewModel : ObservableObject
    {
        private readonly UIApplication _uiApplication;
        private BatchProcessorService? _batchProcessor;
        private readonly BatchProcessorHandler _handler;
        private readonly ExternalEvent _externalEvent;
        private Queue<string>? _filesToProcess;
        private string? _currentOutputPath;
        private System.Windows.Window? _parentWindow;

        private string _inputFolderPath = string.Empty;
        private string _outputFolderPath = string.Empty;
        private string _logText = string.Empty;
        private int _progressPercentage;
        private bool _isProcessing;

        public RevitExportDataBatchViewModel(UIApplication uiApplication)
        {
            _uiApplication = uiApplication;
            _handler = new BatchProcessorHandler();
            _externalEvent = ExternalEvent.Create(_handler);

            _handler.FileProcessed += OnFileProcessed;
            _handler.ProcessingCompleted += OnProcessingCompleted;

            BrowseInputFolderCommand = new RelayCommand(BrowseInputFolder);
            BrowseOutputFolderCommand = new RelayCommand(BrowseOutputFolder);
            StartProcessCommand = new RelayCommand(StartProcess, CanStartProcess);

            LogText = "Esperando para iniciar...\n";
        }

        public void SetParentWindow(System.Windows.Window window)
        {
            _parentWindow = window;
        }

        public string InputFolderPath
        {
            get => _inputFolderPath;
            set
            {
                if (SetProperty(ref _inputFolderPath, value))
                {
                    StartProcessCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public string OutputFolderPath
        {
            get => _outputFolderPath;
            set
            {
                if (SetProperty(ref _outputFolderPath, value))
                {
                    StartProcessCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public string LogText
        {
            get => _logText;
            set => SetProperty(ref _logText, value);
        }

        public int ProgressPercentage
        {
            get => _progressPercentage;
            set => SetProperty(ref _progressPercentage, value);
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                if (SetProperty(ref _isProcessing, value))
                {
                    StartProcessCommand.NotifyCanExecuteChanged();
                }
            }
        }

        public RelayCommand BrowseInputFolderCommand { get; }
        public RelayCommand BrowseOutputFolderCommand { get; }
        public RelayCommand StartProcessCommand { get; }

        private void BrowseInputFolder()
        {
            var selectedPath = FolderPickerHelper.SelectFolder("Seleccione la carpeta que contiene los archivos RVT");

            if (!string.IsNullOrEmpty(selectedPath))
            {
                InputFolderPath = selectedPath;
                AddLog($"Carpeta de entrada seleccionada: {InputFolderPath}");
            }
        }

        private void BrowseOutputFolder()
        {
            var selectedPath = FolderPickerHelper.SelectFolder("Seleccione la carpeta donde guardar el archivo CSV");

            if (!string.IsNullOrEmpty(selectedPath))
            {
                OutputFolderPath = selectedPath;
                AddLog($"Carpeta de salida seleccionada: {OutputFolderPath}");
            }
        }

        private bool CanStartProcess()
        {
            return !IsProcessing &&
                   !string.IsNullOrEmpty(InputFolderPath) &&
                   Directory.Exists(InputFolderPath) &&
                   !string.IsNullOrEmpty(OutputFolderPath) &&
                   Directory.Exists(OutputFolderPath);
        }

        private async Task StartProcessAsync()
        {
            IsProcessing = true;
            ProgressPercentage = 0;
            LogText = string.Empty;

            try
            {
                AddLog("=== INICIANDO PROCESO DE BATCH ===");
                AddLog($"Carpeta de entrada: {InputFolderPath}");
                AddLog($"Carpeta de salida: {OutputFolderPath}");
                AddLog("");

                // Obtener lista de archivos
                var rvtFiles = Directory.GetFiles(InputFolderPath, "*.rvt", SearchOption.AllDirectories).ToList();

                if (rvtFiles.Count == 0)
                {
                    AddLog("ERROR: No se encontraron archivos RVT en la carpeta seleccionada.");
                    IsProcessing = false;
                    return;
                }

                AddLog($"Se encontraron {rvtFiles.Count} archivos RVT.");
                AddLog("");

                _batchProcessor = new BatchProcessorService(_uiApplication);
                _batchProcessor.ProgressChanged += OnBatchProgressChanged;
                _batchProcessor.PercentageChanged += OnBatchPercentageChanged;
                _batchProcessor.InitializeProcessing(rvtFiles.Count);

                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                _currentOutputPath = Path.Combine(OutputFolderPath, $"RevitExport_{timestamp}.csv");

                // Crear cola de archivos a procesar
                _filesToProcess = new Queue<string>(rvtFiles);

                // Inicializar handler
                _handler.Initialize(_batchProcessor, _filesToProcess, _currentOutputPath);

                AddLog("⏳ Iniciando procesamiento...");
                AddLog("   (La ventana se cerrará automáticamente)");
                AddLog("   (El procesamiento continuará en background)");
                AddLog("");

                // Pequeño delay para que el usuario vea el mensaje
                await Task.Delay(800);

                // Cerrar la ventana automáticamente para que ExternalEvent pueda ejecutarse
                if (_parentWindow != null)
                {
                    _parentWindow.Dispatcher.Invoke(() => _parentWindow.Close());
                }

                // El procesamiento se iniciará en el evento Window.Closed
            }
            catch (Exception ex)
            {
                AddLog("");
                AddLog($"ERROR: {ex.Message}");
                AddLog($"StackTrace: {ex.StackTrace}");
                IsProcessing = false;
            }
        }

        private void StartProcess()
        {
            _ = StartProcessAsync();
        }

        public void StartProcessingAfterWindowClose()
        {
            // Este método se llama cuando la ventana se cierra
            if (_handler != null && _filesToProcess != null && _filesToProcess.Count > 0)
            {
                // Mostrar TaskDialog inicial
                TaskDialog.Show(
                    "Procesamiento Iniciado",
                    $"Procesando {_filesToProcess.Count} archivos RVT en background.\n\n" +
                    "El proceso puede tardar varios minutos.\n" +
                    "Recibirás una notificación cuando finalice.",
                    TaskDialogCommonButtons.Ok);

                // Iniciar el procesamiento
                _externalEvent.Raise();
            }
        }

        private void OnFileProcessed(object? sender, string fileName)
        {
            // Se procesó un archivo, disparar evento para procesar el siguiente
            if (_handler != null && _handler.IsProcessing && _handler.FilesRemaining > 0)
            {
                // Continuar con el siguiente archivo
                _externalEvent.Raise();
            }
        }

        private void OnProcessingCompleted(object? sender, EventArgs e)
        {
            if (_batchProcessor != null)
            {
                _batchProcessor.ProgressChanged -= OnBatchProgressChanged;
                _batchProcessor.PercentageChanged -= OnBatchPercentageChanged;
            }

            // Mostrar TaskDialog final con resultado
            var totalFiles = _batchProcessor?.TotalFiles ?? 0;
            var message = $"Proceso completado exitosamente.\n\n" +
                         $"Archivos procesados: {totalFiles}\n\n" +
                         $"Archivo CSV generado:\n{_currentOutputPath}\n\n" +
                         $"Puedes abrir el archivo para ver los resultados.";

            TaskDialog.Show(
                "Exportación Completada",
                message,
                TaskDialogCommonButtons.Ok);

            IsProcessing = false;
        }

        private void OnBatchProgressChanged(object? sender, string message)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() => AddLog(message));
        }

        private void OnBatchPercentageChanged(object? sender, int percentage)
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() => ProgressPercentage = percentage);
        }

        private void AddLog(string message)
        {
            LogText += $"{DateTime.Now:HH:mm:ss} - {message}\n";
        }
    }
}