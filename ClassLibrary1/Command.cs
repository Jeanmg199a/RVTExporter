using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using RevitExporter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace RevitExporter
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(
            ExternalCommandData commandData,
            ref string message,
            ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();

            folderDialog.Description = "Seleccionar carpeta de exportación";

            folderDialog.ShowNewFolderButton = true;

            folderDialog.SelectedPath =
                Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            if (folderDialog.ShowDialog() != DialogResult.OK)
            {
                return Result.Cancelled;
            }

            string folder = folderDialog.SelectedPath;

            List<ViewSchedule> schedules = new FilteredElementCollector(doc)
    .OfClass(typeof(ViewSchedule))
    .Cast<ViewSchedule>()
    .Where(x => !x.IsTemplate)
    .Where(x => x.Definition != null)
    .Where(x => !x.Name.StartsWith("<"))
    .OrderBy(x => x.Name)
    .ToList();

ScheduleSelector form = new ScheduleSelector(schedules);

if (form.ShowDialog() != DialogResult.OK)
    return Result.Cancelled;

List<ViewSchedule> selectedSchedules = form.GetSelectedSchedules();

if (selectedSchedules.Count == 0)
{
    TaskDialog.Show("Schedule Exporter", "No se seleccionó ningún schedule.");
    return Result.Cancelled;
}

foreach (ViewSchedule schedule in selectedSchedules)
{
    try
    {
        ViewScheduleExportOptions options = new ViewScheduleExportOptions();

        options.FieldDelimiter = ";";
        options.Title = false;
        options.HeadersFootersBlanks = false;
        options.ColumnHeaders = ExportColumnHeaders.OneRow;

        string safeName = schedule.Name;

        foreach (char c in Path.GetInvalidFileNameChars())
        {
            safeName = safeName.Replace(c.ToString(), "_");
        }

        string fileName = safeName + ".csv";

        schedule.Export(folder, fileName, options);

        string fullPath = Path.Combine(folder, fileName);

        string content = File.ReadAllText(fullPath);

        File.WriteAllText(
            fullPath,
            content,
            Encoding.UTF8
        );
    }
    catch (Exception ex)
    {
        TaskDialog.Show(
            "Error",
            "Error exportando: " + schedule.Name +
            "\n\n" + ex.Message
        );
    }
}

TaskDialog.Show(
    "Schedule Exporter",
    "Schedules exportados correctamente."
);

return Result.Succeeded;
        }
    }
}