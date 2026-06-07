using QLVTNN.BUS;
using QLVTNN.Data.Entities;
using QLVTNN.GUI;
using System;
using System.Data;
using System.Windows.Forms;

namespace QLVTNN
{
    public partial class FrmKhachHang : Form
    {
        private bool isAdding = false;

        public FrmKhachHang()
        {
            InitializeComponent();

            this.Load += FrmKhachHang_Load;
            datagvKH.CellClick += DatagvKH_CellClick;

            btTimKH.Click += BtTimKH_Click;
        }

        private void FrmKhachHang_Load(object sender, EventArgs e)
        {
            LoadData();
            SetControlsState(false);
        }

        private void LoadData(string keyword = null)
        {
            try
            {
                var list = CustomerBUS.GetList(keyword);

                DataGridViewUIHelper.BindReadOnlyBrowse(datagvKH, list);
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvKH, "MaKH", "Mã KH");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvKH, "TenKH", "Tên KH");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvKH, "DienThoai", "Điện thoại");
                DataGridViewUIHelper.SetColumnHeaderIfExists(datagvKH, "DiaChi", "Địa chỉ");

                label6.Text = DataGridViewUIHelper.FormatListCaption("Danh sách khách hàng", list.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControlsState(bool isEditing)
        {
            EntityCrudUIHelper.ApplyMaTenPhoneAddressCrudState(isEditing, isAdding,
                txtMaKH, txtTenKH, txtSDTKH, txtDiaChiKH,
                btThemKH, btSuaKH, btXoaKH, btLuuKH, btHuyKH, datagvKH);
        }

        private void DatagvKH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || datagvKH.CurrentRow == null)
                return;

            EntityCrudUIHelper.PopulateMaTenPhoneAddressFromGridRow(datagvKH, datagvKH.CurrentRow,
                "MaKH", "TenKH", txtMaKH, txtTenKH, txtSDTKH, txtDiaChiKH);
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtDiaChiKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void datagvKH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSDTKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void txtMaKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTenKH_TextChanged(object sender, EventArgs e)
        {

        }

        private void btThemKH_Click(object sender, EventArgs e)
        {
            isAdding = true;
            SetControlsState(true);

            EntityCrudUIHelper.ClearMaTenPhoneAddress(txtMaKH, txtTenKH, txtSDTKH, txtDiaChiKH);
            txtMaKH.Focus();
        }

        private void btLuuKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text) || string.IsNullOrWhiteSpace(txtTenKH.Text))
            {
                MessageBox.Show("Mã KH và Tên KH không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dto = new KhachHang
                {
                    MaKH = txtMaKH.Text.Trim(),
                    TenKH = txtTenKH.Text.Trim(),
                    DienThoai = txtSDTKH.Text.Trim(),
                    DiaChi = txtDiaChiKH.Text.Trim()
                };

                if (!CustomerBUS.TrySave(dto, isAdding, out string err))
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

        private void btSuaKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAdding = false;
            SetControlsState(true);
            txtTenKH.Focus();
        }

        private void btXoaKH_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaKH.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maKH = txtMaKH.Text.Trim();

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!CustomerBUS.TryDelete(maKH, out string err))
                {
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                EntityCrudUIHelper.ClearMaTenPhoneAddress(txtMaKH, txtTenKH, txtSDTKH, txtDiaChiKH);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa khách hàng này. Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btHuyKH_Click(object sender, EventArgs e)
        {
            SetControlsState(false);
            LoadData();
        }

        private void btThoatKH_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtTimKH_Click(object sender, EventArgs e)
        {
            LoadData(txtTimKH.Text);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
