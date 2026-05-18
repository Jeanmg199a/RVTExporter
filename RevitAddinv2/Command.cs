using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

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
            UIDocument uidoc =
                commandData.Application.ActiveUIDocument;

            Document doc = uidoc.Document;

            // LICENCIA EPPLUS

            ExcelPackage.LicenseContext =
                LicenseContext.NonCommercial;

            // SELECCIONAR CARPETA

            FolderBrowserDialog folderDialog =
                new FolderBrowserDialog();

            folderDialog.Description =
                "Seleccionar carpeta de exportación";

            folderDialog.SelectedPath =
                Environment.GetFolderPath(
                    Environment.SpecialFolder.Desktop
                );

            if (folderDialog.ShowDialog() != DialogResult.OK)
            {
                return Result.Cancelled;
            }

            string folder = folderDialog.SelectedPath;

            // OBTENER SCHEDULES

            List<ViewSchedule> schedules =
                new FilteredElementCollector(doc)
                .OfClass(typeof(ViewSchedule))
                .Cast<ViewSchedule>()
                .Where(x => !x.IsTemplate)
                .Where(x => x.Definition != null)
                .Where(x => !x.Name.StartsWith("<"))
                .OrderBy(x => x.Name)
                .ToList();

            // VENTANA SELECCIÓN

            ScheduleSelector form =
                new ScheduleSelector(schedules);

            if (form.ShowDialog() != DialogResult.OK)
            {
                return Result.Cancelled;
            }

            List<ViewSchedule> selectedSchedules =
                form.GetSelectedSchedules();

            if (selectedSchedules.Count == 0)
            {
                TaskDialog.Show(
                    "Revit Exporter",
                    "No se seleccionó ningún schedule."
                );

                return Result.Cancelled;
            }

            // CREAR EXCEL

            string excelPath = Path.Combine(
                folder,
                doc.Title + "_Schedules.xlsx"
            );

            FileInfo file =
                new FileInfo(excelPath);

            using (ExcelPackage package =
                new ExcelPackage(file))
            {
                foreach (ViewSchedule schedule in selectedSchedules)
                {
                    try
                    {
                        string safeSheetName =
    CleanSheetName(
        package,
        schedule.Name
    );

                        ExcelWorksheet sheet =
                            package.Workbook.Worksheets.Add(
                                safeSheetName
                            );

                        // ENCABEZADOS

                        sheet.Cells[1, 1].Value =
                            "Proyecto";

                        sheet.Cells[1, 2].Value =
                            doc.Title;

                        sheet.Cells[2, 1].Value =
                            "Schedule";

                        sheet.Cells[2, 2].Value =
                            schedule.Name;

                        sheet.Cells[3, 1].Value =
                            "Fecha";

                        sheet.Cells[3, 2].Value =
                            DateTime.Now.ToString(
                                "yyyy-MM-dd"
                            );

                        // ESTILO

                        using (var range =
                            sheet.Cells[1, 1, 3, 2])
                        {
                            range.Style.Font.Bold = true;

                            range.Style.Fill.PatternType =
                                ExcelFillStyle.Solid;

                            range.Style.Fill.BackgroundColor
                                .SetColor(System.Drawing.Color.LightGray);
                        }

                        // DATOS SCHEDULE

                        TableData tableData =
                            schedule.GetTableData();

                        TableSectionData body =
                            tableData.GetSectionData(
                                SectionType.Body
                            );

                        int nRows =
                            body.NumberOfRows;

                        int nCols =
                            body.NumberOfColumns;

                        int startRow = 5;

                        for (int r = 0; r < nRows; r++)
                        {
                            for (int c = 0; c < nCols; c++)
                            {
                                string text =
                                    schedule.GetCellText(
                                        SectionType.Body,
                                        r,
                                        c
                                    );

                                text = CleanText(text);

                                sheet.Cells[
                                    r + startRow,
                                    c + 1
                                ].Value = text;
                            }
                        }

                        // AUTOAJUSTAR

                        sheet.Cells.AutoFitColumns();
                    }
                    catch (Exception ex)
                    {
                        TaskDialog.Show(
                            "Error",
                            "Error exportando:\n\n" +
                            schedule.Name +
                            "\n\n" +
                            ex.Message
                        );
                    }
                }

                package.Save();
            }

            TaskDialog.Show(
                "Revit Exporter",
                "Schedules exportados correctamente."
            );

            return Result.Succeeded;
        }

        // LIMPIAR TEXTO

        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return "";

            text = text.Replace("\r", " ");
            text = text.Replace("\n", " ");
            text = text.Replace("\t", " ");

            text = text.Replace("Ã¡", "á");
            text = text.Replace("Ã©", "é");
            text = text.Replace("Ã­", "í");
            text = text.Replace("Ã³", "ó");
            text = text.Replace("Ãº", "ú");
            text = text.Replace("Ã±", "ñ");

            return text.Trim();
        }

        // LIMPIAR NOMBRE HOJA

        private string CleanSheetName(
     ExcelPackage package,
     string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c.ToString(), "_");
            }

            name = name.Replace("/", "_");
            name = name.Replace("\\", "_");
            name = name.Replace("*", "_");
            name = name.Replace("[", "_");
            name = name.Replace("]", "_");
            name = name.Replace(":", "_");
            name = name.Replace("?", "_");

            if (name.Length > 25)
            {
                name = name.Substring(0, 25);
            }

            string originalName = name;

            int counter = 1;

            while (
                package.Workbook.Worksheets[name] != null
            )
            {
                name = originalName + "_" + counter;

                counter++;
            }

            return name;
        }
    }
}
