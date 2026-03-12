using DocumentFormat.OpenXml.InkML;
using Microsoft.Reporting.WinForms;
using QLBH.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH.Reports
{
    public partial class frmThongKeSanPham : Form
    {
        QLBHDbContext db = new QLBHDbContext();
        QLBHDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLBHDataSet.DanhSachSanPhamDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows7.0", "Reports");
        public frmThongKeSanPham()
        {
            InitializeComponent();
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            var danhSachSanPham = db.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                TenSanPham = r.TenSanPham,
                DonGia = r.DonGia,
                SoLuong = r.SoLuong,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa
            }).ToList();

            danhSachSanPhamDataTable.Clear();
            foreach (var row in danhSachSanPham)
            {
                danhSachSanPhamDataTable.AddDanhSachSanPhamRow(row.ID,
                 row.HangSanXuatID,
                 row.TenHangSanXuat,
                 row.LoaiSanPhamID,
                 row.TenLoai,
                 row.TenSanPham,
                 row.DonGia,
                 row.SoLuong,
                 row.HinhAnh,
                 row.MoTa);
            }

            ReportDataSource reportDataSource = new ReportDataSource();
            reportDataSource.Name = "DanhSachSanPham";
            reportDataSource.Value = danhSachSanPhamDataTable;

            string reportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");
            if (!System.IO.File.Exists(reportPath))
            {
                MessageBox.Show("File report không tìm thấy: " + reportPath, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Use the ReportViewer control that is actually on the form (reportViewerSanPham)
            reportViewerSanPham.LocalReport.DataSources.Clear();
            reportViewerSanPham.LocalReport.DataSources.Add(reportDataSource);
            reportViewerSanPham.LocalReport.ReportPath = reportPath;

            reportViewerSanPham.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewerSanPham.ZoomMode = ZoomMode.Percent;
            reportViewerSanPham.ZoomPercent = 100;

            reportViewerSanPham.RefreshReport();
        }
    }
}
    

