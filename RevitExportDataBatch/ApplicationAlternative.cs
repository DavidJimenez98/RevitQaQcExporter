using System;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using RevitExportDataBatch.Commands;

namespace RevitExportDataBatch
{
    /// <summary>
    ///     Application entry point (ALTERNATIVA SIMPLE)
    /// </summary>
    [UsedImplicitly]
    public class ApplicationAlternative : ExternalApplication
    {
        public override void OnStartup()
        {
            CreateRibbon();
        }

        private void CreateRibbon()
        {
            // ALTERNATIVA: Crear panel en el tab "Add-Ins" por defecto (más simple)
            var panel = this.Application.CreateRibbonPanel("RevitExportDataBatch");

            var pushButtonData = new PushButtonData(
                "ExecuteButton",
                "Batch Export\nData",
                typeof(StartupCommand).Assembly.Location,
                typeof(StartupCommand).FullName);

            var pushButton = panel.AddItem(pushButtonData) as PushButton;

            if (pushButton != null)
            {
                pushButton.ToolTip = "Exportar datos de modelos RVT en batch";
                pushButton.LongDescription = "Procesa múltiples archivos RVT y exporta la información de elementos a un archivo CSV consolidado.";

                try
                {
                    var assemblyPath = typeof(ApplicationAlternative).Assembly.Location;
                    var assemblyDir = System.IO.Path.GetDirectoryName(assemblyPath);
                    var icon16Path = System.IO.Path.Combine(assemblyDir, "Resources", "Icons", "RibbonIcon16.png");
                    var icon32Path = System.IO.Path.Combine(assemblyDir, "Resources", "Icons", "RibbonIcon32.png");

                    if (System.IO.File.Exists(icon16Path) && System.IO.File.Exists(icon32Path))
                    {
                        pushButton.Image = new System.Windows.Media.Imaging.BitmapImage(new Uri(icon16Path));
                        pushButton.LargeImage = new System.Windows.Media.Imaging.BitmapImage(new Uri(icon32Path));
                    }
                }
                catch
                {
                    // Si no se pueden cargar los iconos, el botón funcionará sin ellos
                }
            }
        }
    }
}
