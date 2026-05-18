namespace RevitExporter
{
    partial class ScheduleSelector
    {
        /// <summary>
        /// Variable del diseñador.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar recursos.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.checkedListBoxSchedules = new System.Windows.Forms.CheckedListBox();
            this.btnSelectAll = new System.Windows.Forms.Button();
            this.btnDeselectAll = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // txtSearch
            this.txtSearch.Location = new System.Drawing.Point(12, 12);
            this.txtSearch.Size = new System.Drawing.Size(360, 23);
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            // checkedListBoxSchedules
            this.checkedListBoxSchedules.FormattingEnabled = true;
            this.checkedListBoxSchedules.Location = new System.Drawing.Point(12, 45);
            this.checkedListBoxSchedules.Size = new System.Drawing.Size(360, 364);
            this.checkedListBoxSchedules.DisplayMember = "Name";

            // btnSelectAll
            this.btnSelectAll.Location = new System.Drawing.Point(12, 420);
            this.btnSelectAll.Size = new System.Drawing.Size(110, 30);
            this.btnSelectAll.Text = "Seleccionar Todo";
            this.btnSelectAll.Click += new System.EventHandler(this.btnSelectAll_Click);

            // btnDeselectAll
            this.btnDeselectAll.Location = new System.Drawing.Point(132, 420);
            this.btnDeselectAll.Size = new System.Drawing.Size(110, 30);
            this.btnDeselectAll.Text = "Deseleccionar";
            this.btnDeselectAll.Click += new System.EventHandler(this.btnDeselectAll_Click);

            // btnExport
            this.btnExport.Location = new System.Drawing.Point(252, 420);
            this.btnExport.Size = new System.Drawing.Size(120, 30);
            this.btnExport.Text = "Exportar";
            this.btnExport.DialogResult = System.Windows.Forms.DialogResult.OK;

            // ScheduleSelector
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 461);

            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.checkedListBoxSchedules);
            this.Controls.Add(this.btnSelectAll);
            this.Controls.Add(this.btnDeselectAll);
            this.Controls.Add(this.btnExport);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seleccionar Schedules";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.CheckedListBox checkedListBoxSchedules;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnDeselectAll;
        private System.Windows.Forms.Button btnExport;
    }
}