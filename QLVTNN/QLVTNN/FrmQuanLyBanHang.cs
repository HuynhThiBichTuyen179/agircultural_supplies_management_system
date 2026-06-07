using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DAL;
using QLVTNN.DTO;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmQuanLyBanHang : Form
    {
        private bool _syncingKH = false;
        private DataTable dtKH;
        private DataTable dtNV;
        private DataTable dtSP;
        private HoaDonSchemaContext _hoaDonCtx;
        private BindingSource _chiTietBindingSource;
        private HoaDonDTO _currentHoaDon;
        private HoaDonDTO _lastSavedHoaDon;
        private bool _isHistoryView;
        private DataTable _historyGrid;
        private bool _isHandlingHistoryClick;
        private DateTime _lastHistoryClickAt = DateTime.MinValue;

        public FrmQuanLyBanHang()
        {
            InitializeComponent();
            _chiTietBindingSource = new BindingSource();
            ConfigureStaticUiProps();

            Load += FrmQuanLyBanHang_Load;
            Activated += FrmQuanLyBanHang_Activated;
            txtTenNV.SelectedIndexChanged += TxtTenNV_SelectedIndexChanged;
            cbbMaKH.SelectedIndexChanged += CbbKhachHang_SelectedIndexChanged;
            cbbTenKH.SelectedIndexChanged += CbbKhachHang_SelectedIndexChanged;
            cbbLoaiSP.SelectedIndexChanged += CbbLoaiSP_SelectedIndexChanged;
            cbbTenSP.SelectedIndexChanged += CbbTenSP_SelectedIndexChanged;
            txtSoLuong.TextChanged += TxtSoLuong_TextChanged;
            txtTienKhachTra.TextChanged += TxtTienKhachTra_TextChanged;
            txtGiamGia.TextChanged += TxtGiamGia_TextChanged;
            btnThemVaoHD.Click += BtnThemVaoHD_Click;
            datagvHĐ.CellClick += DatagvHD_CellClick;
        }

        private void ConfigureStaticUiProps()
        {
            txtTenNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbMaKH.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbTenKH.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbLoaiSP.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbTenSP.DropDownStyle = ComboBoxStyle.DropDownList;

            txtDienThoaiKH.ReadOnly = true;
            txtDiaChiKH.ReadOnly = true;
            txtĐVT.ReadOnly = true;
            txtDonGia.ReadOnly = true;
            txtTongThanhTien.ReadOnly = true;
            txtKhachCanTra.ReadOnly = true;
            txtTienThua.ReadOnly = true;
            txtCongNoConLai.ReadOnly = true;
        }

        private void FrmQuanLyBanHang_Load(object sender, EventArgs e)
        {
            EnsureSchemaLoaded();
            LoadNhanVien();
            LoadKhachHang();
            LoadSanPham();
            InitPaymentMethods();
            InitNewHoaDon();
            SetState(true);
        }

        private void EnsureSchemaLoaded()
        {
            if (_hoaDonCtx == null)
                _hoaDonCtx = HoaDonBUS.LoadSchemaContext();
        }

        private void InitNewHoaDon()
        {
            _currentHoaDon = new HoaDonDTO
            {
                MaHD = HoaDonBUS.GenerateNextMaHD(),
                NgayLap = DateTime.Now,
                ChiTietHoaDons = new List<ChiTietHoaDonDTO>()
            };
            _lastSavedHoaDon = null;

            txtMaHD.Text = _currentHoaDon.MaHD;
            NgayLapHD.Value = _currentHoaDon.NgayLap;

            if (_chiTietBindingSource != null)
            {
                _chiTietBindingSource.DataSource = _currentHoaDon.ChiTietHoaDons;
                datagvHĐ.AutoGenerateColumns = true;
                datagvHĐ.DataSource = _chiTietBindingSource;
                ApplyDetailGridLayout();
            }

            ClearDetailFields();
            Recalc();
        }

        private void SetState(bool editing)
        {
            bool canEdit = editing && !_isHistoryView;

            txtMaHD.Enabled = canEdit;
            NgayLapHD.Enabled = canEdit;

            txtTenNV.Enabled = canEdit;
            cbbMaKH.Enabled = canEdit;
            cbbTenKH.Enabled = canEdit;

            cbbLoaiSP.Enabled = canEdit;
            cbbTenSP.Enabled = canEdit;
            txtSoLuong.Enabled = canEdit;
            if (btnThemVaoHD != null) btnThemVaoHD.Enabled = canEdit;

            txtTienKhachTra.Enabled = canEdit;
            txtGiamGia.Enabled = canEdit;
        }

        private void LoadSanPham()
        {
            try
            {
                dtSP = ProductBUS.GetSanPhamForBanHangCombo();

                if (dtSP == null || dtSP.Rows.Count == 0)
                {
                    cbbLoaiSP.DataSource = null;
                    cbbTenSP.DataSource = null;
                    return;
                }

                if (dtSP.Columns.Contains("LoaiSP"))
                {
                    DataView dv = new DataView(dtSP);
                    DataTable dtLoai = dv.ToTable(true, "LoaiSP");
                    cbbLoaiSP.DataSource = dtLoai;
                    cbbLoaiSP.DisplayMember = "LoaiSP";
                    cbbLoaiSP.ValueMember = "LoaiSP";
                }
                else
                {
                    cbbLoaiSP.DataSource = null;
                }

                BindTenSPByLoai();
            }
            catch (Exception ex)
            {
                dtSP = null;
                cbbLoaiSP.DataSource = null;
                cbbTenSP.DataSource = null;
                MessageBox.Show("Không tải được danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindTenSPByLoai()
        {
            if (dtSP == null)
            {
                cbbTenSP.DataSource = null;
                return;
            }

            string loai = cbbLoaiSP.SelectedValue != null ? cbbLoaiSP.SelectedValue.ToString() : cbbLoaiSP.Text;
            DataTable source;

            if (!string.IsNullOrWhiteSpace(loai) && dtSP.Columns.Contains("LoaiSP"))
            {
                DataView dv = new DataView(dtSP);
                dv.RowFilter = "LoaiSP = '" + loai.Replace("'", "''") + "'";
                source = dv.ToTable();
            }
            else
            {
                source = dtSP.Copy();
            }

            cbbTenSP.DataSource = source;
            cbbTenSP.DisplayMember = source.Columns.Contains("TenSP") ? "TenSP" : source.Columns[0].ColumnName;
            cbbTenSP.ValueMember = source.Columns.Contains("MaSP") ? "MaSP" : source.Columns[0].ColumnName;

            if (source.Rows.Count > 0)
            {
                try { cbbTenSP.SelectedIndex = 0; } catch { }
                FillSelectedProductInfo();
            }
        }

        private void ReloadSanPhamKeepSelection()
        {
            try
            {
                string selected = cbbTenSP.SelectedValue == null ? null : cbbTenSP.SelectedValue.ToString();
                LoadSanPham();
                if (!string.IsNullOrWhiteSpace(selected) && cbbTenSP.DataSource != null)
                {
                    try { cbbTenSP.SelectedValue = selected; } catch { }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chọn sản phẩm lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmQuanLyBanHang_Activated(object sender, EventArgs e)
        {
            ReloadSanPhamKeepSelection();
        }

        private void TxtSoLuong_TextChanged(object sender, EventArgs e) => Recalc();
        private void TxtTienKhachTra_TextChanged(object sender, EventArgs e) => Recalc();
        private void TxtGiamGia_TextChanged(object sender, EventArgs e) => Recalc();

        private void InitPaymentMethods()
        {
            cbbPTTT.Items.Clear();
            cbbPTTT.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản" });
            if (cbbPTTT.Items.Count > 0)
                cbbPTTT.SelectedIndex = 0;
        }

        private void LoadNhanVien()
        {
            try
            {
                dtNV = EmployeeBUS.GetBindingTable();
                txtTenNV.DataSource = dtNV;
                txtTenNV.DisplayMember = dtNV.Columns.Contains("TenNV") ? "TenNV" : dtNV.Columns[0].ColumnName;
                txtTenNV.ValueMember = dtNV.Columns.Contains("MaNV") ? "MaNV" : dtNV.Columns[0].ColumnName;

                if (!string.IsNullOrWhiteSpace(Session.MaNV))
                {
                    try { txtTenNV.SelectedValue = Session.MaNV; } catch { }
                }
            }
            catch (Exception ex)
            {
                dtNV = null;
                txtTenNV.DataSource = null;
                MessageBox.Show("Load nhân viên lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadKhachHang()
        {
            try
            {
                dtKH = CustomerBUS.GetBindingTable();

                BindingSource bsMa = new BindingSource { DataSource = dtKH };
                BindingSource bsTen = new BindingSource { DataSource = dtKH };

                cbbMaKH.DisplayMember = dtKH.Columns.Contains("MaKH") ? "MaKH" : dtKH.Columns[0].ColumnName;
                cbbMaKH.ValueMember = dtKH.Columns.Contains("MaKH") ? "MaKH" : dtKH.Columns[0].ColumnName;
                cbbMaKH.DataSource = bsMa;

                cbbTenKH.DisplayMember = dtKH.Columns.Contains("TenKH") ? "TenKH" : dtKH.Columns[0].ColumnName;
                cbbTenKH.ValueMember = dtKH.Columns.Contains("MaKH") ? "MaKH" : dtKH.Columns[0].ColumnName;
                cbbTenKH.DataSource = bsTen;

            }
            catch (Exception ex)
            {
                dtKH = null;
                cbbMaKH.DataSource = null;
                cbbTenKH.DataSource = null;
                MessageBox.Show("Load khách hàng lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtTenNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (dtNV == null || txtTenNV.SelectedValue == null)
                    return;

                string maNV = txtTenNV.SelectedValue.ToString();
                DataRow[] rows = dtNV.Select("MaNV = '" + maNV.Replace("'", "''") + "'");
                if (rows.Length <= 0)
                    return;
            }
            catch
            {
            }
        }
        //combobox khách hàng 
        private void CbbKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncingKH) return; // tránh vòng lặp vô hạn
            try
            {
                _syncingKH = true;

                string maKH = null;

                // Xác định ai kích hoạt event
                if (sender == cbbMaKH && cbbMaKH.SelectedValue != null)
                {
                    maKH = cbbMaKH.SelectedValue.ToString();
                    // Sync sang cbbTenKH
                    cbbTenKH.SelectedValue = maKH;
                }
                else if (sender == cbbTenKH && cbbTenKH.SelectedValue != null)
                {
                    maKH = cbbTenKH.SelectedValue.ToString();
                    // Sync sang cbbMaKH
                    cbbMaKH.SelectedValue = maKH;
                }

                if (dtKH == null || string.IsNullOrWhiteSpace(maKH)) return;

                // Cập nhật điện thoại, địa chỉ
                DataRow[] rows = dtKH.Select("MaKH = '" + maKH.Replace("'", "''") + "'");
                if (rows.Length > 0)
                {
                    txtDienThoaiKH.Text = rows[0]["DienThoai"]?.ToString();
                    txtDiaChiKH.Text = rows[0]["DiaChi"]?.ToString();
                }
            }
            catch { }
            finally
            {
                _syncingKH = false;
            }
        }

        private void ClearDetailFields()
        {
            txtSoLuong.Clear();
            txtĐVT.Clear();
            txtDonGia.Clear();
            txtGiamGia.Clear();
            txtTienKhachTra.Clear();
            txtTongThanhTien.Clear();
            txtKhachCanTra.Clear();
            txtTienThua.Clear();
            txtCongNoConLai.Clear();
        }

        private void ClearForm()
        {
            InitNewHoaDon();
            ClearDetailFields();
            txtMaHD.Text = _currentHoaDon.MaHD;
            NgayLapHD.Value = _currentHoaDon.NgayLap;
        }

        private void CbbLoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindTenSPByLoai();
            FillSelectedProductInfo();
        }

        private void CbbTenSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillSelectedProductInfo();
        }

        private void FillSelectedProductInfo()
        {
            try
            {
                if (dtSP == null || cbbTenSP.SelectedValue == null)
                    return;

                string maSP = cbbTenSP.SelectedValue.ToString();
                DataRow[] rows = dtSP.Select("MaSP = '" + maSP.Replace("'", "''") + "'");
                if (rows.Length == 0)
                    return;

                if (dtSP.Columns.Contains("DonViTinh"))
                    txtĐVT.Text = rows[0]["DonViTinh"]?.ToString();
                else if (dtSP.Columns.Contains("DVT"))
                    txtĐVT.Text = rows[0]["DVT"]?.ToString();

                if (dtSP.Columns.Contains("GiaBan"))
                    txtDonGia.Text = rows[0]["GiaBan"]?.ToString();

                Recalc();
            }
            catch
            {
            }
        }

        private void Recalc()
        {
            decimal tienKhachTra = 0;
            decimal.TryParse(txtTienKhachTra.Text.Trim(), out tienKhachTra);

            decimal tong = 0;
            if (_currentHoaDon != null && _currentHoaDon.ChiTietHoaDons.Count > 0)
            {
                foreach (var ct in _currentHoaDon.ChiTietHoaDons)
                    tong += ct.ThanhTien;
            }
            else
            {
                decimal donGia = 0, soLuong = 0;
                decimal.TryParse(txtDonGia.Text.Trim(), out donGia);
                decimal.TryParse(txtSoLuong.Text.Trim(), out soLuong);
                tong = soLuong * donGia;
            }

            decimal giamGia = ParseDiscountAmount(tong);
            decimal canTra = Math.Max(0, tong - giamGia);

            txtTongThanhTien.Text = tong.ToString("0.##");
            txtKhachCanTra.Text = canTra.ToString("0.##");
            decimal tienThua = tienKhachTra - canTra;
            txtTienThua.Text = tienThua.ToString("0.##");
            txtCongNoConLai.Text = (tienThua < 0 ? Math.Abs(tienThua) : 0).ToString("0.##");
        }

        private decimal ParseDiscountAmount(decimal tongTien)
        {
            string raw = (txtGiamGia.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw) || tongTien <= 0)
                return 0;

            if (raw.EndsWith("%", StringComparison.Ordinal))
            {
                string p = raw.Substring(0, raw.Length - 1).Trim();
                if (decimal.TryParse(p, out decimal percent))
                {
                    if (percent < 0) percent = 0;
                    return tongTien * percent / 100m;
                }
                return 0;
            }

            if (!decimal.TryParse(raw, out decimal value))
                return 0;

            if (value < 0) value = 0;
            return value;
        }

        private void BtnThemVaoHD_Click(object sender, EventArgs e)
        {
            AddProductToInvoice();
        }

        private void AddProductToInvoice()
        {
            if (_currentHoaDon == null)
                InitNewHoaDon();

            if (cbbTenSP.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbbTenSP.Focus();
                return;
            }

            if (!int.TryParse(txtSoLuong.Text.Trim(), out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoLuong.Focus();
                return;
            }

            string maSP = cbbTenSP.SelectedValue.ToString();
            string tenSP = cbbTenSP.Text;
            decimal donGia = 0;
            decimal.TryParse(txtDonGia.Text.Trim(), out donGia);

            // ── Kiểm tra tồn kho ──────────────────────────────────────────
            int tonKho = WarehouseBUS.GetSoLuongTon(maSP);
            if (tonKho >= 0) // tonKho = -1 nghĩa là không xác định được → bỏ qua kiểm tra
            {
                // Tính tổng số lượng đã đưa vào hóa đơn hiện tại cho sản phẩm này
                ChiTietHoaDonDTO existed = _currentHoaDon.ChiTietHoaDons
                    .Find(x => string.Equals(x.MaSP, maSP, StringComparison.OrdinalIgnoreCase));
                int daCoTrongHD = existed?.SoLuong ?? 0;
                int tongYeuCau = daCoTrongHD + soLuong;

                if (tongYeuCau > tonKho)
                {
                    string msg = $"Không đủ hàng trong kho!\n\n" +
                                 $"  Tồn kho hiện tại : {tonKho:N0}\n" +
                                 $"  Đã có trong hóa đơn: {daCoTrongHD:N0}\n" +
                                 $"  Số lượng muốn thêm : {soLuong:N0}\n" +
                                 $"  Tổng cần           : {tongYeuCau:N0}\n\n" +
                                 $"Bạn chỉ có thể thêm tối đa {Math.Max(0, tonKho - daCoTrongHD):N0} sản phẩm này.";
                    MessageBox.Show(msg, "Không đủ tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSoLuong.Focus();
                    txtSoLuong.SelectAll();
                    return;
                }
            }
            // ─────────────────────────────────────────────────────────────

            ChiTietHoaDonDTO item = _currentHoaDon.ChiTietHoaDons
                .Find(x => string.Equals(x.MaSP, maSP, StringComparison.OrdinalIgnoreCase));
            if (item == null)
            {
                item = new ChiTietHoaDonDTO
                {
                    MaHD = _currentHoaDon.MaHD,
                    MaSP = maSP,
                    TenSP = tenSP,
                    SoLuong = soLuong,
                    DonGia = donGia
                };
                item.TinhThanhTien();
                _currentHoaDon.ChiTietHoaDons.Add(item);
            }
            else
            {
                item.SoLuong += soLuong;
                item.DonGia = donGia;
                item.TinhThanhTien();
            }

            _chiTietBindingSource.ResetBindings(false);
            datagvHĐ.Refresh();
            RecalcTotalInvoice();
            ClearDetailFields();
            FillSelectedProductInfo();
            txtSoLuong.Focus();
        }

        private void RecalcTotalInvoice()
        {
            // Do NOT call Recalc() here — just delegate entirely to Recalc() which now handles the full list
            Recalc();
        }

        private void ApplyDetailGridLayout()
        {
            DataGridViewUIHelper.ApplyReadOnlySingleSelect(datagvHĐ);
            DataGridViewUIHelper.ApplyStandardBrowseGridLayout(datagvHĐ);

            if (datagvHĐ.Columns.Contains("MaHD")) datagvHĐ.Columns["MaHD"].HeaderText = "Mã HD";
            if (datagvHĐ.Columns.Contains("MaSP")) datagvHĐ.Columns["MaSP"].HeaderText = "Mã SP";
            if (datagvHĐ.Columns.Contains("TenSP")) datagvHĐ.Columns["TenSP"].HeaderText = "Tên SP";
            if (datagvHĐ.Columns.Contains("SoLuong")) datagvHĐ.Columns["SoLuong"].HeaderText = "Số lượng";
            if (datagvHĐ.Columns.Contains("DonGia")) datagvHĐ.Columns["DonGia"].HeaderText = "Đơn giá";
            if (datagvHĐ.Columns.Contains("ThanhTien")) datagvHĐ.Columns["ThanhTien"].HeaderText = "Thành tiền";
        }

        private void LoadCurrentInvoiceToGrid()
        {
            if (_currentHoaDon == null)
                InitNewHoaDon();

            _chiTietBindingSource.DataSource = _currentHoaDon.ChiTietHoaDons;
            datagvHĐ.DataSource = _chiTietBindingSource;
            ApplyDetailGridLayout();
            RecalcTotalInvoice();
        }

        private void ThemHDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _isHistoryView = false;
            _historyGrid = null;
            ClearForm();
            SetState(true);
            LoadCurrentInvoiceToGrid();
            txtMaHD.Focus();
        }

        private void SuaHDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetState(true);
        }

        private void LuuHDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_currentHoaDon == null)
                InitNewHoaDon();

            string maHD = txtMaHD.Text.Trim();
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Vui lòng nhập mã hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaHD.Focus();
                return;
            }

            if (_currentHoaDon.ChiTietHoaDons.Count == 0)
            {
                MessageBox.Show("Hóa đơn phải có ít nhất 1 sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentHoaDon.MaHD = maHD;
            _currentHoaDon.NgayLap = NgayLapHD.Value;

            string maNVSave = txtTenNV.SelectedValue == null ? string.Empty : txtTenNV.SelectedValue.ToString();
            string maKHSave = cbbMaKH.SelectedValue == null ? string.Empty : cbbMaKH.SelectedValue.ToString();

            if (string.IsNullOrWhiteSpace(maNVSave) || string.IsNullOrWhiteSpace(maKHSave))
            {
                MessageBox.Show("Vui lòng chọn đầy đủ nhân viên và khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EnsureSchemaLoaded();

            DataTable dtChiTiet = new DataTable();
            dtChiTiet.Columns.Add("MaSP", typeof(string));
            dtChiTiet.Columns.Add("SoLuong", typeof(int));
            dtChiTiet.Columns.Add("DonGia", typeof(decimal));

            foreach (ChiTietHoaDonDTO ct in _currentHoaDon.ChiTietHoaDons)
            {
                ct.MaHD = maHD;
                ct.TinhThanhTien();

                DataRow r = dtChiTiet.NewRow();
                r["MaSP"] = ct.MaSP;
                r["SoLuong"] = ct.SoLuong;
                r["DonGia"] = ct.DonGia;
                dtChiTiet.Rows.Add(r);
            }

            Cursor oldCursor = this.Cursor;
            try
            {
                this.Cursor = Cursors.WaitCursor;
                SetState(false);

                decimal khachCanTraValue = 0m;
                decimal tienKhachTraValue = 0m;
                decimal.TryParse(txtKhachCanTra.Text.Trim(), out khachCanTraValue);
                decimal.TryParse(txtTienKhachTra.Text.Trim(), out tienKhachTraValue);

                HoaDonBUS.SaveInvoiceWithChiTiet(
                        _hoaDonCtx,
                        maHD,
                        NgayLapHD.Value,
                        maNVSave,
                        maKHSave,
                        txtGiamGia.Text.Trim(),
                        khachCanTraValue,
                        tienKhachTraValue,
                        dtChiTiet);
            }
            finally
            {
                this.Cursor = oldCursor;
            }

            decimal tienThua = 0;
            decimal.TryParse(txtTienThua.Text.Trim(), out tienThua);

            _lastSavedHoaDon = new HoaDonDTO
            {
                MaHD = _currentHoaDon.MaHD,
                NgayLap = _currentHoaDon.NgayLap,
                ChiTietHoaDons = new List<ChiTietHoaDonDTO>()
            };
            foreach (ChiTietHoaDonDTO ct in _currentHoaDon.ChiTietHoaDons)
            {
                _lastSavedHoaDon.ChiTietHoaDons.Add(new ChiTietHoaDonDTO
                {
                    MaHD = ct.MaHD,
                    MaSP = ct.MaSP,
                    TenSP = ct.TenSP,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia,
                    ThanhTien = ct.ThanhTien
                });
            }

            // Đã bỏ logic tự động tạo phiếu thu nợ.

            MessageBox.Show("Đã lưu hóa đơn vào CSDL thành công." + (tienThua < 0 ? "\nĐã tự động ghi nhận phiếu thu nợ khách hàng." : ""), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
            LoadCurrentInvoiceToGrid();
            SetState(true);
        }

        private void XoaHDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string maHD = txtMaHD.Text.Trim();

            if (_isHistoryView && datagvHĐ.CurrentRow != null && datagvHĐ.CurrentRow.Cells["MaHD"]?.Value != null)
                maHD = datagvHĐ.CurrentRow.Cells["MaHD"].Value.ToString().Trim();

            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Không xác định được mã hóa đơn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                EnsureSchemaLoaded();
                HoaDonBUS.DeleteInvoice(_hoaDonCtx, maHD);

                DataTable dtCheck = HoaDonBUS.GetHoaDonHistoryOrdered();
                bool stillExists = false;
                if (dtCheck != null)
                {
                    foreach (DataRow r in dtCheck.Rows)
                    {
                        string id = r.Table.Columns.Contains("MaHD") ? (r["MaHD"]?.ToString() ?? string.Empty) : string.Empty;
                        if (string.Equals(id, maHD, StringComparison.OrdinalIgnoreCase))
                        {
                            stillExists = true;
                            break;
                        }
                    }
                }

                if (stillExists)
                {
                    MessageBox.Show("Không thể xóa hóa đơn khỏi CSDL. Có thể hóa đơn đang bị ràng buộc dữ liệu liên quan.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_isHistoryView)
                    ShowInvoiceHistoryOnGrid();
                else
                {
                    ClearForm();
                    LoadCurrentInvoiceToGrid();
                }

                MessageBox.Show("Đã xóa hóa đơn khỏi CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xóa hóa đơn thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LichSuHDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            if (_isHandlingHistoryClick || (now - _lastHistoryClickAt).TotalMilliseconds < 500)
                return;

            _lastHistoryClickAt = now;
            _isHandlingHistoryClick = true;
            try
            {
                ShowInvoiceHistoryOnGrid();
            }
            finally
            {
                _isHandlingHistoryClick = false;
            }
        }

        private void ShowInvoiceHistoryOnGrid()
        {
            EnsureSchemaLoaded();

            DataTable dtHeader = HoaDonBUS.GetHoaDonHistoryOrdered();
            if (dtHeader == null || dtHeader.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có hóa đơn nào trong CSDL.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable table = new DataTable();
            table.Columns.Add("MaHD", typeof(string));
            table.Columns.Add("NgayLap", typeof(string));
            table.Columns.Add("MaSP", typeof(string));
            table.Columns.Add("TenSP", typeof(string));
            table.Columns.Add("SoLuong", typeof(int));
            table.Columns.Add("DonGia", typeof(decimal));
            table.Columns.Add("ThanhTien", typeof(decimal));

            foreach (DataRow hd in dtHeader.Rows)
            {
                string maHD = hd.Table.Columns.Contains("MaHD") ? (hd["MaHD"]?.ToString() ?? "") : "";
                if (string.IsNullOrWhiteSpace(maHD))
                    continue;

                string ngayLapText = string.Empty;
                if (hd.Table.Columns.Contains("NgayLap") && hd["NgayLap"] != DBNull.Value && DateTime.TryParse(hd["NgayLap"].ToString(), out DateTime d))
                    ngayLapText = d.ToString("dd/MM/yyyy");

                DataTable dtCT = HoaDonBUS.GetChiTietByMaHD(_hoaDonCtx, maHD);
                if (dtCT == null || dtCT.Rows.Count == 0)
                {
                    DataRow empty = table.NewRow();
                    empty["MaHD"] = maHD;
                    empty["NgayLap"] = ngayLapText;
                    table.Rows.Add(empty);
                    continue;
                }

                foreach (DataRow ct in dtCT.Rows)
                {
                    DataRow row = table.NewRow();
                    row["MaHD"] = maHD;
                    row["NgayLap"] = ngayLapText;
                    row["MaSP"] = ct.Table.Columns.Contains("MaSP") ? (ct["MaSP"]?.ToString() ?? "") : "";
                    row["TenSP"] = ct.Table.Columns.Contains("TenSP") ? (ct["TenSP"]?.ToString() ?? "") : string.Empty;

                    int soLuong = 0;
                    if (ct.Table.Columns.Contains("SoLuong") && ct["SoLuong"] != DBNull.Value)
                        soLuong = Convert.ToInt32(ct["SoLuong"]);
                    else if (ct.Table.Columns.Contains("SL") && ct["SL"] != DBNull.Value)
                        soLuong = Convert.ToInt32(ct["SL"]);
                    else if (ct.Table.Columns.Contains("SoLuongBan") && ct["SoLuongBan"] != DBNull.Value)
                        soLuong = Convert.ToInt32(ct["SoLuongBan"]);
                    row["SoLuong"] = soLuong;

                    decimal donGia = 0m;
                    if (ct.Table.Columns.Contains("DonGia") && ct["DonGia"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["DonGia"]);
                    else if (ct.Table.Columns.Contains("DonGiaBan") && ct["DonGiaBan"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["DonGiaBan"]);
                    else if (ct.Table.Columns.Contains("GiaBan") && ct["GiaBan"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["GiaBan"]);
                    else if (ct.Table.Columns.Contains("DonGiaSP") && ct["DonGiaSP"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["DonGiaSP"]);
                    else if (ct.Table.Columns.Contains("GiaBanSanPham") && ct["GiaBanSanPham"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["GiaBanSanPham"]);
                    row["DonGia"] = donGia;

                    decimal thanhTien = 0m;
                    if (ct.Table.Columns.Contains("ThanhTien") && ct["ThanhTien"] != DBNull.Value)
                        thanhTien = Convert.ToDecimal(ct["ThanhTien"]);
                    else if (ct.Table.Columns.Contains("ThanhTienSP") && ct["ThanhTienSP"] != DBNull.Value)
                        thanhTien = Convert.ToDecimal(ct["ThanhTienSP"]);
                    else
                        thanhTien = soLuong * donGia;
                    row["ThanhTien"] = thanhTien;
                    table.Rows.Add(row);
                }
            }

            _historyGrid = table;
            _isHistoryView = true;
            _chiTietBindingSource.DataSource = _historyGrid;
            datagvHĐ.AutoGenerateColumns = true;
            datagvHĐ.DataSource = _chiTietBindingSource;
            ApplyDetailGridLayout();
            if (datagvHĐ.Columns.Contains("NgayLap")) datagvHĐ.Columns["NgayLap"].HeaderText = "Ngày lập";

            SetState(false);
        }

        private void LịchSửHĐToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LichSuHDToolStripMenuItem_Click(sender, e);
        }

        private void ThoatToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InHDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            HoaDonDTO target = null;

            if (_isHistoryView)
            {
                if (datagvHĐ.CurrentRow == null || datagvHĐ.CurrentRow.Cells["MaHD"]?.Value == null)
                {
                    MessageBox.Show("Vui lòng chọn một dòng hóa đơn trong lịch sử để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maHD = datagvHĐ.CurrentRow.Cells["MaHD"].Value.ToString();
                if (string.IsNullOrWhiteSpace(maHD))
                {
                    MessageBox.Show("Không xác định được mã hóa đơn để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                EnsureSchemaLoaded();
                DataTable dtCT = HoaDonBUS.GetChiTietByMaHD(_hoaDonCtx, maHD);
                if (dtCT == null || dtCT.Rows.Count == 0)
                {
                    MessageBox.Show("Hóa đơn này không có chi tiết để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                target = new HoaDonDTO
                {
                    MaHD = maHD,
                    NgayLap = DateTime.Now,
                    ChiTietHoaDons = new List<ChiTietHoaDonDTO>()
                };

                foreach (DataRow ct in dtCT.Rows)
                {
                    int soLuong = 0;
                    if (ct.Table.Columns.Contains("SoLuong") && ct["SoLuong"] != DBNull.Value)
                        soLuong = Convert.ToInt32(ct["SoLuong"]);
                    else if (ct.Table.Columns.Contains("SL") && ct["SL"] != DBNull.Value)
                        soLuong = Convert.ToInt32(ct["SL"]);
                    else if (ct.Table.Columns.Contains("SoLuongBan") && ct["SoLuongBan"] != DBNull.Value)
                        soLuong = Convert.ToInt32(ct["SoLuongBan"]);

                    decimal donGia = 0m;
                    if (ct.Table.Columns.Contains("DonGia") && ct["DonGia"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["DonGia"]);
                    else if (ct.Table.Columns.Contains("DonGiaBan") && ct["DonGiaBan"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["DonGiaBan"]);
                    else if (ct.Table.Columns.Contains("GiaBan") && ct["GiaBan"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["GiaBan"]);
                    else if (ct.Table.Columns.Contains("DonGiaSP") && ct["DonGiaSP"] != DBNull.Value)
                        donGia = Convert.ToDecimal(ct["DonGiaSP"]);

                    decimal thanhTien = 0m;
                    if (ct.Table.Columns.Contains("ThanhTien") && ct["ThanhTien"] != DBNull.Value)
                        thanhTien = Convert.ToDecimal(ct["ThanhTien"]);
                    else if (ct.Table.Columns.Contains("ThanhTienSP") && ct["ThanhTienSP"] != DBNull.Value)
                        thanhTien = Convert.ToDecimal(ct["ThanhTienSP"]);
                    else
                        thanhTien = soLuong * donGia;

                    target.ChiTietHoaDons.Add(new ChiTietHoaDonDTO
                    {
                        MaHD = maHD,
                        MaSP = ct.Table.Columns.Contains("MaSP") ? (ct["MaSP"]?.ToString() ?? "") : "",
                        TenSP = ct.Table.Columns.Contains("TenSP") ? (ct["TenSP"]?.ToString() ?? "") : "",
                        SoLuong = soLuong,
                        DonGia = donGia,
                        ThanhTien = thanhTien
                    });
                }
            }
            else
            {
                target = (_currentHoaDon != null && _currentHoaDon.ChiTietHoaDons != null && _currentHoaDon.ChiTietHoaDons.Count > 0)
                    ? _currentHoaDon
                    : _lastSavedHoaDon;
            }

            if (target == null || target.ChiTietHoaDons == null || target.ChiTietHoaDons.Count == 0)
            {
                MessageBox.Show("Không có hóa đơn để in.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentHoaDon = target;

            PrintDocument doc = new PrintDocument();
            doc.DocumentName = "HoaDon_" + _currentHoaDon.MaHD;
            doc.PrintPage += PrintDoc_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 1000;
                preview.Height = 800;
                preview.ShowDialog(this);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            int x = 40;
            int y = 30;
            int pageW = Math.Max(1, (int)e.PageBounds.Width - 80);

            Font fTitle = new Font("Arial", 14, FontStyle.Bold);
            Font fBold = new Font("Arial", 10, FontStyle.Bold);
            Font fNormal = new Font("Arial", 9);
            Font fSmall = new Font("Arial", 8);

            Color colorHeader = Color.FromArgb(41, 128, 185);
            Brush brWhite = Brushes.White;
            Brush brBlack = Brushes.Black;
            Brush brHeader = new SolidBrush(colorHeader);
            Brush brAlt = new SolidBrush(Color.FromArgb(235, 245, 251));
            Pen penLine = new Pen(Color.FromArgb(189, 195, 199));

            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (Font fCompany = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold))
            {
                g.DrawString("HỆ THỐNG QUẢN LÝ VẬT TƯ NÔNG NGHIỆP", fCompany, brBlack, new PointF(x, y));
            }
            y += 22;
            g.DrawString("HÓA ĐƠN BÁN HÀNG", fTitle, brHeader, new PointF(x, y));
            y += 28;
            g.DrawLine(new Pen(colorHeader, 2), x, y, x + pageW, y);
            y += 12;

            string maHD = _currentHoaDon?.MaHD ?? txtMaHD.Text.Trim();
            string ngayLap = (_currentHoaDon != null ? _currentHoaDon.NgayLap : NgayLapHD.Value).ToString("dd/MM/yyyy");
            string tenKH = cbbTenKH.Text;
            string tenNV = txtTenNV.Text;

            g.DrawString("Mã hóa đơn : " + maHD, fNormal, brBlack, x, y);
            g.DrawString("Ngày lập  : " + ngayLap, fNormal, brBlack, x + Math.Min(320, pageW / 2), y);
            y += 18;
            g.DrawString("Nhân viên : " + tenNV, fNormal, brBlack, x, y);
            g.DrawString("Khách hàng: " + tenKH, fNormal, brBlack, x + Math.Min(320, pageW / 2), y);
            y += 18;
            g.DrawLine(penLine, x, y, x + pageW, y);
            y += 10;

            int[] colW = { 35, 90, 220, 70, 95, 110 };
            string[] hdrs = { "STT", "Mã SP", "Tên SP", "Số lượng", "Đơn giá", "Thành tiền" };

            g.FillRectangle(brHeader, x, y, pageW, 22);
            int cx = x;
            for (int i = 0; i < hdrs.Length; i++)
            {
                g.DrawString(hdrs[i], fBold, brWhite, cx + 3, y + 4);
                cx += colW[i];
            }
            y += 24;

            decimal grandTotal = 0;
            int stt = 1;
            foreach (ChiTietHoaDonDTO ct in _currentHoaDon.ChiTietHoaDons)
            {
                if (stt % 2 == 0) g.FillRectangle(brAlt, x, y, pageW, 20);

                decimal thanhTien = ct.ThanhTien;
                grandTotal += thanhTien;

                string[] cells = {
                    stt.ToString(),
                    ct.MaSP,
                    ct.TenSP,
                    ct.SoLuong.ToString("N0"),
                    ct.DonGia.ToString("N0"),
                    thanhTien.ToString("N0")
                };

                cx = x;
                for (int i = 0; i < cells.Length; i++)
                {
                    g.DrawString(cells[i], fSmall, brBlack, cx + 3, y + 3);
                    cx += colW[i];
                }
                g.DrawLine(penLine, x, y + 20, x + pageW, y + 20);
                y += 21;
                stt++;
            }

            y += 8;
            g.DrawLine(new Pen(colorHeader, 1.5f), x, y, x + pageW, y);
            y += 8;

            decimal giamGia = ParseDiscountAmount(grandTotal);
            decimal khachCanTra = grandTotal - giamGia;
            if (khachCanTra < 0) khachCanTra = 0;

            g.DrawString($"Tổng cộng: {grandTotal:N0} VNĐ", fBold, brHeader, x + pageW - 260, y);
            y += 18;
            g.DrawString($"Giảm giá: {giamGia:N0} VNĐ", fNormal, brBlack, x + pageW - 260, y);
            y += 18;
            g.DrawString($"Khách cần trả: {khachCanTra:N0} VNĐ", fBold, brBlack, x + pageW - 260, y);

            y += 32;
            g.DrawString("Người bán", fBold, brBlack, x + 90, y);
            g.DrawString("Khách hàng", fBold, brBlack, x + pageW - 170, y);
            y += 14;
            g.DrawString("(Ký, ghi rõ họ tên)", fSmall, brBlack, x + 60, y);
            g.DrawString("(Ký, ghi rõ họ tên)", fSmall, brBlack, x + pageW - 210, y);
            y += 50;
            g.DrawString("In lúc: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), fSmall, brBlack, x, y);

            e.HasMorePages = false;
        }

        private void DatagvHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvHĐ.CurrentRow == null)
                return;

            DataGridViewRow row = datagvHĐ.CurrentRow;
            if (row.Cells["MaSP"]?.Value != null)
            {
                try { cbbTenSP.SelectedValue = row.Cells["MaSP"].Value.ToString(); } catch { }
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void label14_Click(object sender, EventArgs e) { }
        private void lichSửHóaĐơnToolStripMenuItem_Click(object sender, EventArgs e) { LichSuHDToolStripMenuItem_Click(sender, e); }
        private void datagvHĐ_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void cbbMaKH_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}