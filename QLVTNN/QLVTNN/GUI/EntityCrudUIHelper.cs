using System.Windows.Forms;

namespace QLVTNN.GUI
{
    ///  
    /// Pattern CRUD: Mã + Tên + Điện thoại + Địa chỉ (khách hàng, nhân viên, nhà cung cấp).
    
    public static class EntityCrudUIHelper
    {
        public static void ApplyMaTenPhoneAddressCrudState(
            bool isEditing,
            bool isAdding,
            TextBox txtMa,
            TextBox txtTen,
            TextBox txtPhone,
            TextBox txtAddress,
            Button btThem,
            Button btSua,
            Button btXoa,
            Button btLuu,
            Button btHuy,
            DataGridView dgv)
        {
            txtMa.Enabled = isEditing && isAdding;
            txtTen.Enabled = isEditing;
            txtPhone.Enabled = isEditing;
            txtAddress.Enabled = isEditing;

            btThem.Enabled = !isEditing;
            btSua.Enabled = !isEditing;
            btXoa.Enabled = !isEditing;

            btLuu.Enabled = isEditing;
            btHuy.Enabled = isEditing;

            dgv.Enabled = !isEditing;
        }

        public static void PopulateMaTenPhoneAddressFromGridRow(
            DataGridView dgv,
            DataGridViewRow row,
            string maColumn,
            string tenColumn,
            TextBox txtMa,
            TextBox txtTen,
            TextBox txtPhone,
            TextBox txtAddress)
        {
            if (dgv == null || row == null)
                return;

            if (!string.IsNullOrEmpty(maColumn) && dgv.Columns.Contains(maColumn))
                txtMa.Text = row.Cells[maColumn].Value?.ToString();

            if (!string.IsNullOrEmpty(tenColumn) && dgv.Columns.Contains(tenColumn))
                txtTen.Text = row.Cells[tenColumn].Value?.ToString();

            if (dgv.Columns.Contains("DienThoai"))
                txtPhone.Text = row.Cells["DienThoai"].Value?.ToString();

            if (dgv.Columns.Contains("DiaChi"))
                txtAddress.Text = row.Cells["DiaChi"].Value?.ToString();
        }

        public static void ClearMaTenPhoneAddress(
            TextBox txtMa,
            TextBox txtTen,
            TextBox txtPhone,
            TextBox txtAddress)
        {
            txtMa.Clear();
            txtTen.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
        }
    }
}
