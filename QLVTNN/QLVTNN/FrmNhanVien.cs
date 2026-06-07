using System;
using System.Data;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmNhanVien : Form
    {
        private bool isAdding = false;

        public FrmNhanVien()
        {
            InitializeComponent();
            this.Load += FrmNhanVien_Load;

            btThemNV.Click += BtThemNV_Click;
            btSuaNV.Click += BtSuaNV_Click;
            btXoaNV.Click += BtXoaNV_Click;
            btLuuNV.Click += BtLuuNV_Click;
            btHuyNV.Click += BtHuyNV_Click;
            btThoatKH.Click += BtThoatKH_Click;

            datagvNV.CellClick += DatagvNV_CellClick;
        }

        private void FrmNhanVien_Load(object sender, EventArgs e)
        {
            LoadData();
            SetControlsState(false);
        }

        private void LoadData()
        {
            try
            {
                var list = EmployeeBUS.GetList();

                DataGridViewUIHelper.BindReadOnlyBrowse(datagvNV, list);
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNV, "MaNV", "Mã NV");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNV, "TenNV", "Tên Nhân Viên");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNV, "DienThoai", "Điện Thoại");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvNV, "DiaChi", "Địa Chỉ");

                label6.Text = DataGridViewUIHelper.FormatListCaption("Danh sách nhân viên", list.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách nhân viên: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlsState(bool isEditing)
        {
            EntityCrudUIHelper.ApplyMaTenPhoneAddressCrudState(isEditing, isAdding,
                txtMaNV, txtTenNV, txtSDTNV, txtDiaChiNV,
                btThemNV, btSuaNV, btXoaNV, btLuuNV, btHuyNV, datagvNV);
        }

        private void DatagvNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvNV.CurrentRow == null)
                return;

            EntityCrudUIHelper.PopulateMaTenPhoneAddressFromGridRow(datagvNV, datagvNV.CurrentRow,
                "MaNV", "TenNV", txtMaNV, txtTenNV, txtSDTNV, txtDiaChiNV);
        }

        private void BtThemNV_Click(object sender, EventArgs e)
        {
            isAdding = true;
            SetControlsState(true);
            EntityCrudUIHelper.ClearMaTenPhoneAddress(txtMaNV, txtTenNV, txtSDTNV, txtDiaChiNV);
            txtMaNV.Focus();
        }

        private void BtSuaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isAdding = false;
            SetControlsState(true);
            txtTenNV.Focus();
        }

        private void BtXoaNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrEmpty(Session.MaNV) && string.Equals(txtMaNV.Text.Trim(), Session.MaNV, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể xóa nhân viên đang đăng nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    string maNV = txtMaNV.Text.Trim();

                    DataTable dtTK = EmployeeBUS.GetTaiKhoanByMaNV(maNV);

                    if (dtTK.Rows.Count > 0)
                    {
                        DialogResult dr = MessageBox.Show(
                            $"Nhân viên '{maNV}' đang có {dtTK.Rows.Count} tài khoản liên quan.\n" +
                            "Bạn có muốn xóa luôn các tài khoản này để tiếp tục xóa nhân viên không?",
                            "Cảnh báo khóa ngoại",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (dr != DialogResult.Yes)
                            return;
                    }

                    EmployeeBUS.DeleteNhanVienAndTaiKhoan(maNV);

                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    EntityCrudUIHelper.ClearMaTenPhoneAddress(txtMaNV, txtTenNV, txtSDTNV, txtDiaChiNV);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa nhân viên này vì đã có dữ liệu liên quan. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtLuuNV_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaNV.Text) || string.IsNullOrEmpty(txtTenNV.Text))
            {
                MessageBox.Show("Mã và Tên nhân viên không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!EmployeeBUS.TrySave(txtMaNV.Text.Trim(), txtTenNV.Text.Trim(), txtSDTNV.Text.Trim(), txtDiaChiNV.Text.Trim(), isAdding, out string err))
                {
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(isAdding ? "Thêm mới thành công!" : "Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
                SetControlsState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtHuyNV_Click(object sender, EventArgs e)
        {
            SetControlsState(false);
            if (datagvNV.CurrentRow != null)
            {
                EntityCrudUIHelper.PopulateMaTenPhoneAddressFromGridRow(datagvNV, datagvNV.CurrentRow,
                    "MaNV", "TenNV", txtMaNV, txtTenNV, txtSDTNV, txtDiaChiNV);
            }
        }

        private void BtThoatKH_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void datagvNV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btThemNV_Click_1(object sender, EventArgs e)
        {

        }
    }
}
