using ClosedXML.Excel;
using QLBH;
using QLBH.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QLBH.Forms
{
    public partial class frmSanPham : Form
    {
        QLBHDbContext context = new QLBHDbContext();    // Khởi tạo biến ngữ cảnh CSDL 
        bool xuLyThem = false;                          // Kiểm tra có nhấn vào nút Thêm hay không? 
        int id;                                         // Lấy mã sản phẩm (dùng cho Sửa và Xóa) 
        string imagesFolder = Path.Combine(Application.StartupPath, "Images");
        public frmSanPham()
        {
            InitializeComponent();
        }

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuybo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }

        public void LayLoaiSanPhamVaoComboBox()
        {
            cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
            cboLoaiSanPham.ValueMember = "ID";
            cboLoaiSanPham.DisplayMember = "TenLoai";
        }

        public void LayHangSanXuatVaoComboBox()
        {
            cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
            cboHangSanXuat.ValueMember = "ID";
            cboHangSanXuat.DisplayMember = "TenHangSanXuat";
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();
            picThem.Enabled = false;
            picXoa.Enabled = false;
            picXoay.Enabled = false;

            dataGridView.AutoGenerateColumns = false;

            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh
            }).ToList();

            // Populate ImageData from HinhAnh filenames to avoid DataGridView attempting
            // to convert a string into an Image (causes InvalidCastException).
            foreach (var item in sp)
            {
                item.ImageData = null;
                if (!string.IsNullOrWhiteSpace(item.HinhAnh))
                {
                    string fullPath = Path.Combine(imagesFolder, item.HinhAnh);
                    if (File.Exists(fullPath))
                    {
                        try
                        {
                            using (var img = Image.FromFile(fullPath))
                            {
                                item.ImageData = new Bitmap(img, 50, 50);
                            }
                        }
                        catch
                        {
                            // ignore loading errors, leave ImageData null
                            item.ImageData = null;
                        }
                    }
                }
            }

            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = sp;

            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", false, DataSourceUpdateMode.Never);

            // Tương tự đối với cboHangSanXuat
            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add(
                "SelectedValue",
                bindingSource,
                "HangSanXuatID",
                false,
                DataSourceUpdateMode.Never
            );


            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", false, DataSourceUpdateMode.Never);

            // Tương tự đối với txtMoTa 
            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add(
                "Text",
                bindingSource,
                "MoTa",
                false,
                DataSourceUpdateMode.Never
            );


            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", false, DataSourceUpdateMode.Never);

            // Tương tự đối với numDonGia 
            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add(
                "Value",
                bindingSource,
                "DonGia",
                false,
                DataSourceUpdateMode.Never
            );

            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh");
            hinhAnh.Format += (s, e) =>
            {
                if (e.Value == null) { e.Value = null; return; }
                string? v = e.Value as string;
                if (string.IsNullOrWhiteSpace(v)) { e.Value = null; return; }
                e.Value = Path.Combine(imagesFolder, v);
            };
            picHinhAnh.DataBindings.Add(hinhAnh);
            dataGridView.DataSource = bindingSource;
            // If the DataGridView has a column named "HinhAnh" that is an image column,
            // bind it to the preloaded ImageData property instead of the string filename.
            if (dataGridView.Columns.Contains("HinhAnh"))
            {
                var col = dataGridView.Columns["HinhAnh"];
                // Only change DataPropertyName if column is an image column.
                // If it's an image column, set to ImageData; otherwise leave as-is.
                if (col is DataGridViewImageColumn)
                    col.DataPropertyName = "ImageData";
                else
                    col.DataPropertyName = "HinhAnh";
                if (col is DataGridViewImageColumn imgCol)
                {
                    imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    imgCol.ValueType = typeof(Image);
                }
            }
            dataGridView.Columns["ID"].Width = 50;
            dataGridView.Columns["TenLoai"].Width = 120;
            dataGridView.Columns["TenHangSanXuat"].Width = 140;
            dataGridView.Columns["TenSanPham"].Width = 200;
            dataGridView.Columns["SoLuong"].Width = 80;
            dataGridView.Columns["DonGia"].Width = 120;
            dataGridView.Columns["HinhAnh"].Width = 100;

        }

        private void dataGridView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh")
            {
                if (e.Value == null) return;

                // If the bound value is already an Image (we set ImageData), keep it or resize.
                if (e.Value is Image imgValue)
                {
                    // ensure thumbnail size
                    e.Value = new Bitmap(imgValue, 50, 50);
                    e.FormattingApplied = true;
                    return;
                }

                // If the bound value is a filename (string), try load file for backward compatibility
                string? fileName = e.Value as string;
                if (string.IsNullOrWhiteSpace(fileName)) return;

                string fullPath = Path.Combine(imagesFolder, fileName);
                if (!File.Exists(fullPath)) return;

                try
                {
                    using (Image img = Image.FromFile(fullPath))
                    {
                        e.Value = new Bitmap(img, 50, 50);
                    }
                    e.FormattingApplied = true;
                }
                catch
                {
                    // ignore load errors
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
                return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cboLoaiSanPham.Text))
                MessageBox.Show("Vui lòng chọn loại sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(cboHangSanXuat.Text))
                MessageBox.Show("Vui lòng chọn hãng sản xuất.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên sản phẩm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value <= 0)
                MessageBox.Show("Số lượng phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá sản phẩm phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                if (xuLyThem)
                {
                    int loaiId = cboLoaiSanPham.SelectedValue != null ? Convert.ToInt32(cboLoaiSanPham.SelectedValue) : 0;
                    int hangId = cboHangSanXuat.SelectedValue != null ? Convert.ToInt32(cboHangSanXuat.SelectedValue) : 0;

                    SanPham sp = new SanPham
                    {
                        LoaiSanPhamID = loaiId,
                        HangSanXuatID = hangId,
                        TenSanPham = txtTenSanPham.Text,
                        MoTa = txtMoTa.Text,
                        SoLuong = (int)numSoLuong.Value,
                        DonGia = (int)numDonGia.Value,
                        HinhAnh = !string.IsNullOrWhiteSpace(picHinhAnh?.ImageLocation)
                                    ? Path.GetFileName(picHinhAnh.ImageLocation)
                                    : null
                    };

                    context.SanPham.Add(sp);
                    context.SaveChanges();
                }

                else
                {
                    SanPham sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        if (cboLoaiSanPham.SelectedValue != null)
                            sp.LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);

                        if (cboHangSanXuat.SelectedValue != null)
                            sp.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);

                        sp.TenSanPham = txtTenSanPham.Text;
                        sp.MoTa = txtMoTa.Text;
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.DonGia = (int)numDonGia.Value;

                        if (!string.IsNullOrWhiteSpace(picHinhAnh?.ImageLocation))
                            sp.HinhAnh = Path.GetFileName(picHinhAnh.ImageLocation);

                        context.SanPham.Update(sp);
                        context.SaveChanges();
                    }
                }

                frmSanPham_Load(sender, e);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                }
                context.SaveChanges();

                frmSanPham_Load(sender, e);
            }
        }

        private void btnHuybo_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }


        private string GenerateSlug(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "";

            input = input.ToLower();
            input = System.Text.RegularExpressions.Regex.Replace(input, @"\s+", "-");
            input = System.Text.RegularExpressions.Regex.Replace(input, @"[^a-z0-9\-]", "");
            input = System.Text.RegularExpressions.Regex.Replace(input, @"-+", "-");

            return input.Trim('-');
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh sản phẩm";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // ✅ TẠO THƯ MỤC NẾU CHƯA CÓ
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string fileName = Path.GetFileNameWithoutExtension(openFileDialog.FileName);
                string ext = Path.GetExtension(openFileDialog.FileName);

                string newFileName = GenerateSlug(fileName) + ext;
                string fileSavePath = Path.Combine(imagesFolder, newFileName);

                File.Copy(openFileDialog.FileName, fileSavePath, true);

                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);
                SanPham sp = context.SanPham.Find(id);

                if (sp != null)
                {
                    sp.HinhAnh = newFileName;
                    context.SaveChanges();
                }

                frmSanPham_Load(sender, e);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Sản Phẩm từ Excel";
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
                                    table.Columns.Add(cell.Value.ToString());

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
                                SanPham sp = new SanPham();
                                {
                                    sp.LoaiSanPhamID = context.LoaiSanPham.FirstOrDefault(l => l.TenLoai == r["TenLoai"].ToString())?.ID ?? 0;
                                    sp.HangSanXuatID = context.HangSanXuat.FirstOrDefault(h => h.TenHangSanXuat == r["TenHangSanXuat"].ToString())?.ID ?? 0;
                                    sp.TenSanPham = r["TenSanPham"].ToString();
                                    sp.SoLuong = int.TryParse(r["SoLuong"].ToString(), out int soLuong) ? soLuong : 0;
                                    sp.DonGia = int.TryParse(r["DonGia"].ToString(), out int donGia) ? donGia : 0;
                                    sp.MoTa = r["MoTa"].ToString();
                                    sp.HinhAnh = null; // Không nhập hình ảnh từ Excel
                                }
                                context.SanPham.Add(sp);
                            }

                            context.SaveChanges();

                            MessageBox.Show(
                                "Đã nhập thành công " + table.Rows.Count + " dòng.",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            frmSanPham_Load(sender, e);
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
    saveFileDialog.Title = "Xuất dữ liệu Sản Phẩm ra Excel";
    saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
    saveFileDialog.FileName = "SanPham_" 
        + DateTime.Now.ToShortDateString().Replace("/", "_") 
        + ".xlsx";

    if (saveFileDialog.ShowDialog() == DialogResult.OK)
    {
        try
        {
            DataTable table = new DataTable();

            table.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenSanPham", typeof(string)),
                new DataColumn("TenLoai", typeof(string)),
                new DataColumn("TenHangSanXuat", typeof(string)),
                new DataColumn("DonGia", typeof(int)),
                new DataColumn("SoLuong", typeof(int)),
                new DataColumn("MoTa", typeof(string))
            });
                    // Lấy dữ liệu sản phẩm từ CSDL và thêm vào DataTable
                    var sanPham = context.SanPham.Select(sp => new
                    {
                        sp.ID,
                        sp.TenSanPham,
                        TenLoai = sp.LoaiSanPham != null ? sp.LoaiSanPham.TenLoai : "",
                        LoaiSanPhamID = sp.LoaiSanPhamID,
                        HangSanXuatID = sp.HangSanXuatID,
                        sp.DonGia,
                        sp.SoLuong,
                        sp.MoTa
                    }).ToList();

                    foreach (var sp in sanPham)
            {
                table.Rows.Add(
                    sp.ID,
                    sp.TenSanPham,
                    sp.TenLoai,
                    context.HangSanXuat.FirstOrDefault(h => h.ID == sp.HangSanXuatID)?.TenHangSanXuat ?? "",
                    sp.DonGia,
                    sp.SoLuong,
                    sp.MoTa
                );
            }

            using (XLWorkbook wb = new XLWorkbook())
            {
                var sheet = wb.Worksheets.Add(table, "SanPham");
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
