using System;
using System.Data;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DTO;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmQuanLyTaiKhoan : Form
    {
        private bool isAdding = false;

        public FrmQuanLyTaiKhoan()
        {
            InitializeComponent();
            this.Load += FrmQuanLyTaiKhoan_Load;

            btThemTK.Click += BtThemTK_Click;
            btSuaTK.Click += BtSuaTK_Click;
            btXoaTK.Click += BtXoaTK_Click;
            btLuuTK.Click += BtLuuTK_Click;
            btHuyTK.Click += BtHuyTK_Click;
            btThoatTK.Click += BtThoatTK_Click;
            btTimTK.Click += BtTimTK_Click;

            datagvTK.CellClick += DatagvTK_CellClick;
        }

        private void FrmQuanLyTaiKhoan_Load(object sender, EventArgs e)
        {
            cbbQuyen.Items.Clear();
            cbbQuyen.Items.Add("Admin");
            cbbQuyen.Items.Add("Nhân viên");
            cbbQuyen.SelectedIndex = 1;

            LoadData();
            SetControlsState(false);
        }

        private void LoadData(string tenNvKeyword = null)
        {
            try
            {
                DataTable data = string.IsNullOrWhiteSpace(tenNvKeyword)
                    ? AccountBUS.GetBindingTable()
                    : AccountBUS.SearchBindingTable(tenNvKeyword.Trim());

                DataGridViewUIHelper.BindReadOnlyBrowse(datagvTK, data);
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvTK, "TenTK", "Tên Tài Khoản");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvTK, "MatKhau", "Mật Khẩu");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvTK, "Quyen", "Quyền");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvTK, "MaNV", "Mã NV");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvTK, "TenNV", "Tên NV");

                var tbl = datagvTK.DataSource as DataTable;
                label6.Text = DataGridViewUIHelper.FormatListCaption("Danh sách tài khoản",
                    tbl != null ? tbl.Rows.Count : 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlsState(bool isEditing)
        {
            AccountUIHelper.ApplyTaiKhoanCrudState(isEditing, isAdding,
                txtTenTK, txtMKTK, txtMaNV_TK, cbbQuyen,
                btThemTK, btSuaTK, btXoaTK, btLuuTK, btHuyTK, datagvTK);
        }

        private void DatagvTK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= datagvTK.Rows.Count)
                return;

            AccountUIHelper.PopulateTaiKhoanFromGridRow(datagvTK.Rows[e.RowIndex],
                txtTenTK, txtMKTK, txtMaNV_TK, cbbQuyen);
        }

        private void BtThemTK_Click(object sender, EventArgs e)
        {
            isAdding = true;
            SetControlsState(true);
            AccountUIHelper.ClearTaiKhoanInputs(txtTenTK, txtMKTK, txtMaNV_TK, cbbQuyen, 1);
            txtTenTK.Focus();
        }

        private void BtSuaTK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenTK.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isAdding = false;
            SetControlsState(true);
            txtMKTK.Focus();
        }

        private void BtXoaTK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenTK.Text))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTenTK.Text == Session.Username)
            {
                MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    AccountBUS.Delete(txtTenTK.Text);
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtLuuTK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTenTK.Text) || string.IsNullOrEmpty(txtMKTK.Text) || string.IsNullOrEmpty(txtMaNV_TK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin: Tên tài khoản, Mật khẩu và Mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dto = new AccountDTO
                {
                    TenTK = txtTenTK.Text.Trim(),
                    MatKhau = txtMKTK.Text.Trim(),
                    Quyen = cbbQuyen.Text,
                    MaNV = txtMaNV_TK.Text.Trim()
                };

                if (!AccountBUS.TrySave(dto, isAdding, out string err))
                {
                    MessageBox.Show(err, "Lỗi dữ liệu (Khóa ngoại)", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void BtHuyTK_Click(object sender, EventArgs e)
        {
            SetControlsState(false);
        }

        private void BtThoatTK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtTimTK_Click(object sender, EventArgs e)
        {
            LoadData(txtTenNV_TK.Text);
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }

        private void btThemTK_Click_1(object sender, EventArgs e)
        {

        }
    }
}
