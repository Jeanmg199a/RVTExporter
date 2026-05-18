            using Autodesk.Revit.DB;
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Windows.Forms;

namespace RevitExporter
    {
    public partial class ScheduleSelector : System.Windows.Forms.Form
    {
            private List<ViewSchedule> _allSchedules;

            public ScheduleSelector(List<ViewSchedule> schedules)
            {
                InitializeComponent();

                _allSchedules = schedules;

                LoadSchedules(schedules);
            }

            private void LoadSchedules(List<ViewSchedule> schedules)
            {
                checkedListBoxSchedules.Items.Clear();

                foreach (ViewSchedule schedule in schedules)
                {
                    checkedListBoxSchedules.Items.Add(schedule, false);
                }
            }

            private void txtSearch_TextChanged(object sender, EventArgs e)
            {
                string text = txtSearch.Text.ToLower();

                List<ViewSchedule> filtered = _allSchedules
                    .Where(x => x.Name.ToLower().Contains(text))
                    .ToList();

                LoadSchedules(filtered);
            }

            private void btnSelectAll_Click(object sender, EventArgs e)
            {
                for (int i = 0; i < checkedListBoxSchedules.Items.Count; i++)
                {
                    checkedListBoxSchedules.SetItemChecked(i, true);
                }
            }

            private void btnDeselectAll_Click(object sender, EventArgs e)
            {
                for (int i = 0; i < checkedListBoxSchedules.Items.Count; i++)
                {
                    checkedListBoxSchedules.SetItemChecked(i, false);
                }
            }

            public List<ViewSchedule> GetSelectedSchedules()
            {
                return checkedListBoxSchedules.CheckedItems
                    .Cast<ViewSchedule>()
                    .ToList();
            }
        }
    }
