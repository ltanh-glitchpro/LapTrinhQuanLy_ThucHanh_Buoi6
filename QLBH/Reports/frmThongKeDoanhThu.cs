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
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext db = new QLBHDbContext();
        QLBHDataSet.DanhSachHoaDonDataTable danhSachHoaDonDataTable = new QLBHDataSet.DanhSachHoaDonDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows7.0", "Reports");
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            // 1. Lấy dữ liệu từ CSDL (Bảng HoaDon và HoaDon_ChiTiet)
            var danhSachDoanhThu = db.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NgayLap = r.NgayLap,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,

                // Tính tổng doanh thu của từng hóa đơn
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => ct.SoLuongBan * ct.DonGiaBan)
            }).ToList();

            // 2. Đổ dữ liệu vào DataTable
            danhSachHoaDonDataTable.Clear();
            foreach (var row in danhSachDoanhThu)
            {
                // LƯU Ý: Thứ tự các biến truyền vào (ID, HoVaTenNhanVien...) phải ĐÚNG VỚI THỨ TỰ CỘT bạn đã tạo trong QLBHDataSet.xsd
                danhSachHoaDonDataTable.AddDanhSachHoaDonRow(
                    row.ID,
                    row.HoVaTenNhanVien,
                    row.HoVaTenKhachHang,
                    row.NgayLap,
                    row.TongTienHoaDon ?? 0 // Thêm ?? 0 để nếu tổng tiền bị null thì mặc định là 0
                );
            }

            // 3. Đổ dữ liệu lên ReportViewer
            ReportDataSource reportDataSource = new ReportDataSource();
            // Tên datasource phải trùng với DataSet Name trong file .rdlc (ở rptThongKeDoanhThu.rdlc tên là 'DanhSachHoaDon')
            reportDataSource.Name = "DanhSachHoaDon";
            reportDataSource.Value = danhSachHoaDonDataTable;

            reportViewerDoanhThu.LocalReport.DataSources.Clear();
            reportViewerDoanhThu.LocalReport.DataSources.Add(reportDataSource);
            reportViewerDoanhThu.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeDoanhThu.rdlc");

            reportViewerDoanhThu.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewerDoanhThu.ZoomMode = ZoomMode.Percent;
            reportViewerDoanhThu.ZoomPercent = 100;

            reportViewerDoanhThu.RefreshReport();
        }
    }
}
