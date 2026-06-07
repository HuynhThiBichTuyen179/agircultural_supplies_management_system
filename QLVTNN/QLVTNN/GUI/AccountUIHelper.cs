using System.Windows.Forms;

namespace QLVTNN.GUI
{
    public static class AccountUIHelper
    {
        public static void ApplyTaiKhoanCrudState(
            bool isEditing,
            bool isAdding,
            Control txtTenTK,
            Control txtMKTK,
            Control txtMaNV,
            Control cbbQuyen,
            Button btThem,
            Button btSua,
            Button btXoa,
            Button btLuu,
            Button btHuy,
            DataGridView dgv)
        {
            txtTenTK.Enabled = isEditing && isAdding;
            txtMKTK.Enabled = isEditing;
            txtMaNV.Enabled = isEditing;
            cbbQuyen.Enabled = isEditing;

            btThem.Enabled = !isEditing;
            btSua.Enabled = !isEditing;
            btXoa.Enabled = !isEditing;

            btLuu.Enabled = isEditing;
            btHuy.Enabled = isEditing;

            dgv.Enabled = !isEditing;
        }

        public static void PopulateTaiKhoanFromGridRow(
            DataGridViewRow row,
            TextBox txtTenTK,
            TextBox txtMKTK,
            TextBox txtMaNV,
            ComboBox cbbQuyen)
        {
            if (row == null)
                return;

            txtTenTK.Text = row.Cells["TenTK"].Value?.ToString();
            txtMKTK.Text = row.Cells["MatKhau"].Value?.ToString();
            txtMaNV.Text = row.Cells["MaNV"].Value?.ToString();
            cbbQuyen.Text = row.Cells["Quyen"].Value?.ToString();
        }

        public static void ClearTaiKhoanInputs(TextBox txtTenTK, TextBox txtMKTK, TextBox txtMaNV, ComboBox cbbQuyen, int defaultQuyenIndex)
        {
            txtTenTK.Clear();
            txtMKTK.Clear();
            txtMaNV.Clear();
            if (defaultQuyenIndex >= 0 && defaultQuyenIndex < cbbQuyen.Items.Count)
                cbbQuyen.SelectedIndex = defaultQuyenIndex;
        }
    }
}
