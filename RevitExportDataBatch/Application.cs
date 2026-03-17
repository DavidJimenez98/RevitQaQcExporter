using System;
using Autodesk.Revit.UI;
using Nice3point.Revit.Toolkit.External;
using RevitExportDataBatch.Commands;

namespace RevitExportDataBatch
{
    /// <summary>
    ///     Application entry point
    /// </summary>
    [UsedImplicitly]
    public class Application : ExternalApplication
    {
        public override void OnStartup()
        {
            CreateRibbon();
        }

        private void CreateRibbon()
        {
            // Tab principal para todas las herramientas de DJTools
            const string tabName = "DJTools";

            try
            {
                this.Application.CreateRibbonTab(tabName);
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                // El tab ya existe, continuar
            }

            // Panel "Data Export" - puedes agregar más paneles después
            var panel = this.Application.CreateRibbonPanel(tabName, "Data Export");

            // Botón 1: Revit Export Data Batch
            var pushButtonData = new PushButtonData(
                "RevitExportDataBatchButton",
                "Revit Export\nData Batch",
                typeof(StartupCommand).Assembly.Location,
                typeof(StartupCommand).FullName);

            var pushButton = panel.AddItem(pushButtonData) as PushButton;

            if (pushButton != null)
            {
                pushButton.ToolTip = "Revit Export Data Batch";
                pushButton.LongDescription = "Procesa múltiples archivos RVT y exporta la información de elementos a un archivo CSV consolidado.\n\n" +
                                            "Características:\n" +
                                            "• Procesamiento batch de archivos RVT\n" +
                                            "• Exporta todas las categorías schedulable\n" +
                                            "• Formato CSV con separador punto y coma (;)\n" +
                                            "• Optimizado para velocidad y memoria";

                try
                {
                    var assemblyPath = typeof(Application).Assembly.Location;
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

            // TODO: Agregar más herramientas aquí en el futuro
            // Ejemplo:
            // var panel2 = this.Application.CreateRibbonPanel(tabName, "Other Tools");
            // panel2.AddPushButton<OtherCommand>("Other Tool");
        }
    }
}