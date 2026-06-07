using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DAL;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmQuanLyNhapHang : Form
    {
        private bool isAdding;
        private bool isEditing;

        private PhieuNhapSchemaContext _phieuNhapCtx;

        private DataTable dtNCC;
        private DataTable dtSP;
        private DataTable dtNV;
        private DataTable _dtChiTietDraft;

        public FrmQuanLyNhapHang()
        {
            InitializeComponent();

            this.Load += FrmQuanLyNhapHang_Load;

            thêmPNToolStripMenuItem.Click += ThemPNToolStripMenuItem_Click;
            lưuPNToolStripMenuItem.Click += LuuPNToolStripMenuItem_Click;
            xóaPNToolStripMenuItem.Click += XoaPNToolStripMenuItem_Click;
            sửaPNToolStripMenuItem.Click += SuaPNToolStripMenuItem_Click;
            lịchSửNhậpToolStripMenuItem.Click += LichSuNhapToolStripMenuItem_Click;
            thoátToolStripMenuItem1.Click += ThoatToolStripMenuItem1_Click;

            cbbMaNCC.SelectedIndexChanged += CbbNCC_SelectedIndexChanged;
            cbbTenNCC.SelectedIndexChanged += CbbNCC_SelectedIndexChanged;
            cbbtenSP.SelectedIndexChanged += CbbtenSP_SelectedIndexChanged;

            txtSoLuong.TextChanged += (s, e) => Recalc();
            txtDonGia.TextChanged += (s, e) => Recalc();
            txtChietKhau.TextChanged += (s, e) => Recalc();

            datagvHangNhap.CellClick += DatagvHangNhap_CellClick;

            ConfigureStaticUiProps();
        }

        private void ConfigureStaticUiProps()
        {
            txtDienThoaiNCC.Enabled = false;
            txtDiaChiNCC.Enabled = false;
            txtTongTien.Enabled = false;
            txtCongNoNCC.Enabled = false;
            tctCanTraNCC.Enabled = false;
        }

        private void FrmQuanLyNhapHang_Load(object sender, EventArgs e)
        {
            EnsureSchemaLoaded();
            LoadCombos();
            SetState(false);
            LoadPhieuNhapHistory();
        }

        private void EnsureSchemaLoaded()
        {
            if (_phieuNhapCtx == null)
                _phieuNhapCtx = PhieuNhapBUS.LoadSchemaContext();
        }

        private bool HasPhieuNhapCol(string col) => _phieuNhapCtx != null && _phieuNhapCtx.HasPhieuNhapCol(col);
        private bool HasChiTietCol(string col) => _phieuNhapCtx != null && _phieuNhapCtx.HasChiTietCol(col);

        private void SetState(bool editing)
        {
            isEditing = editing;

            txtMaPN.Enabled = editing && isAdding;
            NgayLapPN.Enabled = editing;
            txtTenNV.Enabled = editing;

            cbbMaNCC.Enabled = editing;
            cbbTenNCC.Enabled = editing;

            cbbLoaiSP.Enabled = editing;
            cbbtenSP.Enabled = editing;
            txtĐVT.Enabled = editing;
            txtSoLuong.Enabled = editing;
            txtDonGia.Enabled = editing;
            dateTimeHanSD.Enabled = editing;
            txtChietKhau.Enabled = editing;
        }

        private void LoadCombos()
        {
            LoadNhaCungCap();
            LoadSanPham();
            LoadNhanVien();
        }

        private void LoadNhaCungCap()
        {
            try
            {
                dtNCC = SupplierBUS.GetBindingTable();

                BindingSource bsMa = new BindingSource { DataSource = dtNCC };
                BindingSource bsTen = new BindingSource { DataSource = dtNCC };

                cbbMaNCC.DisplayMember = "MaNCC";
                cbbMaNCC.ValueMember = "MaNCC";
                cbbMaNCC.DataSource = bsMa;

                cbbTenNCC.DisplayMember = "TenNCC";
                cbbTenNCC.ValueMember = "MaNCC";
                cbbTenNCC.DataSource = bsTen;
            }
            catch (Exception ex)
            {
                dtNCC = null;
                cbbMaNCC.DataSource = null;
                cbbTenNCC.DataSource = null;
                MessageBox.Show("Không tải được danh sách NCC: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSanPham()
        {
            try
            {
                dtSP = ProductBUS.GetSanPhamForNhapHangCombo();

                cbbtenSP.DisplayMember = dtSP.Columns.Contains("TenSP") ? "TenSP" : dtSP.Columns[0].ColumnName;
                cbbtenSP.ValueMember = dtSP.Columns.Contains("MaSP") ? "MaSP" : dtSP.Columns[0].ColumnName;
                cbbtenSP.DataSource = dtSP;

                // Loại SP nếu có
                if (dtSP.Columns.Contains("LoaiSP"))
                {
                    DataView dv = new DataView(dtSP);
                    DataTable dtLoai = dv.ToTable(true, "LoaiSP");
                    cbbLoaiSP.DisplayMember = "LoaiSP";
                    cbbLoaiSP.ValueMember = "LoaiSP";
                    cbbLoaiSP.DataSource = dtLoai;
                }
                else
                {
                    cbbLoaiSP.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                dtSP = null;
                cbbtenSP.DataSource = null;
                cbbLoaiSP.DataSource = null;
                MessageBox.Show("Không tải được danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadNhanVien()
        {
            try
            {
                dtNV = EmployeeBUS.GetBindingTable();
                txtTenNV.DisplayMember = "TenNV";
                txtTenNV.ValueMember = "MaNV";
                txtTenNV.DataSource = dtNV;

                if (!string.IsNullOrWhiteSpace(Session.MaNV))
                {
                    try { txtTenNV.SelectedValue = Session.MaNV; }
                    catch { }
                }
            }
            catch
            {
                dtNV = null;
                txtTenNV.DataSource = null;
            }
        }

        private void CbbNCC_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                string maNCC = null;
                if (cbbMaNCC.SelectedValue != null)
                    maNCC = cbbMaNCC.SelectedValue.ToString();
                else if (cbbTenNCC.SelectedValue != null)
                    maNCC = cbbTenNCC.SelectedValue.ToString();

                if (dtNCC == null || string.IsNullOrWhiteSpace(maNCC))
                    return;

                DataRow[] rows = dtNCC.Select("MaNCC = '" + maNCC.Replace("'", "''") + "'");
                if (rows.Length > 0)
                {
                    txtDienThoaiNCC.Text = rows[0]["DienThoai"]?.ToString();
                    txtDiaChiNCC.Text = rows[0]["DiaChi"]?.ToString();
                }
            }
            catch
            {
            }
        }

        private void CbbtenSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (dtSP == null || cbbtenSP.SelectedValue == null)
                    return;

                string maSP = cbbtenSP.SelectedValue.ToString();
                DataRow[] rows = dtSP.Select("MaSP = '" + maSP.Replace("'", "''") + "'");
                if (rows.Length <= 0)
                    return;

                if (dtSP.Columns.Contains("DonViTinh"))
                    txtĐVT.Text = rows[0]["DonViTinh"]?.ToString();

                if (dtSP.Columns.Contains("GiaNhap"))
                    txtDonGia.Text = rows[0]["GiaNhap"]?.ToString();

                if (dtSP.Columns.Contains("LoaiSP"))
                    cbbLoaiSP.Text = rows[0]["LoaiSP"]?.ToString();

                Recalc();
            }
            catch
            {
            }
        }

        private void Recalc()
        {
            decimal donGia;
            decimal soLuong;
            decimal chietKhau;

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out donGia)) donGia = 0;
            if (!decimal.TryParse(txtSoLuong.Text.Trim(), out soLuong)) soLuong = 0;
            if (!decimal.TryParse(txtChietKhau.Text.Trim(), out chietKhau)) chietKhau = 0;

            decimal tong = (soLuong * donGia) - chietKhau;
            if (tong < 0) tong = 0;

            txtTongTien.Text = tong.ToString("0.##");
            tctCanTraNCC.Text = tong.ToString("0.##");
        }

        private string GenerateMaPN()
        {
            try
            {
                return PhieuNhapBUS.GenerateNextMaPN();
            }
            catch
            {
                return "PN001";
            }
        }

        private void ClearForm()
        {
            txtMaPN.Clear();
            NgayLapPN.Value = DateTime.Now;

            txtSoLuong.Clear();
            txtDonGia.Clear();
            txtChietKhau.Clear();
            txtĐVT.Clear();
            txtTongTien.Clear();
            txtCongNoNCC.Clear();
            tctCanTraNCC.Clear();
        }

        private void EnsureChiTietDraftTable()
        {
            if (_dtChiTietDraft == null)
                _dtChiTietDraft = new DataTable();

            if (!_dtChiTietDraft.Columns.Contains("MaPN")) _dtChiTietDraft.Columns.Add("MaPN", typeof(string));
            if (!_dtChiTietDraft.Columns.Contains("MaSP")) _dtChiTietDraft.Columns.Add("MaSP", typeof(string));
            if (!_dtChiTietDraft.Columns.Contains("TenSP")) _dtChiTietDraft.Columns.Add("TenSP", typeof(string));
            if (!_dtChiTietDraft.Columns.Contains("LoaiSP")) _dtChiTietDraft.Columns.Add("LoaiSP", typeof(string));
            if (!_dtChiTietDraft.Columns.Contains("DonViTinh")) _dtChiTietDraft.Columns.Add("DonViTinh", typeof(string));
            if (!_dtChiTietDraft.Columns.Contains("SoLuong")) _dtChiTietDraft.Columns.Add("SoLuong", typeof(int));
            if (!_dtChiTietDraft.Columns.Contains("DonGia")) _dtChiTietDraft.Columns.Add("DonGia", typeof(decimal));
            if (!_dtChiTietDraft.Columns.Contains("HanSuDung")) _dtChiTietDraft.Columns.Add("HanSuDung", typeof(DateTime));
            if (!_dtChiTietDraft.Columns.Contains("ChietKhau")) _dtChiTietDraft.Columns.Add("ChietKhau", typeof(decimal));
            if (!_dtChiTietDraft.Columns.Contains("ThanhTien")) _dtChiTietDraft.Columns.Add("ThanhTien", typeof(decimal));
        }

        private void LoadPhieuNhapHistory()
        {
            try
            {
                DataTable dt = PhieuNhapBUS.GetPhieuNhapHistory();
                DataGridViewUIHelper.BindDataSourceFresh(datagvHangNhap, dt);
                DataGridViewUIHelper.ApplyReadOnlySingleSelect(datagvHangNhap);
                DataGridViewUIHelper.ApplyStandardBrowseGridLayout(datagvHangNhap);
            }
            catch
            {
                datagvHangNhap.DataSource = null;
            }
        }

        private void LoadChiTietByMaPN(string maPN)
        {
            if (string.IsNullOrWhiteSpace(maPN))
                return;

            EnsureSchemaLoaded();

            if (_phieuNhapCtx.ChiTietSchema == null || _phieuNhapCtx.ChiTietSchema.Columns.Count == 0)
            {
                datagvChiTiet.DataSource = null;
                return;
            }

            if (!HasChiTietCol("MaPN"))
            {
                MessageBox.Show("Không tìm thấy cột MaPN trong bảng chi tiết phiếu nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                DataTable dt = PhieuNhapBUS.GetChiTietByMaPN(_phieuNhapCtx, maPN);
                if (dt == null)
                {
                    datagvChiTiet.DataSource = null;
                    return;
                }

                if (!dt.Columns.Contains("TenSP")) dt.Columns.Add("TenSP", typeof(string));
                if (!dt.Columns.Contains("LoaiSP")) dt.Columns.Add("LoaiSP", typeof(string));
                if (!dt.Columns.Contains("DonViTinh")) dt.Columns.Add("DonViTinh", typeof(string));

                // Chuẩn hoá DVT <=> DonViTinh để grid/in luôn dùng một cột thống nhất
                if (dt.Columns.Contains("DVT"))
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        if (string.IsNullOrWhiteSpace(r["DonViTinh"]?.ToString()))
                            r["DonViTinh"] = r["DVT"]?.ToString();
                    }
                }

                if (dtSP == null || dtSP.Rows.Count == 0)
                    LoadSanPham();

                if (dtSP != null && dtSP.Columns.Contains("MaSP"))
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        string maSP = r["MaSP"]?.ToString();
                        if (string.IsNullOrWhiteSpace(maSP)) continue;
                        DataRow[] found = dtSP.Select("MaSP = '" + maSP.Replace("'", "''") + "'");
                        if (found.Length <= 0) continue;

                        if (string.IsNullOrWhiteSpace(r["TenSP"]?.ToString()) && dtSP.Columns.Contains("TenSP"))
                            r["TenSP"] = found[0]["TenSP"]?.ToString();
                        if (string.IsNullOrWhiteSpace(r["LoaiSP"]?.ToString()) && dtSP.Columns.Contains("LoaiSP"))
                            r["LoaiSP"] = found[0]["LoaiSP"]?.ToString();
                        if (string.IsNullOrWhiteSpace(r["DonViTinh"]?.ToString()))
                        {
                            if (dtSP.Columns.Contains("DonViTinh"))
                                r["DonViTinh"] = found[0]["DonViTinh"]?.ToString();
                            else if (dtSP.Columns.Contains("DVT"))
                                r["DonViTinh"] = found[0]["DVT"]?.ToString();
                        }
                    }
                }

                DataGridViewUIHelper.BindDataSourceFresh(datagvChiTiet, dt);

                // Ẩn cột DVT cũ, hiển thị duy nhất DonViTinh để tránh lệch hiển thị
                if (datagvChiTiet.Columns.Contains("DVT"))
                    datagvChiTiet.Columns["DVT"].Visible = false;
                if (datagvChiTiet.Columns.Contains("DonViTinh"))
                    datagvChiTiet.Columns["DonViTinh"].HeaderText = "ĐVT";

                if (datagvChiTiet.Columns.Contains("TenSP"))
                {
                    datagvChiTiet.Columns["TenSP"].HeaderText = "Tên SP";
                    datagvChiTiet.Columns["TenSP"].Visible = true;
                    if (datagvChiTiet.Columns.Contains("MaSP"))
                        datagvChiTiet.Columns["TenSP"].DisplayIndex = datagvChiTiet.Columns["MaSP"].DisplayIndex + 1;
                }

                DataGridViewUIHelper.ApplyReadOnlySingleSelect(datagvChiTiet);
                DataGridViewUIHelper.ApplyStandardBrowseGridLayout(datagvChiTiet);

                if (datagvChiTiet.Columns.Contains("TenSP"))
                    datagvChiTiet.Columns["TenSP"].Visible = true;

                UpdateTongTienFromChiTiet(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được chi tiết phiếu nhập: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateTongTienFromChiTiet(DataTable dt)
        {
            try
            {
                decimal tong = 0;
                if (dt == null)
                    return;

                foreach (DataRow r in dt.Rows)
                {
                    if (dt.Columns.Contains("ThanhTien"))
                    {
                        decimal v;
                        if (decimal.TryParse(r["ThanhTien"]?.ToString(), out v))
                            tong += v;
                    }
                    else
                    {
                        decimal sl = 0;
                        decimal dg = 0;
                        decimal ck = 0;

                        if (dt.Columns.Contains("SoLuong")) decimal.TryParse(r["SoLuong"]?.ToString(), out sl);
                        else if (dt.Columns.Contains("SoLuongNhap")) decimal.TryParse(r["SoLuongNhap"]?.ToString(), out sl);
                        else if (dt.Columns.Contains("SL")) decimal.TryParse(r["SL"]?.ToString(), out sl);

                        if (dt.Columns.Contains("DonGia")) decimal.TryParse(r["DonGia"]?.ToString(), out dg);
                        else if (dt.Columns.Contains("GiaNhap")) decimal.TryParse(r["GiaNhap"]?.ToString(), out dg);

                        if (dt.Columns.Contains("ChietKhau")) decimal.TryParse(r["ChietKhau"]?.ToString(), out ck);

                        decimal line = (sl * dg) - ck;
                        if (line > 0) tong += line;
                    }
                }

                txtCongNoNCC.Text = tong.ToString("0.##");
            }
            catch
            {
            }
        }

        private void DatagvHangNhap_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvHangNhap.CurrentRow == null)
                return;

            // Nếu đang xem danh sách phiếu nhập (history) thì chọn MaPN để load chi tiết
            if (datagvHangNhap.Columns.Contains("MaPN"))
            {
                string maPN = datagvHangNhap.CurrentRow.Cells["MaPN"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(maPN))
                {
                    txtMaPN.Text = maPN;
                    LoadChiTietByMaPN(maPN);
                }
            }

            // Nếu grid đang là chi tiết thì đổ lại các ô (khi có cột)
            if (datagvHangNhap.Columns.Contains("MaSP"))
            {
                string maSP = datagvHangNhap.CurrentRow.Cells["MaSP"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(maSP))
                {
                    try { cbbtenSP.SelectedValue = maSP; }
                    catch { }
                }
            }
            if (datagvHangNhap.Columns.Contains("SoLuong")) txtSoLuong.Text = datagvHangNhap.CurrentRow.Cells["SoLuong"].Value?.ToString();
            if (datagvHangNhap.Columns.Contains("SoLuongNhap")) txtSoLuong.Text = datagvHangNhap.CurrentRow.Cells["SoLuongNhap"].Value?.ToString();
            if (datagvHangNhap.Columns.Contains("SL")) txtSoLuong.Text = datagvHangNhap.CurrentRow.Cells["SL"].Value?.ToString();

            if (datagvHangNhap.Columns.Contains("DonGia")) txtDonGia.Text = datagvHangNhap.CurrentRow.Cells["DonGia"].Value?.ToString();
            if (datagvHangNhap.Columns.Contains("GiaNhap")) txtDonGia.Text = datagvHangNhap.CurrentRow.Cells["GiaNhap"].Value?.ToString();

            if (datagvHangNhap.Columns.Contains("ChietKhau")) txtChietKhau.Text = datagvHangNhap.CurrentRow.Cells["ChietKhau"].Value?.ToString();

            DateTime d;
            if (datagvHangNhap.Columns.Contains("HanSuDung") && DateTime.TryParse(datagvHangNhap.CurrentRow.Cells["HanSuDung"].Value?.ToString(), out d))
                dateTimeHanSD.Value = d;
            else if (datagvHangNhap.Columns.Contains("HSD") && DateTime.TryParse(datagvHangNhap.CurrentRow.Cells["HSD"].Value?.ToString(), out d))
                dateTimeHanSD.Value = d;

            Recalc();
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void hàngTrảLạiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Designer đang trỏ nhầm vào menu Sửa
            SuaPNToolStripMenuItem_Click(sender, e);
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Designer đang trỏ nhầm vào menu In
            InPNToolStripMenuItem_Click(sender, e);
        }

        private void ThemPNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            SetState(true);
            ClearForm();
            EnsureChiTietDraftTable();
            datagvChiTiet.DataSource = _dtChiTietDraft;
            EnsureChiTietGridColumns();
            txtMaPN.Text = GenerateMaPN();
            txtMaPN.Focus();
        }

        private void SuaPNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Phiếu nhập đã lưu không được phép chỉnh sửa.\nVui lòng xóa phiếu cũ và tạo phiếu mới nếu cần điều chỉnh.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            SetState(false);
        }

        private void LuuPNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureSchemaLoaded();

            // Validate header
            if (string.IsNullOrWhiteSpace(txtMaPN.Text))
            {
                MessageBox.Show("Vui lòng nhập mã phiếu nhập!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaPN.Focus(); return;
            }
            if (txtTenNV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên lập phiếu!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenNV.Focus(); return;
            }
            if (cbbMaNCC.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbMaNCC.Focus(); return;
            }

            // Validate chi tiết draft
            if (_dtChiTietDraft == null || _dtChiTietDraft.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm nào trong phiếu.\nVui lòng nhấn '+ Thêm dòng' để thêm ít nhất 1 sản phẩm!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPN = txtMaPN.Text.Trim();
            string maNV = txtTenNV.SelectedValue.ToString();
            string maNCC = cbbMaNCC.SelectedValue.ToString();
            decimal chietKhau;
            if (!decimal.TryParse(txtChietKhau.Text.Trim(), out chietKhau)) chietKhau = 0;

            // Build summary for confirmation
            decimal tongTien = 0;
            foreach (DataRow r in _dtChiTietDraft.Rows)
                if (decimal.TryParse(r["ThanhTien"]?.ToString(), out decimal tt)) tongTien += tt;
            decimal canTra = tongTien - chietKhau;
            if (canTra < 0) canTra = 0;

            string summary = $"Phiếu nhập  : {maPN}\n"
                           + $"NCC         : {cbbTenNCC.Text}\n"
                           + $"Số SP       : {_dtChiTietDraft.Rows.Count} dòng\n"
                           + $"Tổng tiền   : {tongTien:N0} VNĐ\n"
                           + $"Chiết khấu  : {chietKhau:N0} VNĐ\n"
                           + $"Cần trả NCC : {canTra:N0} VNĐ\n\n"
                           + "Bạn có chắc chắn muốn lưu phiếu nhập này không?";

            if (MessageBox.Show(summary, "Xác nhận lưu phiếu nhập",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                PhieuNhapBUS.SavePhieuNhapWithChiTiet(
                    _phieuNhapCtx, maPN, NgayLapPN.Value, maNV, maNCC, chietKhau, _dtChiTietDraft);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu phiếu nhập: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Công nợ được theo dõi qua PhieuNhap.NoNCC (computed column)
            // Việc chi trả được thực hiện qua form Công nợ NCC → Lập phiếu chi

            // Ask to print immediately
            DialogResult printNow = MessageBox.Show(
                $"✅ Lưu phiếu nhập {maPN} thành công!\n\nBạn có muốn in phiếu nhập ngay không?",
                "Lưu thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            string savedMaPN = maPN;
            SetState(false);
            ClearForm();
            _dtChiTietDraft = null;
            if (datagvChiTiet != null) datagvChiTiet.DataSource = null;
            LoadPhieuNhapHistory();

            if (printNow == DialogResult.Yes)
                PrintPhieuNhap(savedMaPN);
        }

        private void XoaPNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EnsureSchemaLoaded();

            if (string.IsNullOrWhiteSpace(txtMaPN.Text))
            {
                MessageBox.Show("Vui lòng chọn mã phiếu nhập cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maPN = txtMaPN.Text.Trim();

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                PhieuNhapBUS.DeletePhieuNhap(_phieuNhapCtx, maPN);

                MessageBox.Show("Xóa phiếu nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadPhieuNhapHistory();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không thể xóa phiếu nhập. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa phiếu nhập. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LichSuNhapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadPhieuNhapHistory();
        }

        private void ThoatToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PrintPhieuNhap(string maPN)
        {
            try
            {
                DataTable dtChiTiet = PhieuNhapBUS.GetChiTietByMaPN(_phieuNhapCtx, maPN);
                if (dtChiTiet == null || dtChiTiet.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chi tiết phiếu nhập để in.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string tenNCC = cbbTenNCC.Text;
                string tenNV = txtTenNV.Text;
                string ngayLap = NgayLapPN.Value.ToString("dd/MM/yyyy");
                decimal tongCongNo = 0;
                decimal.TryParse(tctCanTraNCC.Text, out tongCongNo);

                var pd = new System.Drawing.Printing.PrintDocument();
                pd.DocumentName = "PhieuNhap_" + maPN;
                pd.DefaultPageSettings.Landscape = true;

                pd.PrintPage += (s, ev) =>
                {
                    System.Drawing.Graphics g = ev.Graphics;
                    int x = 35;
                    int y = 25;
                    int pageW = (int)ev.PageBounds.Width - 70;

                    using (System.Drawing.Font fCompany = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold))
                    using (System.Drawing.Font fTitle = new System.Drawing.Font("Arial", 18, System.Drawing.FontStyle.Bold))
                    using (System.Drawing.Font fBold = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold))
                    using (System.Drawing.Font fNormal = new System.Drawing.Font("Arial", 9))
                    using (System.Drawing.Font fSmall = new System.Drawing.Font("Arial", 8))
                    using (System.Drawing.Brush brBlack = System.Drawing.Brushes.Black)
                    using (System.Drawing.Brush brWhite = System.Drawing.Brushes.White)
                    using (System.Drawing.Brush brHeader = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(35, 90, 140)))
                    using (System.Drawing.Brush brSoft = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(243, 248, 252)))
                    using (System.Drawing.Pen penBorder = new System.Drawing.Pen(System.Drawing.Color.FromArgb(180, 190, 200)))
                    using (System.Drawing.Pen penAccent = new System.Drawing.Pen(System.Drawing.Color.FromArgb(35, 90, 140), 2))
                    {
                        string company = "HỆ THỐNG QUẢN LÝ VẬT TƯ NÔNG NGHIỆP";
                        SizeF companySize = g.MeasureString(company, fCompany);
                        float companyX = Math.Max(x, x + (pageW - companySize.Width) / 2);
                        g.DrawString(company, fCompany, brHeader, new PointF(companyX, y));
                        y += 20;

                        string title = "PHIẾU NHẬP HÀNG";
                        SizeF titleSize = g.MeasureString(title, fTitle);
                        float titleX = Math.Max(x, x + (pageW - titleSize.Width) / 2);
                        g.DrawString(title, fTitle, brHeader, new PointF(titleX, y));
                        y += 28;
                        g.DrawLine(penAccent, x, y, x + pageW, y);
                        y += 10;

                        int boxH = 74;
                        g.FillRectangle(brSoft, x, y, pageW, boxH);
                        g.DrawRectangle(penBorder, x, y, pageW, boxH);

                        int leftX = x + 14;
                        int rightX = x + pageW / 2 + 10;
                        int lineY = y + 12;
                        g.DrawString("Mã phiếu: " + maPN, fBold, brBlack, leftX, lineY);
                        g.DrawString("Ngày lập: " + ngayLap, fBold, brBlack, rightX, lineY);
                        lineY += 18;
                        g.DrawString("Nhân viên: " + tenNV, fNormal, brBlack, leftX, lineY);
                        g.DrawString("Nhà cung cấp: " + tenNCC, fNormal, brBlack, rightX, lineY);
                        lineY += 18;
                        g.DrawString("Tổng cần trả: " + tongCongNo.ToString("N0") + " VNĐ", fBold, brHeader, leftX, lineY);
                        g.DrawString("Số dòng hàng: " + dtChiTiet.Rows.Count, fNormal, brBlack, rightX, lineY);

                        y += boxH + 12;

                        int[] colW = { 40, 90, 215, 60, 75, 92, 90, 100 };
                        string[] hdrs = { "STT", "Mã SP", "Tên SP", "ĐVT", "Số lượng", "Đơn giá", "Chiết khấu", "Thành tiền" };

                        int headerH = 26;
                        g.FillRectangle(brHeader, x, y, pageW, headerH);
                        int cx = x;
                        for (int i = 0; i < hdrs.Length; i++)
                        {
                            g.DrawRectangle(penBorder, cx, y, colW[i], headerH);
                            g.DrawString(hdrs[i], fBold, brWhite, cx + 3, y + 5);
                            cx += colW[i];
                        }
                        y += headerH;

                        decimal grandTotal = 0;
                        int stt = 1;
                        foreach (DataRow row in dtChiTiet.Rows)
                        {
                            string maSP = row.Table.Columns.Contains("MaSP") ? row["MaSP"]?.ToString() : string.Empty;
                            string tenSP = row.Table.Columns.Contains("TenSP") ? row["TenSP"]?.ToString() : string.Empty;
                            string dvt = row.Table.Columns.Contains("DonViTinh") ? row["DonViTinh"]?.ToString()
                                         : row.Table.Columns.Contains("DVT") ? row["DVT"]?.ToString() : string.Empty;
                            string slStr = row.Table.Columns.Contains("SoLuong") ? row["SoLuong"]?.ToString()
                                         : row.Table.Columns.Contains("SoLuongNhap") ? row["SoLuongNhap"]?.ToString()
                                         : row.Table.Columns.Contains("SL") ? row["SL"]?.ToString() : string.Empty;
                            string dgStr = row.Table.Columns.Contains("DonGia") ? row["DonGia"]?.ToString()
                                         : row.Table.Columns.Contains("GiaNhap") ? row["GiaNhap"]?.ToString()
                                         : row.Table.Columns.Contains("DonGiaNhap") ? row["DonGiaNhap"]?.ToString()
                                         : row.Table.Columns.Contains("Gia") ? row["Gia"]?.ToString()
                                         : row.Table.Columns.Contains("GiaMua") ? row["GiaMua"]?.ToString() : string.Empty;
                            string ckStr = row.Table.Columns.Contains("ChietKhau") ? row["ChietKhau"]?.ToString() : "0";
                            string ttStr = row.Table.Columns.Contains("ThanhTien") ? row["ThanhTien"]?.ToString() : string.Empty;

                            decimal sl = 0, dg = 0, ck = 0, thanhTien = 0;
                            decimal.TryParse(slStr, out sl);
                            decimal.TryParse(dgStr, out dg);
                            decimal.TryParse(ckStr, out ck);
                            if (!decimal.TryParse(ttStr, out thanhTien))
                                thanhTien = (sl * dg) - ck;
                            if (thanhTien < 0) thanhTien = 0;
                            grandTotal += thanhTien;

                            if (stt % 2 == 0)
                                g.FillRectangle(brSoft, x, y, pageW, 22);

                            string[] cells =
                            {
                                stt.ToString(),
                                maSP,
                                tenSP,
                                dvt,
                                sl.ToString("N0"),
                                dg.ToString("N0"),
                                ck.ToString("N0"),
                                thanhTien.ToString("N0")
                            };

                            cx = x;
                            for (int i = 0; i < cells.Length; i++)
                            {
                                g.DrawRectangle(penBorder, cx, y, colW[i], 22);
                                g.DrawString(cells[i], fSmall, brBlack, cx + 3, y + 4);
                                cx += colW[i];
                            }

                            y += 22;
                            stt++;
                        }

                        y += 10;
                        g.DrawLine(penAccent, x, y, x + pageW, y);
                        y += 8;

                        string totalText = "TỔNG CỘNG: " + grandTotal.ToString("N0") + " VNĐ";
                        SizeF totalSize = g.MeasureString(totalText, fBold);
                        g.DrawString(totalText, fBold, brHeader, x + pageW - totalSize.Width, y);
                        y += 28;

                        int signY = y + 12;
                        g.DrawString("Người lập phiếu", fBold, brBlack, x + 40, signY);
                        g.DrawString("Thủ kho", fBold, brBlack, x + pageW / 2 - 25, signY);
                        g.DrawString("Kế toán", fBold, brBlack, x + pageW - 110, signY);
                        signY += 16;
                        g.DrawString("(Ký, ghi rõ họ tên)", fSmall, brBlack, x + 28, signY);
                        g.DrawString("(Ký, ghi rõ họ tên)", fSmall, brBlack, x + pageW / 2 - 45, signY);
                        g.DrawString("(Ký, ghi rõ họ tên)", fSmall, brBlack, x + pageW - 128, signY);

                        g.DrawString("In lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fSmall, brBlack, x, (int)ev.PageBounds.Height - 35);
                    }
                };

                var preview = new System.Windows.Forms.PrintPreviewDialog
                {
                    Document = pd,
                    Width = 1100,
                    Height = 780,
                    Text = "Xem trước phiếu nhập — " + maPN
                };
                preview.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi in phiếu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InPNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaPN.Text))
            {
                MessageBox.Show(
                    "Vui lòng chọn một phiếu nhập từ danh sách 'Lịch sử phiếu nhập' trước khi in!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PrintPhieuNhap(txtMaPN.Text.Trim());
        }

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            EnsureChiTietDraftTable();
            datagvChiTiet.DataSource = _dtChiTietDraft;

            string maPN = txtMaPN.Text.Trim();
            string maSP = cbbtenSP.SelectedValue != null ? cbbtenSP.SelectedValue.ToString() : string.Empty;
            string tenSP = cbbtenSP.Text.Trim();
            string loaiSP = cbbLoaiSP.Text.Trim();
            string dvt = txtĐVT.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSP))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trước khi thêm dòng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDonGia.Focus();
                return;
            }

            decimal chietKhau = 0;
            decimal.TryParse(txtChietKhau.Text.Trim(), out chietKhau);
            DateTime hanSD = dateTimeHanSD.Value.Date;
            decimal thanhTien = (soLuong * donGia) - chietKhau;
            if (thanhTien < 0) thanhTien = 0;

            DataRow row = _dtChiTietDraft.NewRow();
            row["MaPN"] = maPN;
            row["MaSP"] = maSP;
            row["TenSP"] = tenSP;
            row["LoaiSP"] = loaiSP;
            row["DonViTinh"] = dvt;
            row["SoLuong"] = soLuong;
            row["DonGia"] = donGia;
            row["HanSuDung"] = hanSD;
            row["ChietKhau"] = chietKhau;
            row["ThanhTien"] = thanhTien;
            _dtChiTietDraft.Rows.Add(row);
        }

        private void btnXoaDong_Click(object sender, EventArgs e)
        {
            if (_dtChiTietDraft == null || datagvChiTiet.CurrentRow == null || datagvChiTiet.CurrentRow.IsNewRow)
                return;

            if (datagvChiTiet.CurrentRow.DataBoundItem is DataRowView drv)
            {
                drv.Row.Delete();
            }
            else
            {
                datagvChiTiet.Rows.Remove(datagvChiTiet.CurrentRow);
            }
        }

        private void EnsureChiTietGridColumns()
        {
            if (datagvChiTiet.Columns.Count > 0)
                return;

            datagvChiTiet.AutoGenerateColumns = false;
            datagvChiTiet.AllowUserToAddRows = false;
            datagvChiTiet.Columns.Add("MaPN", "Mã phiếu");
            datagvChiTiet.Columns.Add("MaSP", "Mã SP");
            datagvChiTiet.Columns.Add("TenSP", "Tên SP");
            datagvChiTiet.Columns.Add("LoaiSP", "Loại SP");
            datagvChiTiet.Columns.Add("DonViTinh", "ĐVT");
            datagvChiTiet.Columns.Add("SoLuong", "Số lượng");
            datagvChiTiet.Columns.Add("DonGia", "Đơn giá");
            datagvChiTiet.Columns.Add("HanSuDung", "Hạn SD");
            datagvChiTiet.Columns.Add("ChietKhau", "Chiết khấu");
            datagvChiTiet.Columns.Add("ThanhTien", "Thành tiền");

            datagvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datagvChiTiet.MultiSelect = false;
            datagvChiTiet.ReadOnly = false;
        }

        private void datagvChiTiet_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void xóaPNToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void lịchSửNhậpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tctCanTraNCC_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmQuanLyNhapHang_Load_1(object sender, EventArgs e)
        {

        }

        private void txtĐVT_TextChanged(object sender, EventArgs e)
        {

        }
    }
}