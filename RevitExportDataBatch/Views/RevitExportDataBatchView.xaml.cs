using RevitExportDataBatch.ViewModels;

namespace RevitExportDataBatch.Views
{
    public sealed partial class RevitExportDataBatchView
    {
        private readonly RevitExportDataBatchViewModel _viewModel;

        public RevitExportDataBatchView(RevitExportDataBatchViewModel viewModel)
        {
            _viewModel = viewModel;
            DataContext = viewModel;
            InitializeComponent();

            // Pasar referencia de la ventana al ViewModel para poder cerrarla
            _viewModel.SetParentWindow(this);

            // Suscribirse al evento Closed para iniciar procesamiento
            Closed += OnWindowClosed;
        }

        private void OnWindowClosed(object? sender, System.EventArgs e)
        {
            // Cuando la ventana se cierra, iniciar el procesamiento en background
            _viewModel.StartProcessingAfterWindowClose();
        }
    }
}