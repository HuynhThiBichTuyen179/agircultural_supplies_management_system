using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DTO;

namespace QLVTNN
{
    public partial class FrmCongNoKhachHang : Form
    {
        private readonly CongNoKhachHangBLL _bll = new CongNoKhachHangBLL();
        private bool _isLoading;

        public FrmCongNoKhachHang()
        {
            InitializeComponent();
            WireEvents();
        }

        private void FrmCongNoKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                _isLoading = true;
                SetupGrid();
                LoadComboNhanVien();
                LoadComboKhachHang();
                dgvChiTiet.DataSource = null;
                lblTongConNo.Text = "0";
                dtpNgayThu.Value = DateTime.Today;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void SetupGrid()
        {
        }

        private void SetupGridHoaDonConNo()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "MaHD", HeaderText = "Mã HD", DataPropertyName = "MaHD" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "NgayLap", HeaderText = "Ngày lập", DataPropertyName = "NgayLap" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "KhachCanTra", HeaderText = "Khách cần trả", DataPropertyName = "KhachCanTra" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "TienKhachTra", HeaderText = "Đã trả", DataPropertyName = "TienKhachTra" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "ConNo", HeaderText = "Còn nợ", DataPropertyName = "ConNo" });
        }

        private void SetupGridPhieuThu()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "MaPhieuThu", HeaderText = "Mã phiếu thu", DataPropertyName = "MaPhieuThu" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "NgayThu", HeaderText = "Ngày thu", DataPropertyName = "NgayThu" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "MaHD", HeaderText = "Mã HD", DataPropertyName = "MaHD" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "SoTienThu", HeaderText = "Số tiền thu", DataPropertyName = "SoTienThu" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "TenNV", HeaderText = "Nhân viên", DataPropertyName = "TenNV" });
            dgvChiTiet.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "GhiChu", HeaderText = "Ghi chú", DataPropertyName = "GhiChu" });
        }

        private void WireEvents()
        {
            Load += FrmCongNoKhachHang_Load;
            cboMaKH.SelectedIndexChanged += cboMaKH_SelectedIndexChanged;
            cboTenKH.SelectedIndexChanged += cboTenKH_SelectedIndexChanged;
            cboMaNV.SelectedIndexChanged += cboMaNV_SelectedIndexChanged;
            cboTenNV.SelectedIndexChanged += cboTenNV_SelectedIndexChanged;
            btnTim.Click += btnTimKiem_Click;
            btnLuu.Click += btnLuu_Click;
            btnLapPhieu.Click += btnLapPhieu_Click;
            btnXoa.Click += btnXoa_Click;
            btnLichSu.Click += btnLichSu_Click;
            btnThoat.Click += (s, e) => Close();
            txtTienThu.KeyPress += txtTienThu_KeyPress;
        }

        private void LoadComboNhanVien()
        {
            DataTable dt = _bll.GetDanhSachNhanVien();
            cboMaNV.DataSource = dt.Copy();
            cboMaNV.DisplayMember = "MaNV";
            cboMaNV.ValueMember = "MaNV";
            cboTenNV.DataSource = dt.Copy();
            cboTenNV.DisplayMember = "TenNV";
            cboTenNV.ValueMember = "MaNV";
        }

        private void LoadComboKhachHang()
        {
            DataTable dt = _bll.GetDanhSachKhachHang();
            cboMaKH.DataSource = dt.Copy();
            cboMaKH.DisplayMember = "MaKH";
            cboMaKH.ValueMember = "MaKH";
            cboTenKH.DataSource = dt.Copy();
            cboTenKH.DisplayMember = "TenKH";
            cboTenKH.ValueMember = "MaKH";
            cboTimKiem.DataSource = dt.Copy();
            cboTimKiem.DisplayMember = "MaKH";
            cboTimKiem.ValueMember = "MaKH";
        }

        private void LoadHoaDonConNo(string maKH)
        {
            SetupGridHoaDonConNo();
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _bll.GetHoaDonConNo(maKH);
            lblTongConNo.Text = _bll.GetTongConNo(maKH).ToString("N0") + " VND";
        }

        private void LoadLichSuPhieuThu(string maKH)
        {
            SetupGridPhieuThu();
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = _bll.GetLichSuPhieuThu(maKH);
        }

        private void cboMaKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cboMaKH.SelectedValue == null) return;
            try
            {
                _isLoading = true;
                string maKH = cboMaKH.SelectedValue.ToString();

                // ===== DEBUG - xóa sau khi fix =====
                DataTable dtTest = _bll.GetHoaDonConNo(maKH);
                string cols = string.Join(", ", dtTest.Columns.Cast<System.Data.DataColumn>()
                                                      .Select(c => c.ColumnName));
                MessageBox.Show(
                    $"maKH = '{maKH}'\n" +
                    $"Số dòng = {dtTest.Rows.Count}\n" +
                    $"Cột = {cols}",
                    "DEBUG");
                // ===== END DEBUG =====

                SyncKhachHang(maKH);
                LoadThongTinKhachHang(maKH);
                LoadHoaDonConNo(maKH);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _isLoading = false; }
        }

        private void cboTenKH_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cboTenKH.SelectedValue == null) return;
            try
            {
                _isLoading = true;
                string maKH = cboTenKH.SelectedValue.ToString();
                SyncKhachHang(maKH);
            }
            finally { _isLoading = false; }
        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cboMaNV.SelectedValue == null) return;
            try
            {
                _isLoading = true;
                string maNV = cboMaNV.SelectedValue.ToString();
                SyncNhanVien(maNV);
            }
            finally { _isLoading = false; }
        }

        private void cboTenNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading || cboTenNV.SelectedValue == null) return;
            try
            {
                _isLoading = true;
                string maNV = cboTenNV.SelectedValue.ToString();
                SyncNhanVien(maNV);
            }
            finally { _isLoading = false; }
        }

        private void btnLuu_Click(object sender, EventArgs e) => LapPhieu();
        private void btnLapPhieu_Click(object sender, EventArgs e) => LapPhieu();

        private void LapPhieu()
        {
            try
            {
                PhieuThuNoDTO dto = new PhieuThuNoDTO
                {
                    NgayThu = dtpNgayThu.Value.Date,
                    MaKH = cboMaKH.SelectedValue?.ToString(),
                    MaNV = cboMaNV.SelectedValue?.ToString(),
                    MaHD = GetSelectedHoaDon(),
                    SoTienThu = ParseMoney(txtTienThu.Text),
                    GhiChu = txtGhiChu.Text.Trim()
                };

                var result = _bll.LapPhieuThuNo(dto);
                MessageBox.Show(result.Item2, result.Item1 ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, result.Item1 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (result.Item1)
                {
                    ClearForm();
                    if (!string.IsNullOrWhiteSpace(dto.MaKH))
                    {
                        LoadHoaDonConNo(dto.MaKH);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChiTiet.CurrentRow == null) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa phiếu thu này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                DataGridViewRow row = dgvChiTiet.CurrentRow;
                string maPhieuThu = Convert.ToString(row.Cells["MaPhieuThu"].Value);
                string maHD = Convert.ToString(row.Cells["MaHD"].Value);
                decimal soTienThu = row.Cells["SoTienThu"].Value == DBNull.Value ? 0m : Convert.ToDecimal(row.Cells["SoTienThu"].Value);
                var result = _bll.XoaPhieuThu(maPhieuThu, maHD, soTienThu);
                MessageBox.Show(result.Item2, result.Item1 ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, result.Item1 ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (result.Item1 && cboMaKH.SelectedValue != null) LoadHoaDonConNo(cboMaKH.SelectedValue.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboTimKiem.SelectedValue == null) return;
                LoadLichSuPhieuThu(cboTimKiem.SelectedValue.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            if (cboMaKH.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn khách hàng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            LoadLichSuPhieuThu(cboMaKH.SelectedValue.ToString());
        }

        private void ClearForm()
        {
            _isLoading = true;
            cboMaNV.SelectedIndex = -1;
            cboMaKH.SelectedIndex = -1;
            cboTenNV.SelectedIndex = -1;
            cboTenKH.SelectedIndex = -1;
            txtTienThu.Clear();
            txtGhiChu.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            dtpNgayThu.Value = DateTime.Today;
            _isLoading = false;
            cboMaKH.Focus();
        }

        private void txtTienThu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '.' && ((TextBox)sender).Text.Contains("."))
            {
                e.Handled = true;
            }
        }

        private void DgvChiTiet_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvChiTiet.Columns[e.ColumnIndex].Name == "NgayThu" && e.Value != null && e.Value != DBNull.Value)
                e.Value = Convert.ToDateTime(e.Value).ToString("dd/MM/yyyy");
            if (dgvChiTiet.Columns[e.ColumnIndex].Name == "SoTienThu" && e.Value != null && e.Value != DBNull.Value)
                e.Value = Convert.ToDecimal(e.Value).ToString("#,##0.##") + " VND";
        }

        private void SyncKhachHang(string maKH)
        {
            cboMaKH.SelectedValue = maKH;
            cboTenKH.SelectedValue = maKH;
            LoadThongTinKhachHang(maKH);
        }

        private void SyncNhanVien(string maNV)
        {
            cboMaNV.SelectedValue = maNV;
            cboTenNV.SelectedValue = maNV;
        }

        private void LoadThongTinKhachHang(string maKH)
        {
            DataRow row = _bll.GetThongTinKhachHang(maKH);
            if (row == null) return;
            txtDienThoai.Text = Convert.ToString(row["DienThoai"]);
            txtDiaChi.Text = Convert.ToString(row["DiaChi"]);
        }

        private string GetSelectedHoaDon()
        {
            if (dgvChiTiet.CurrentRow == null) return string.Empty;
            if (!dgvChiTiet.Columns.Contains("MaHD")) return string.Empty;
            return Convert.ToString(dgvChiTiet.CurrentRow.Cells["MaHD"].Value);
        }

        private static decimal ParseMoney(string text)
        {
            decimal.TryParse(text, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal value);
            return value;
        }
    }
}
