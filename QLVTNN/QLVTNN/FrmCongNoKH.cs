using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DTO;

namespace QLVTNN
{
    public partial class FrmCongNoKH : Form
    {
        private readonly CongNoKhachHangBLL _bll = new CongNoKhachHangBLL();
        private bool _isLoading;
        private bool _lapPhieuMode = false;

        public FrmCongNoKH()
        {
            InitializeComponent();
            //label1.Visible = false;
            //txtMaPT.Visible = false;
            WireEvents();
        }

        private void FrmCongNoKH_Load(object sender, EventArgs e)
        {
            try
            {
                _isLoading = true;
                NgayThu.Value = DateTime.Today;
                LoadComboNhanVien();
                LoadComboKhachHang();
                LoadTatCaHoaDonConNo();
                SetLapPhieuMode(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _isLoading = false; }
        }

        private void WireEvents()
        {
            cbbMaKH.SelectedIndexChanged += cbbMaKH_SelectedIndexChanged;
            cbbTenKH.SelectedIndexChanged += cbbTenKH_SelectedIndexChanged;
            cbbMaNV.SelectedIndexChanged += cbbMaNV_SelectedIndexChanged;
            cbbTenNV.SelectedIndexChanged += cbbTenNV_SelectedIndexChanged;
            btTim.Click += btTim_Click;
            txtTienThu.KeyPress += txtTienThu_KeyPress;
            // All menu items wired in Designer already — no manual wiring needed here
        }

        private void SetLapPhieuMode(bool active)
        {
            _lapPhieuMode = active;

            cbbMaKH.Enabled = active;
            cbbTenKH.Enabled = active;
            cbbMaNV.Enabled = active;
            cbbTenNV.Enabled = active;
            txtTienThu.Enabled = active;
            txtGhiChu.Enabled = active;
            NgayThu.Enabled = active;

            lưuToolStripMenuItem.Enabled = active;
           
            lậpPhiếuToolStripMenuItem.Enabled = !active;
            xemChiTietToolStripMenuItem.Enabled = !active;
            lịchSửPhiếuThuToolStripMenuItem.Enabled = !active;
            lịchSửPhiếuThuToolStripMenuItem1.Enabled = !active;
        }

        private void LoadComboNhanVien()
        {
            DataTable dt = _bll.GetDanhSachNhanVien();
            cbbMaNV.DataSource = dt.Copy();
            cbbMaNV.DisplayMember = "MaNV";
            cbbMaNV.ValueMember = "MaNV";
            cbbTenNV.DataSource = dt.Copy();
            cbbTenNV.DisplayMember = "TenNV";
            cbbTenNV.ValueMember = "MaNV";
            cbbMaNV.SelectedIndex = -1;
            cbbTenNV.SelectedIndex = -1;
        }

        private void LoadComboKhachHang()
        {
            DataTable dt = _bll.GetDanhSachKhachHang();
            cbbMaKH.DataSource = dt.Copy();
            cbbMaKH.DisplayMember = "MaKH";
            cbbMaKH.ValueMember = "MaKH";
            cbbTenKH.DataSource = dt.Copy();
            cbbTenKH.DisplayMember = "TenKH";
            cbbTenKH.ValueMember = "MaKH";
            cbbTimMaKH.DataSource = dt.Copy();
            cbbTimMaKH.DisplayMember = "MaKH";
            cbbTimMaKH.ValueMember = "MaKH";
            cbbMaKH.SelectedIndex = -1;
            cbbTenKH.SelectedIndex = -1;
            cbbTimMaKH.SelectedIndex = -1;
        }

        private void SetupGridHoaDonConNo()
        {
            datagvPhieuThu.DataSource = null;
            datagvPhieuThu.Columns.Clear();
            datagvPhieuThu.AutoGenerateColumns = false;
            datagvPhieuThu.EnableHeadersVisualStyles = true;
            datagvPhieuThu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 128, 185);
            datagvPhieuThu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            datagvPhieuThu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            datagvPhieuThu.EnableHeadersVisualStyles = false;
            datagvPhieuThu.BackgroundColor = Color.White;
            datagvPhieuThu.GridColor = Color.LightGray;
            datagvPhieuThu.RowTemplate.Height = 26;
            datagvPhieuThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            var colMaHD = new DataGridViewTextBoxColumn { Name = "MaHD", HeaderText = "Mã HD", DataPropertyName = "MaHD", Width = 90 };
            var colNgayLap = new DataGridViewTextBoxColumn { Name = "NgayLap", HeaderText = "Ngày lập", DataPropertyName = "NgayLap", Width = 100 };
            var colMaKH = new DataGridViewTextBoxColumn { Name = "MaKH", HeaderText = "Mã KH", DataPropertyName = "MaKH", Width = 85 };
            var colTenKH = new DataGridViewTextBoxColumn { Name = "TenKH", HeaderText = "Tên khách hàng", DataPropertyName = "TenKH", Width = 200 };
            var colCanTra = new DataGridViewTextBoxColumn
            {
                Name = "KhachCanTra",
                HeaderText = "Cần trả (VNĐ)",
                DataPropertyName = "KhachCanTra",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            var colDaTra = new DataGridViewTextBoxColumn
            {
                Name = "TienKhachTra",
                HeaderText = "Đã trả (VNĐ)",
                DataPropertyName = "TienKhachTra",
                Width = 130,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight }
            };
            var colConNo = new DataGridViewTextBoxColumn
            {
                Name = "ConNo",
                HeaderText = "Còn nợ (VNĐ)",
                DataPropertyName = "ConNo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    ForeColor = Color.Red,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                }
            };

            datagvPhieuThu.Columns.AddRange(colMaHD, colNgayLap, colMaKH, colTenKH, colCanTra, colDaTra, colConNo);
        }

        private void SetupGridPhieuThu()
        {
            datagvPhieuThu.DataSource = null;
            datagvPhieuThu.Columns.Clear();
            datagvPhieuThu.AutoGenerateColumns = false;
            datagvPhieuThu.EnableHeadersVisualStyles = false;
            datagvPhieuThu.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
            datagvPhieuThu.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            datagvPhieuThu.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            datagvPhieuThu.BackgroundColor = Color.White;
            datagvPhieuThu.GridColor = Color.LightGray;
            datagvPhieuThu.RowTemplate.Height = 26;
            datagvPhieuThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            var colMaPT = new DataGridViewTextBoxColumn { Name = "MaPhieuThu", HeaderText = "Mã phiếu thu", DataPropertyName = "MaPhieuThu", Width = 110 };
            var colNgayThu = new DataGridViewTextBoxColumn { Name = "NgayThuCol", HeaderText = "Ngày thu", DataPropertyName = "NgayThu", Width = 100 };
            var colMaHD2 = new DataGridViewTextBoxColumn { Name = "MaHD", HeaderText = "Mã HD", DataPropertyName = "MaHD", Width = 90 };
            var colSoTien = new DataGridViewTextBoxColumn
            {
                Name = "SoTienThu",
                HeaderText = "Số tiền thu (VNĐ)",
                DataPropertyName = "SoTienThu",
                Width = 140,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, ForeColor = Color.DarkGreen }
            };
            var colTenNV = new DataGridViewTextBoxColumn { Name = "TenNV", HeaderText = "Nhân viên", DataPropertyName = "TenNV", Width = 150 };
            var colGhiChu = new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú", DataPropertyName = "GhiChu", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill };

            // Cột ẩn để phục vụ in phiếu
            var colMaKH = new DataGridViewTextBoxColumn { Name = "MaKH", DataPropertyName = "MaKH", Visible = false };
            var colTenKH = new DataGridViewTextBoxColumn { Name = "TenKH", DataPropertyName = "TenKH", Visible = false };
            var colDienThoai = new DataGridViewTextBoxColumn { Name = "DienThoai", DataPropertyName = "DienThoai", Visible = false };
            var colDiaChi = new DataGridViewTextBoxColumn { Name = "DiaChi", DataPropertyName = "DiaChi", Visible = false };
            var colMaNV = new DataGridViewTextBoxColumn { Name = "MaNV", DataPropertyName = "MaNV", Visible = false };

            datagvPhieuThu.Columns.AddRange(colMaPT, colNgayThu, colMaHD2, colSoTien,
                                             colTenNV, colGhiChu,
                                             colMaKH, colTenKH, colDienThoai, colDiaChi);
        }

        private void LoadHoaDonConNo(string maKH)
        {
            SetupGridHoaDonConNo();
            DataTable dt = _bll.GetHoaDonConNo(maKH);
            datagvPhieuThu.DataSource = dt;
        }

        private void LoadLichSuPhieuThu(string maKH)
        {
            SetupGridPhieuThu();
            DataTable dt = _bll.GetLichSuPhieuThu(maKH);
            datagvPhieuThu.DataSource = dt;
        }

        private void LoadTatCaHoaDonConNo()
        {
            SetupGridHoaDonConNo();
            DataTable dt = _bll.GetTatCaHoaDonConNo();
            datagvPhieuThu.DataSource = dt;
        }

        private void cbbMaKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cbbMaKH.SelectedValue == null) return;
            try
            {
                _isLoading = true;
                string maKH = cbbMaKH.SelectedValue.ToString();
                cbbTenKH.SelectedValue = maKH;
                LoadThongTinKhachHang(maKH);
                LoadHoaDonConNo(maKH);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { _isLoading = false; }
        }

        private void cbbTenKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cbbTenKH.SelectedValue == null) return;
            try
            {
                _isLoading = true;
                string maKH = cbbTenKH.SelectedValue.ToString();
                cbbMaKH.SelectedValue = maKH;
                LoadThongTinKhachHang(maKH);
                LoadHoaDonConNo(maKH);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { _isLoading = false; }
        }

        private void cbbMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cbbMaNV.SelectedValue == null) return;
            try { _isLoading = true; cbbTenNV.SelectedValue = cbbMaNV.SelectedValue; }
            finally { _isLoading = false; }
        }

        private void cbbTenNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cbbTenNV.SelectedValue == null) return;
            try { _isLoading = true; cbbMaNV.SelectedValue = cbbTenNV.SelectedValue; }
            finally { _isLoading = false; }
        }

        private void LoadThongTinKhachHang(string maKH)
        {
            DataRow row = _bll.GetThongTinKhachHang(maKH);
            if (row == null) return;
            txtDienThoaiKH.Text = Convert.ToString(row["DienThoai"]);
            txtDiaChiKH.Text = Convert.ToString(row["DiaChi"]);
        }

        private void btnLapPhieu_Click(object sender, EventArgs e)
        {
            if (datagvPhieuThu.CurrentRow != null &&
                datagvPhieuThu.Columns.Contains("MaHD") &&
                !datagvPhieuThu.Columns.Contains("MaPhieuThu"))
            {
                var selectedRow = datagvPhieuThu.CurrentRow;
                _isLoading = true;
                string maKH = datagvPhieuThu.Columns.Contains("MaKH")
                    ? Convert.ToString(selectedRow.Cells["MaKH"].Value) : string.Empty;
                if (!string.IsNullOrWhiteSpace(maKH))
                {
                    cbbMaKH.SelectedValue = maKH;
                    cbbTenKH.SelectedValue = maKH;
                    LoadThongTinKhachHang(maKH);
                }
                _isLoading = false;
            }
            SetLapPhieuMode(true);
            txtTienThu.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e) => LapPhieuSave();
        private void lậpPhiếuToolStripMenuItem_Click(object sender, EventArgs e) => btnLapPhieu_Click(sender, e);
        private void lưuToolStripMenuItem_Click(object sender, EventArgs e) => LapPhieuSave();

        private void LapPhieuSave()
        {
            try
            {
                PhieuThuNoDTO dto = new PhieuThuNoDTO
                {
                    NgayThu = NgayThu.Value.Date,
                    MaKH = cbbMaKH.SelectedValue?.ToString(),
                    MaNV = cbbMaNV.SelectedValue?.ToString(),
                    MaHD = GetSelectedHoaDon(),
                    SoTienThu = ParseMoney(txtTienThu.Text),
                    GhiChu = txtGhiChu.Text.Trim()
                };
                var result = _bll.LapPhieuThuNo(dto);
                if (result.Item1)
                {
                    MessageBox.Show(result.Item2, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    SetLapPhieuMode(false);
                    LoadTatCaHoaDonConNo();
                }
                else
                {
                    MessageBox.Show(result.Item2, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (datagvPhieuThu.CurrentRow == null) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa phiếu thu này?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                DataGridViewRow row = datagvPhieuThu.CurrentRow;
                if (!datagvPhieuThu.Columns.Contains("MaPhieuThu"))
                {
                    MessageBox.Show("Vui lòng xem lịch sử phiếu thu trước khi xóa.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string maPhieuThu = Convert.ToString(row.Cells["MaPhieuThu"].Value);
                string maHD = Convert.ToString(row.Cells["MaHD"].Value);
                decimal soTien = row.Cells["SoTienThu"].Value == DBNull.Value ? 0m : Convert.ToDecimal(row.Cells["SoTienThu"].Value);
                var result = _bll.XoaPhieuThu(maPhieuThu, maHD, soTien);
                MessageBox.Show(result.Item2,
                    result.Item1 ? "Thông báo" : "Lỗi",
                    MessageBoxButtons.OK,
                    result.Item1 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (result.Item1)
                    LoadTatCaHoaDonConNo();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btTim_Click(object sender, EventArgs e)
        {
            try
            {
                string maKH = cbbTimMaKH.SelectedValue?.ToString();
                if (string.IsNullOrWhiteSpace(maKH))
                {
                    MessageBox.Show("Vui lòng chọn mã khách hàng để tìm kiếm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LoadLichSuPhieuThu(maKH);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            string maKH = cbbMaKH.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(maKH))
            {
                if (datagvPhieuThu.CurrentRow != null &&
                    datagvPhieuThu.Columns.Contains("MaKH") &&
                    datagvPhieuThu.CurrentRow.Cells["MaKH"].Value != null)
                {
                    maKH = Convert.ToString(datagvPhieuThu.CurrentRow.Cells["MaKH"].Value);
                }
            }

            if (string.IsNullOrWhiteSpace(maKH))
            {
                MessageBox.Show("Vui lòng chọn khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadLichSuPhieuThu(maKH);
        }

        private void lịchSửPhiếuThuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Phải đang ở chế độ lịch sử phiếu thu
            if (!datagvPhieuThu.Columns.Contains("MaPhieuThu"))
            {
                MessageBox.Show(
                    "Vui lòng nhấn 'Lịch sử phiếu thu' và chọn phiếu thu cần in.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Phải chọn dòng hợp lệ
            if (datagvPhieuThu.CurrentRow == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn phiếu thu cần in.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPhieuThu = datagvPhieuThu.CurrentRow.Cells["MaPhieuThu"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(maPhieuThu))
            {
                MessageBox.Show(
                    "Vui lòng chọn phiếu thu hợp lệ.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintPhieuThu(datagvPhieuThu.CurrentRow);
        }

        private void ClearForm()
        {
            _isLoading = true;
            cbbMaNV.SelectedIndex = -1;
            cbbMaKH.SelectedIndex = -1;
            cbbTenNV.SelectedIndex = -1;
            cbbTenKH.SelectedIndex = -1;
            txtTienThu.Clear();
            txtGhiChu.Clear();
            txtDienThoaiKH.Clear();
            txtDiaChiKH.Clear();
            NgayThu.Value = DateTime.Today;
            _isLoading = false;
            cbbMaKH.Focus();
        }

        private string GetSelectedHoaDon()
        {
            if (datagvPhieuThu.CurrentRow == null) return string.Empty;
            if (!datagvPhieuThu.Columns.Contains("MaHD")) return string.Empty;
            return Convert.ToString(datagvPhieuThu.CurrentRow.Cells["MaHD"].Value);
        }

        private void txtTienThu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
                e.Handled = true;
        }

        private static decimal ParseMoney(string text)
        {
            decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal value);
            return value;
        }

        private void PrintPhieuThu(DataGridViewRow row)
        {
            using (PrintDocument doc = new PrintDocument())
            {
                doc.DocumentName = "PhieuThuNo_" + Convert.ToString(row.Cells["MaPhieuThu"].Value);
                doc.PrintPage += (s, e) => PrintPhieuThu_PrintPage(e, row);
                using (PrintPreviewDialog preview = new PrintPreviewDialog())
                {
                    preview.Document = doc;
                    preview.Width = 1000;
                    preview.Height = 800;
                    preview.ShowDialog(this);
                }
            }
        }

        private void PrintPhieuThu_PrintPage(PrintPageEventArgs e, DataGridViewRow row)
        {
            string maPhieuThu = row.Cells["MaPhieuThu"].Value?.ToString();
            string maHD = row.Cells["MaHD"].Value?.ToString();
            string tenKH = datagvPhieuThu.Columns.Contains("TenKH") && row.Cells["TenKH"].Value != null
    ? row.Cells["TenKH"].Value.ToString() : cbbTenKH.Text;
            string maKH = datagvPhieuThu.Columns.Contains("MaKH") && row.Cells["MaKH"].Value != null
                ? row.Cells["MaKH"].Value.ToString() : cbbMaKH.Text;
            string tenNV = datagvPhieuThu.Columns.Contains("TenNV") ? row.Cells["TenNV"].Value?.ToString() : string.Empty;
            string ghiChu = datagvPhieuThu.Columns.Contains("GhiChu") ? row.Cells["GhiChu"].Value?.ToString() : string.Empty;
            string ngayThu = datagvPhieuThu.Columns.Contains("NgayThuCol")
                ? Convert.ToDateTime(row.Cells["NgayThuCol"].Value).ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy");
            decimal soTienThu = datagvPhieuThu.Columns.Contains("SoTienThu") && row.Cells["SoTienThu"].Value != DBNull.Value
                ? Convert.ToDecimal(row.Cells["SoTienThu"].Value) : 0m;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle margin = e.MarginBounds;
            int left = margin.Left, top = margin.Top, width = margin.Width;

            Color accent = Color.FromArgb(32, 130, 90);
            Color lightAccent = Color.FromArgb(235, 248, 240);
            Color borderColor = Color.FromArgb(190, 210, 195);
            Color textColor = Color.FromArgb(45, 45, 45);
            Color muted = Color.FromArgb(110, 110, 110);

            using (var fCompany = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var fTitle = new Font("Segoe UI", 20, FontStyle.Bold))
            using (var fSection = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var fLabel = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var fText = new Font("Segoe UI", 10, FontStyle.Regular))
            using (var fMoney = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var border = new Pen(borderColor, 1))
            using (var accentPen = new Pen(accent, 2))
            using (var accentBrush = new SolidBrush(accent))
            using (var lightBrush = new SolidBrush(lightAccent))
            using (var textBrush = new SolidBrush(textColor))
            using (var mutedBrush = new SolidBrush(muted))
            {
                int headerHeight = 82;
                var headerRect = new Rectangle(left, top, width, headerHeight);
                g.FillRectangle(Brushes.White, headerRect);
                g.DrawRectangle(border, headerRect);
                g.DrawLine(accentPen, left, top + headerHeight, left + width, top + headerHeight);
                g.DrawString("CÔNG TY TNHH ...", fCompany, accentBrush, left + 12, top + 12);
                var titleSize = g.MeasureString("PHIẾU THU NỢ", fTitle);
                g.DrawString("PHIẾU THU NỢ", fTitle, accentBrush, left + (width - titleSize.Width) / 2, top + 18);
                g.DrawString("Số: " + maPhieuThu, fLabel, textBrush, left + width - 190, top + 14);
                g.DrawString("Ngày: " + ngayThu, fText, mutedBrush, left + width - 190, top + 36);

                int y = top + headerHeight + 16;
                var secRect = new Rectangle(left, y, width, 26);
                g.FillRectangle(lightBrush, secRect); g.DrawRectangle(border, secRect);
                g.DrawString("THÔNG TIN KHÁCH HÀNG", fSection, accentBrush, left + 10, y + 5);
                y += 34;
                int labelWidth = 110;
                DrawPTRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Tên khách hàng", tenKH); y += 26;
                DrawPTRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Mã khách hàng", maKH); y += 26;
                string dienThoai = datagvPhieuThu.Columns.Contains("DienThoai") && row.Cells["DienThoai"].Value != null
     ? row.Cells["DienThoai"].Value.ToString() : txtDienThoaiKH.Text;
                string diaChi = datagvPhieuThu.Columns.Contains("DiaChi") && row.Cells["DiaChi"].Value != null
                    ? row.Cells["DiaChi"].Value.ToString() : txtDiaChiKH.Text;

                DrawPTRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Điện thoại", dienThoai); y += 26;
                DrawPTRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Địa chỉ", diaChi); y += 26;
                var sec2Rect = new Rectangle(left, y, width, 26);
                g.FillRectangle(lightBrush, sec2Rect); g.DrawRectangle(border, sec2Rect);
                g.DrawString("THÔNG TIN THANH TOÁN", fSection, accentBrush, left + 10, y + 5);
                y += 34;
                DrawPTRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Mã hóa đơn", maHD); y += 26;
                DrawPTRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Nhân viên", tenNV); y += 26;
                DrawPTRow(g, border, fLabel, fMoney, accentBrush, left, y, width, labelWidth, "Số tiền thu", soTienThu.ToString("N0") + " VNĐ"); y += 34;

                var sec3Rect = new Rectangle(left, y, width, 26);
                g.FillRectangle(lightBrush, sec3Rect); g.DrawRectangle(border, sec3Rect);
                g.DrawString("GHI CHÚ", fSection, accentBrush, left + 10, y + 5);
                y += 34;
                var noteRect = new Rectangle(left, y, width, 70);
                g.FillRectangle(Brushes.White, noteRect);
                g.DrawRectangle(border, noteRect);
                g.DrawString(string.IsNullOrWhiteSpace(ghiChu) ? "-" : ghiChu, fText, textBrush,
                    new RectangleF(noteRect.X + 10, noteRect.Y + 10, noteRect.Width - 20, noteRect.Height - 20),
                    new StringFormat { Trimming = StringTrimming.EllipsisWord });

                int footerY = noteRect.Bottom + 34;
                int sw = width / 3;
                DrawPTSigner(g, fLabel, fText, textBrush, left, footerY, sw, "Người lập phiếu");
                DrawPTSigner(g, fLabel, fText, textBrush, left + sw, footerY, sw, "Kế toán");
                DrawPTSigner(g, fLabel, fText, textBrush, left + sw * 2, footerY, width - sw * 2, "Khách hàng");
            }
            e.HasMorePages = false;
        }

        private static void DrawPTRow(Graphics g, Pen border,
            Font fLabel, Font fText, Brush valueBrush,
            int left, int top, int width, int labelWidth, string label, string value)
        {
            var row = new Rectangle(left, top, width, 24);
            g.FillRectangle(Brushes.White, row);
            g.DrawRectangle(border, row);
            g.DrawLine(border, left + labelWidth, top, left + labelWidth, top + row.Height);
            g.DrawString(label + ":", fLabel, new SolidBrush(Color.FromArgb(90, 90, 90)), left + 10, top + 4);
            g.DrawString(string.IsNullOrWhiteSpace(value) ? "-" : value, fText, valueBrush, left + labelWidth + 10, top + 4);
        }

        private static void DrawPTSigner(Graphics g,
            Font fLabel, Font fText, Brush brush,
            int left, int top, int width, string title)
        {
            g.DrawString(title, fLabel, brush, left + (width - g.MeasureString(title, fLabel).Width) / 2, top);
            g.DrawLine(Pens.Black, left + 20, top + 50, left + width - 20, top + 50);
            g.DrawString("(Ký, ghi rõ họ tên)", fText, brush,
                left + (width - g.MeasureString("(Ký, ghi rõ họ tên)", fText).Width) / 2, top + 58);
        }

        // ── Designer-required stubs ─────────────────────────────────────
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
        private void cbbMaKH_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void cbbTenKH_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void datagvPhieuThu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvPhieuThu.Rows.Count <= e.RowIndex) return;
            var row = datagvPhieuThu.Rows[e.RowIndex];

            // Điền thông tin khách hàng
            if (datagvPhieuThu.Columns.Contains("MaKH"))
            {
                string maKH = row.Cells["MaKH"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(maKH))
                {
                    _isLoading = true;
                    cbbMaKH.SelectedValue = maKH;
                    cbbTenKH.SelectedValue = maKH;
                    _isLoading = false;
                }
            }

            if (datagvPhieuThu.Columns.Contains("DienThoai"))
                txtDienThoaiKH.Text = row.Cells["DienThoai"].Value?.ToString();

            if (datagvPhieuThu.Columns.Contains("DiaChi"))
                txtDiaChiKH.Text = row.Cells["DiaChi"].Value?.ToString();

            // Điền thông tin nhân viên
            if (datagvPhieuThu.Columns.Contains("MaNV"))
            {
                string maNV = row.Cells["MaNV"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(maNV))
                {
                    _isLoading = true;
                    cbbMaNV.SelectedValue = maNV;
                    cbbTenNV.SelectedValue = maNV;
                    _isLoading = false;
                }
            }
        }
      
        private void xemChiTietToolStripMenuItem_Click(object sender, EventArgs e) {
            // load lại
            LoadTatCaHoaDonConNo();
            
        }
        private void thoátToolStripMenuItem1_Click(object sender, EventArgs e) => Close();
        private void lịchSửPhiếuThuToolStripMenuItem1_Click(object sender, EventArgs e) => btnLichSu_Click(sender, e);
    }
}
