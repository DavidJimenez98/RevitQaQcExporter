using Autodesk.Revit.Attributes;
using Nice3point.Revit.Toolkit.External;
using RevitExportDataBatch.ViewModels;
using RevitExportDataBatch.Views;

namespace RevitExportDataBatch.Commands
{
    /// <summary>
    ///     External command entry point.
    /// </summary>
    [UsedImplicitly]
    [Transaction(TransactionMode.Manual)]
    public class StartupCommand : ExternalCommand
    {
        public override void Execute()
        {
            var viewModel = new RevitExportDataBatchViewModel(UiApplication);
            var view = new RevitExportDataBatchView(viewModel);
            view.ShowDialog();
        }
    }
}