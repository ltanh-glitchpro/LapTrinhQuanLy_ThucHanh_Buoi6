using ClosedXML.Excel;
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

namespace QLBH.Forms
{
    public partial class frmHoaDon : Form
    {
        QLBHDbContext context = new QLBHDbContext();    // Khởi tạo biến ngữ cảnh CSDL 
        int id;                                         // Lấy mã hóa đơn (dùng cho Sửa và Xóa) 

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;

            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                XemChiTiet = "Xem chi tiết"
            }).ToList();

            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet())
            {
                chiTiet.ShowDialog();
                frmHoaDon_Load(sender, e); // Tải lại dữ liệu sau khi thêm mới hóa đơn
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // Xóa hóa đơn
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            var hoaDon = context.HoaDon.Find(id);
            if (hoaDon != null)
            {
                context.HoaDon.Remove(hoaDon);
                context.SaveChanges();
                MessageBox.Show("Xóa hóa đơn thành công!");
                frmHoaDon_Load(sender, e); // Tải lại dữ liệu sau khi xóa
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            // Thoát khỏi form
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // tìm kiếm hóa đơn theo tên nhân viên hoặc khách hàng
            string keyword = txtTimKiem.Text.Trim().ToLower();
            var hd = context.HoaDon.Where(r => r.NhanVien.HoVaTen.ToLower().Contains(keyword) || r.KhachHang.HoVaTen.ToLower().Contains(keyword))
                .Select(r => new DanhSachHoaDon
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoVaTen,
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang.HoVaTen,
                    NgayLap = r.NgayLap,
                    GhiChuHoaDon = r.GhiChuHoaDon,
                    TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                    XemChiTiet = "Xem chi tiết"
                }).ToList();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "HoaDon_" + DateTime.Now.ToShortDateString().Replace("/", "_") + ".xlsx";

            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                // Table for invoices
                DataTable dtHoaDon = new DataTable("HoaDon");
                dtHoaDon.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("NgayLap", typeof(DateTime)),
                    new DataColumn("NhanVien", typeof(string)),
                    new DataColumn("KhachHang", typeof(string)),
                    new DataColumn("TongTien", typeof(decimal))
                });

                // Table for invoice details
                DataTable dtChiTiet = new DataTable("HoaDon_ChiTiet");
                dtChiTiet.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("HoaDonID", typeof(int)),
                    new DataColumn("SanPhamID", typeof(int)),
                    new DataColumn("TenSanPham", typeof(string)),
                    new DataColumn("SoLuongBan", typeof(int)),
                    new DataColumn("DonGiaBan", typeof(decimal)),
                    new DataColumn("ThanhTien", typeof(decimal))
                });

                var hoaDon = context.HoaDon.ToList();

                foreach (var p in hoaDon)
                {
                    string tenNV = context.NhanVien.Find(p.NhanVienID)?.HoVaTen ?? string.Empty;
                    string tenKH = context.KhachHang.Find(p.KhachHangID)?.HoVaTen ?? string.Empty;

                    var cts = context.HoaDon_ChiTiet.Where(x => x.HoaDonID == p.ID).ToList();
                    decimal tong = 0m;
                    foreach (var ct in cts)
                    {
                        decimal thanhTien = Convert.ToDecimal(ct.SoLuongBan) * Convert.ToDecimal(ct.DonGiaBan);
                        tong += thanhTien;

                        var sp = context.SanPham.Find(ct.SanPhamID);
                        string tenSP = sp?.TenSanPham ?? string.Empty;

                        dtChiTiet.Rows.Add(ct.ID, ct.HoaDonID, ct.SanPhamID, tenSP, ct.SoLuongBan, ct.DonGiaBan, thanhTien);
                    }

                    dtHoaDon.Rows.Add(p.ID, p.NgayLap, tenNV, tenKH, tong);
                }

                using (XLWorkbook wb = new XLWorkbook())
                {
                    var sheet1 = wb.Worksheets.Add(dtHoaDon, "HoaDon");
                    sheet1.Columns().AdjustToContents();

                    var sheet2 = wb.Worksheets.Add(dtChiTiet, "HoaDon_ChiTiet");
                    sheet2.Columns().AdjustToContents();

                    wb.SaveAs(saveFileDialog.FileName);
                }

                MessageBox.Show("Đã xuất dữ liệu 2 sheet (HoaDon, HoaDon_ChiTiet) ra Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            // In hóa đơn (chưa triển khai)
            MessageBox.Show("Chức năng in hóa đơn chưa được triển khai.");
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Đọc dòng tiêu đề (dòng đầu tiên) 
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo) 
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                HoaDon hd = new HoaDon();
                                hd.NhanVienID = int.Parse(r["NhanVienID"].ToString());
                                hd.KhachHangID = int.Parse(r["KhachHangID"].ToString());
                                hd.NgayLap = DateTime.Parse(r["NgayLap"].ToString());
                                hd.GhiChuHoaDon = r["GhiChuHoaDon"].ToString();

                                context.HoaDon.Add(hd);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmHoaDon_Load(sender, e);
                        }
                        if (firstRow)
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}
