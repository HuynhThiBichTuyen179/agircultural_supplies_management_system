using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DTO;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmQuanLySP : Form
    {
        private bool isAdding = false;
        private DataTable sanPhamSchema;

        public FrmQuanLySP()
        {
            InitializeComponent();
            // Load event đã được gán trong Designer
            datagvSP.CellClick += DatagvSP_CellClick;
            btThemSP.Click += BtThemSP_Click;
            btSuaSP.Click += BtSuaSP_Click;
            btXoaSP.Click += BtXoaSP_Click;
            btLuuSP.Click += BtLuuSP_Click;
            btHuySP.Click += BtHuySP_Click;
            btThoatSP.Click += BtThoatSP_Click;
            btTimSP.Click += BtTimSP_Click;
        }

        private void frmQuanLySP_Load_1(object sender, EventArgs e)
        {
            EnsureSchemaLoaded();
            LoadData();
            LoadLoaiSanPhamToCombo();

            var dtNCC = LoadSupplierLookup();
            if (dtNCC != null)
            {
                txtNCC.DisplayMember = dtNCC.Columns.Contains("TenNCC") ? "TenNCC" : dtNCC.Columns[0].ColumnName;
                txtNCC.ValueMember = dtNCC.Columns.Contains("MaNCC") ? "MaNCC" : dtNCC.Columns[0].ColumnName;
                txtNCC.DataSource = dtNCC;
                txtNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            }

            cbbLoaiSP.SelectedIndexChanged += (s, ev) =>
            {
                if (isAdding && !string.IsNullOrWhiteSpace(cbbLoaiSP.Text))
                {
                    string autoMa = BuildMaSPByLoai(cbbLoaiSP.Text);
                    if (!string.IsNullOrWhiteSpace(autoMa))
                        txtMaSP.Text = autoMa;
                }
            };

            txtMaSP.ReadOnly = true;
            txtNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            SetControlsState(false);
        }

        private void EnsureSchemaLoaded()
        {
            if (sanPhamSchema != null) return;
            sanPhamSchema = ProductBUS.GetSchemaTop0();
        }

        private DataTable LoadSupplierLookup()
        {
            try { return SupplierBUS.GetBindingTable(); }
            catch { return null; }
        }

        private void LoadLoaiSanPhamToCombo()
        {
            try
            {
                string displayMember, valueMember;
                DataTable dt = ProductBUS.LoadLoaiSanPhamForCombo(out displayMember, out valueMember);
                cbbLoaiSP.DisplayMember = displayMember;
                cbbLoaiSP.ValueMember = valueMember;
                cbbLoaiSP.DataSource = dt;
            }
            catch { cbbLoaiSP.DataSource = null; }
        }

        private string BuildMaSPByLoai(string loaiSP)
        {
            if (string.IsNullOrWhiteSpace(loaiSP)) return null;
            string prefixCode = null;
            string normalized = loaiSP.Trim().ToLowerInvariant();
            if (normalized.Contains("bảo hộ") || normalized.Contains("bao ho")) prefixCode = "BH";
            else if (normalized.Contains("công cụ") || normalized.Contains("cong cu")) prefixCode = "CC";
            else if (normalized.Contains("điện nước") || normalized.Contains("dien nuoc")) prefixCode = "DN";
            else if (normalized.Contains("hạt giống") || normalized.Contains("hat giong")) prefixCode = "HG";
            else if (normalized.Contains("hệ thống tưới") || normalized.Contains("he thong tuoi")) prefixCode = "HT";
            else if (normalized.Contains("máy móc") || normalized.Contains("may moc")) prefixCode = "MM";
            else if (normalized.Contains("phân bón") || normalized.Contains("phan bon")) prefixCode = "PB";
            else if (normalized.Contains("vật dụng") || normalized.Contains("vat dung")) prefixCode = "VD";
            else if (normalized.Contains("thuốc") || normalized.Contains("thuoc")) prefixCode = "XR";

            if (string.IsNullOrWhiteSpace(prefixCode))
            {
                string key = new string(loaiSP.ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
                if (!string.IsNullOrWhiteSpace(key)) prefixCode = key.Length >= 2 ? key.Substring(0, 2) : key.PadRight(2, 'X');
            }

            if (string.IsNullOrWhiteSpace(prefixCode)) return null;
            string prefix = "SP_" + prefixCode;
            int max = 0;
            foreach (DataGridViewRow row in datagvSP.Rows)
            {
                string ma = row.Cells["MaSP"]?.Value?.ToString();
                if (string.IsNullOrWhiteSpace(ma) || !ma.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
                string suffix = ma.Substring(prefix.Length);
                if (int.TryParse(suffix, out int n) && n > max) max = n;
            }
            return prefix + (max + 1).ToString("D2");
        }

        private void LoadData(string keywordTen = null, string keywordMa = null, string keywordMoTa = null)
        {
            try
            {
                EnsureSchemaLoaded();
                var list = ProductBUS.Search(sanPhamSchema, keywordTen, keywordMa, keywordMoTa);
                DataGridViewUIHelper.BindReadOnlyBrowse(datagvSP, list);
                ConfigureProductGrid();
                ApplyPriceFormat();
                label14.Text = DataGridViewUIHelper.FormatListCaption("Danh sách sản phẩm", list.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureProductGrid()
        {
            if (datagvSP == null || datagvSP.Columns.Count == 0) return;

            if (datagvSP.Columns.Contains("MoTa"))
            {
                datagvSP.Columns["MoTa"].HeaderText = "Mô tả";
                datagvSP.Columns["MoTa"].FillWeight = 220;
                datagvSP.Columns["MoTa"].DisplayIndex = datagvSP.Columns.Count - 1;
                datagvSP.Columns["MoTa"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            if (datagvSP.Columns.Contains("TenSP")) datagvSP.Columns["TenSP"].FillWeight = 170;
            if (datagvSP.Columns.Contains("MaSP")) datagvSP.Columns["MaSP"].FillWeight = 90;
            if (datagvSP.Columns.Contains("LoaiSP")) datagvSP.Columns["LoaiSP"].FillWeight = 110;

            datagvSP.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void ApplyPriceFormat()
        {
            if (datagvSP == null) return;
            ApplyPriceFormatForColumn("GiaNhap");
            ApplyPriceFormatForColumn("GiaBan");
        }

        private void ApplyPriceFormatForColumn(string columnName)
        {
            if (string.IsNullOrWhiteSpace(columnName) || !datagvSP.Columns.Contains(columnName)) return;
            datagvSP.Columns[columnName].DefaultCellStyle.Format = "0.##";
        }

        private void SetControlsState(bool isEditing)
        {
            ProductUIHelper.SetControlsState(isEditing, isAdding,
                txtMaSP, txtTenSP, cbbLoaiSP, txtNCC, dateTimeHSD, richTextBox1,
                textBox4, textBox2, textBox3, textBox1,
                btThemSP, btSuaSP, btXoaSP, btLuuSP, btHuySP, datagvSP);
        }

        private void DatagvSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvSP.CurrentRow == null) return;
            ProductUIHelper.PopulateControlsFromGrid(datagvSP.CurrentRow,
                txtMaSP, txtTenSP, txtNCC, textBox3, textBox4, textBox2, textBox1,
                richTextBox1, cbbLoaiSP, dateTimeHSD);
        }

        private void BtThemSP_Click(object sender, EventArgs e)
        {
            isAdding = true;
            SetControlsState(true);
            ProductUIHelper.ClearControls(txtMaSP, txtTenSP, txtNCC, textBox3, textBox4, textBox2, textBox1, richTextBox1, cbbLoaiSP, dateTimeHSD);
            txtNCC.Enabled = true;
            txtNCC.DropDownStyle = ComboBoxStyle.DropDownList;
            cbbLoaiSP.Enabled = true;
            txtMaSP.ReadOnly = true;
            txtMaSP.Focus();
        }

        private void BtSuaSP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn vật tư cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isAdding = false;
            SetControlsState(true);
            txtTenSP.Focus();
        }

        private void BtHuySP_Click(object sender, EventArgs e)
        {
            SetControlsState(false);
            if (datagvSP.CurrentRow != null)
                ProductUIHelper.PopulateControlsFromGrid(datagvSP.CurrentRow, txtMaSP, txtTenSP, txtNCC, textBox3, textBox4, textBox2, textBox1, richTextBox1, cbbLoaiSP, dateTimeHSD);
            else
                ProductUIHelper.ClearControls(txtMaSP, txtTenSP, txtNCC, textBox3, textBox4, textBox2, textBox1, richTextBox1, cbbLoaiSP, dateTimeHSD);
        }

        private void BtThoatSP_Click(object sender, EventArgs e) => Close();

        private void BtLuuSP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenSP.Text))
            {
                MessageBox.Show("Tên SP không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbbLoaiSP.SelectedValue == null && string.IsNullOrWhiteSpace(cbbLoaiSP.Text))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtNCC.SelectedValue == null && string.IsNullOrWhiteSpace(txtNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                EnsureSchemaLoaded();
                string loaiSP = cbbLoaiSP.Text.Trim();
                if (isAdding)
                {
                    string autoMa = BuildMaSPByLoai(loaiSP);
                    if (!string.IsNullOrWhiteSpace(autoMa)) txtMaSP.Text = autoMa;
                }

                var input = ProductUIHelper.GetProductSaveInputFromControls(isAdding,
                    txtMaSP, txtTenSP, txtNCC, textBox3, textBox4, textBox2, textBox1,
                    richTextBox1, cbbLoaiSP, dateTimeHSD);

                if (string.IsNullOrWhiteSpace(input.MaSP)) throw new Exception("Không sinh được mã sản phẩm.");
                if (string.IsNullOrWhiteSpace(input.MaNCC)) throw new Exception("Vui lòng chọn nhà cung cấp.");

                ProductBUS.SaveProduct(sanPhamSchema, input);
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                SetControlsState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu vật tư: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtXoaSP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaSP.Text))
            {
                MessageBox.Show("Vui lòng chọn vật tư cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string maSP = txtMaSP.Text.Trim();
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa vật tư này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!ProductBUS.CanDeleteProduct(maSP, out string err))
                {
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                ProductBUS.DeleteProduct(maSP);
                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ProductUIHelper.ClearControls(txtMaSP, txtTenSP, txtNCC, textBox3, textBox4, textBox2, textBox1, richTextBox1, cbbLoaiSP, dateTimeHSD);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa vật tư này. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtTimSP_Click(object sender, EventArgs e) => LoadData(txtTimTenSP.Text, txtTimMaSP.Text);
    }
}