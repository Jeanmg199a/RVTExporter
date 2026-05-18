using Autodesk.Revit.UI;
using System;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace RevitExporter
    {
        public class App : IExternalApplication
        {
            public Result OnStartup(UIControlledApplication application)
            {
                string tabName = "BIM Tools";

                try
                {
                    application.CreateRibbonTab(tabName);
                }
                catch
                {
                }

                RibbonPanel panel = application.CreateRibbonPanel(tabName, "Schedules");

                string assemblyPath = Assembly.GetExecutingAssembly().Location;

                PushButtonData buttonData = new PushButtonData(
                    "ExportSchedules",
                    "Exportar\nSchedules",
                    assemblyPath,
                    "RevitExporter.Command"
                );

                PushButton button = panel.AddItem(buttonData) as PushButton;
            string icon32 = @"C:\RVT Exporter\Icono\mprExportToExcel_32x32.png";
            string icon16 = @"C:\RVT Exporter\Icono\mprExportToExcel_16x16.png";

            button.LargeImage = new BitmapImage(new Uri(icon32));
            button.Image = new BitmapImage(new Uri(icon16));

            button.ToolTip = "Exporta schedules seleccionados a CSV.";

                return Result.Succeeded;
            }

            public Result OnShutdown(UIControlledApplication application)
            {
                return Result.Succeeded;
            }
        }
    }