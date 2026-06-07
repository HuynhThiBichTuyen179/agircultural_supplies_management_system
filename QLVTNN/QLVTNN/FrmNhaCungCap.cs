using QLVTNN.BUS;
using QLVTNN.Data.Entities;
using QLVTNN.DTO;
using QLVTNN.GUI;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVTNN
{
    public partial class FrmNhaCungCap : Form
    {
        private bool isAdding = false;

        public FrmNhaCungCap()
        {
            InitializeComponent();

            this.Load += FrmNhaCungCap_Load;
            datagvNCC.CellClick += DatagvNCC_CellClick;

            btTimNCC.Click += BtTimNCC_Click;
        }

        private void FrmNhaCungCap_Load(object sender, EventArgs e)
        {
            LoadData();
            SetControlsState(false);
        }

        private void LoadData(string keyword = null)
        {
            try
            {
                var list = SupplierBUS.GetList(keyword);

                DataGridViewUIHelper.BindReadOnlyBrowse(datagvNCC, list);
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNCC, "MaNCC", "Mã NCC");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNCC, "TenNCC", "Tên NCC");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNCC, "DienThoai", "Điện thoại");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNCC, "DiaChi", "Địa chỉ");

                label6.Text = DataGridViewUIHelper.FormatListCaption("Danh sách nhà cung cấp", list.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách nhà cung cấp: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlsState(bool isEditing)
        {
            EntityCrudUIHelper.ApplyMaTenPhoneAddressCrudState(isEditing, isAdding,
                txtMaNCC, txtTenNCC, txtSDTNCC, txtDiaChiNCC,
                btThemNCC, btSuaNCC, btXoaNCC, btLuuNCC, btHuyNCC, datagvNCC);
        }
        private void DatagvNCC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvNCC.CurrentRow == null)
                return;

            EntityCrudUIHelper.PopulateMaTenPhoneAddressFromGridRow(datagvNCC, datagvNCC.CurrentRow,
                "MaNCC", "TenNCC", txtMaNCC, txtTenNCC, txtSDTNCC, txtDiaChiNCC);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btHuyKH_Click(object sender, EventArgs e)
        {
            SetControlsState(false);
            LoadData();
        }

        private void btXoaKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNCC = txtMaNCC.Text.Trim();

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!SupplierBUS.TryDelete(maNCC, out string err))
                {
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                EntityCrudUIHelper.ClearMaTenPhoneAddress(txtMaNCC, txtTenNCC, txtSDTNCC, txtDiaChiNCC);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa nhà cung cấp này. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btSuaKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAdding = false;
            SetControlsState(true);
            txtTenNCC.Focus();
        }

        private void btLuuKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaNCC.Text) || string.IsNullOrWhiteSpace(txtTenNCC.Text))
            {
                MessageBox.Show("Mã NCC và Tên NCC không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!OptionalNumericInputHelper.TryValidateOptionalDigitsOnly(txtSDTNCC,
                    "Số điện thoại không hợp lệ (chỉ được nhập số).", "Thông báo"))
                return;

            try
            {
                var dto = new NhaCungCap
                {
                    MaNCC = txtMaNCC.Text.Trim(),
                    TenNCC = txtTenNCC.Text.Trim(),
                    DienThoai = txtSDTNCC.Text.Trim(),
                    DiaChi = txtDiaChiNCC.Text.Trim()
                };

                if (!SupplierBUS.TrySave(dto, isAdding, out string err))
                {
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(isAdding ? "Thêm mới thành công!" : "Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
                SetControlsState(false);
            }
            catch (SqlException ex)
            {
                if (ex.Message != null && ex.Message.IndexOf("would be truncated", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    MessageBox.Show("Không thể lưu vì Mã NCC hoặc dữ liệu nhập quá dài so với cấu trúc CSDL. Vui lòng nhập ngắn lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btThemKH_Click(object sender, EventArgs e)
        {
            isAdding = true;
            SetControlsState(true);

            EntityCrudUIHelper.ClearMaTenPhoneAddress(txtMaNCC, txtTenNCC, txtSDTNCC, txtDiaChiNCC);
            txtMaNCC.Focus();
        }

        private void btThoatKH_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSDTKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDiaChiKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void datagvKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void BtTimNCC_Click(object sender, EventArgs e)
        {
            LoadData(txtTimNCC.Text);
        }
    }
}
