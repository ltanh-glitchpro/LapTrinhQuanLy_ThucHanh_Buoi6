namespace QLBH.Reports
{
    partial class frmThongKeDoanhThu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            reportViewerDoanhThu = new Microsoft.Reporting.WinForms.ReportViewer();
            SuspendLayout();
            // 
            // reportViewerDoanhThu
            // 
            reportViewerDoanhThu.Dock = DockStyle.Fill;
            reportViewerDoanhThu.Location = new Point(0, 0);
            reportViewerDoanhThu.Name = "reportViewerDoanhThu";
            reportViewerDoanhThu.ServerReport.BearerToken = null;
            reportViewerDoanhThu.Size = new Size(1118, 675);
            reportViewerDoanhThu.TabIndex = 0;
            // 
            // frmThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1118, 675);
            Controls.Add(reportViewerDoanhThu);
            Name = "frmThongKeDoanhThu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống Kê Doanh Thu";
            Load += frmThongKeDoanhThu_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewerDoanhThu;
    }
}