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
    public partial class frmKhachHang : Form
    {
        // Khởi tạo ngữ cảnh cơ sở dữ liệu (Entity Framework)
        QLBHDbContext context = new QLBHDbContext();

        // Biến đánh dấu: true là đang thêm mới, false là đang chỉnh sửa
        bool xuLyThem = false;

        // Lưu trữ ID của khách hàng đang được chọn
        int id;

        // BindingSource dùng chung để đồng bộ dữ liệu giữa Grid và các TextBox
        private readonly BindingSource bindingSource = new BindingSource();

        public frmKhachHang()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuybo.Enabled = giaTri;
            txtTenKH.Enabled = giaTri;
            txtSDT.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;

            // Các nút chức năng chính sẽ ngược lại với trạng thái nhập liệu
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }

        private void LoadData(IEnumerable<KhachHang> items)
        {
            bindingSource.DataSource = items.ToList();

            // Xóa bỏ các liên kết cũ trước khi gán mới để tránh lỗi trùng lặp
            txtTenKH.DataBindings.Clear();
            txtTenKH.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never, string.Empty);

            txtSDT.DataBindings.Clear();
            txtSDT.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never, string.Empty);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never, string.Empty);

            // Cập nhật nguồn dữ liệu cho bảng hiển thị
            dataGridView.DataSource = bindingSource;
        }

        // Sự kiện khi Form được tải lên lần đầu
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false); // Khóa các ô nhập liệu

            // Lấy toàn bộ danh sách khách hàng từ DB và hiển thị
            var all = context.KhachHang.ToList();
            LoadData(all);
        }

        // Sự kiện khi nhấn nút Thêm
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true; // Đặt trạng thái là Thêm mới
            BatTatChucNang(true); // Mở các ô nhập liệu

            // Xóa sạch nội dung cũ trong các ô nhập
            txtTenKH.Clear();
            txtSDT.Clear();
            txtDiaChi.Clear();
            txtTenKH.Focus(); // Đưa con trỏ vào ô tên
        }

        // Sự kiện khi nhấn nút Sửa
        private void btnSua_Click(object sender, EventArgs e)
        {
            xuLyThem = false; // Đặt trạng thái là Chỉnh sửa

            // Kiểm tra xem người dùng đã chọn dòng nào trên bảng chưa
            DataGridViewRow? currentRow = dataGridView.CurrentRow;
            object? cellValue = currentRow?.Cells["ID"]?.Value;

            // Kiểm tra giá trị ID có hợp lệ không
            if (cellValue == null || !int.TryParse(cellValue.ToString(), out id))
            {
                MessageBox.Show("Vui lòng chọn một khách hàng hợp lệ để sửa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            BatTatChucNang(true); // Mở các ô để sửa thông tin
        }

        // Sự kiện khi nhấn nút Lưu (Dùng cho cả Thêm và Sửa)
        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra ràng buộc dữ liệu không được để trống
            if (string.IsNullOrWhiteSpace(txtTenKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text) || string.IsNullOrWhiteSpace(txtDiaChi.Text))
            {
                MessageBox.Show("Thông tin bạn nhập còn thiếu\nVui lòng nhập đầy đủ thông tin.");
            }
            else
            {
                if (xuLyThem) // Trường hợp THÊM MỚI
                {
                    KhachHang kh = new KhachHang
                    {
                        HoVaTen = txtTenKH.Text,
                        DienThoai = txtSDT.Text,
                        DiaChi = txtDiaChi.Text
                    };
                    context.KhachHang.Add(kh);
                }
                else // Trường hợp CHỈNH SỬA
                {
                    KhachHang? kh = context.KhachHang.Find(id);
                    if (kh != null)
                    {
                        kh.HoVaTen = txtTenKH.Text;
                        kh.DienThoai = txtSDT.Text;
                        kh.DiaChi = txtDiaChi.Text;
                        context.KhachHang.Update(kh);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy khách hàng để cập nhật.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                context.SaveChanges(); // Lưu thay đổi xuống Database
                frmKhachHang_Load(sender, e); // Tải lại dữ liệu lên giao diện
            }
        }

        // Sự kiện khi nhấn nút Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DataGridViewRow? currentRow = dataGridView.CurrentRow;
                object? cellValue = currentRow?.Cells["ID"]?.Value;

                if (cellValue == null || !int.TryParse(cellValue.ToString(), out id))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                KhachHang? kh = context.KhachHang.Find(id);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                    context.SaveChanges();
                }

                frmKhachHang_Load(sender, e); // Refresh lại danh sách
            }
        }

        // Sự kiện khi nhấn nút Hủy bỏ
        private void btnHuybo_Click(object sender, EventArgs e)
        {
            frmKhachHang_Load(sender, e); // Quay lại trạng thái ban đầu
        }

        // Thoát form
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Chức năng tìm kiếm khách hàng
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Hiển thị hộp thoại nhập từ khóa
            string searchTerm = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên, SĐT hoặc địa chỉ:", "Tìm kiếm", "").Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                // Nếu trống thì hiện lại toàn bộ danh sách
                LoadData(context.KhachHang.ToList());
                BatTatChucNang(false);
                return;
            }

            string lower = searchTerm.ToLower();

            // Truy vấn LINQ tìm kiếm gần đúng (có xử lý null cho dữ liệu trong DB)
            var results = context.KhachHang
                .Where(k =>
                    ((k.HoVaTen ?? "").ToLower().Contains(lower)) ||
                    ((k.DienThoai ?? "").ToLower().Contains(lower)) ||
                    ((k.DiaChi ?? "").ToLower().Contains(lower)))
                .ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData(context.KhachHang.ToList());
            }
            else
            {
                LoadData(results); // Hiển thị kết quả tìm được
            }

            BatTatChucNang(false);
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Khách Hàng từ Excel";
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
                        string readRange = "";

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = $"1:{row.LastCellUsed().Address.ColumnNumber}";
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else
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
                                KhachHang kh = new KhachHang();
                                kh.HoVaTen= r["HoVaTen"].ToString();
                                kh.DienThoai = r["DienThoai"].ToString();
                                kh.DiaChi = r["DiaChi"].ToString();

                                context.KhachHang.Add(kh);
                            }

                            context.SaveChanges();

                            MessageBox.Show(
                                "Đã nhập thành công " + table.Rows.Count + " dòng.",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            frmKhachHang_Load(sender, e);
                        }

                        if (firstRow)
                        {
                            MessageBox.Show("Tập tin Excel rỗng.",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Exclamation);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                }
            }

        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Khách Hàng ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "KhachHang_"
                + DateTime.Now.ToShortDateString().Replace("/", "_")
                + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[4] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenKhachHang", typeof(string)),
                new DataColumn("DienThoai", typeof(string)),
                new DataColumn("DiaChi", typeof(string))
            });

                    var khachHang = context.KhachHang.ToList();

                    if (khachHang != null)
                    {
                        foreach (var kh in khachHang)
                        {
                            table.Rows.Add(kh.ID, kh.HoVaTen, kh.DienThoai, kh.DiaChi);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhachHang");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show(
                            "Đã xuất dữ liệu ra tập tin Excel thành công.",
                            "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                }
            }
        }
    }
}