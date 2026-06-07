using System;
using System.Windows.Forms;
using QLVTNN.DTO;

namespace QLVTNN.GUI
{
    ///  
    /// Helper class to manage UI logic for the Product Form.
    
    public static class ProductUIHelper
    {
        ///  
        /// Sets the enabled state of controls based on the form's mode (editing/viewing).
        
        public static void SetControlsState(
            bool isEditing, bool isAdding,
            Control txtMaSP, Control txtTenSP, Control cbbLoaiSP, ComboBox txtNCC,
            Control dateTimeHSD, Control richTextBox1, Control txtGiaNhap, Control txtGiaBan,
            Control txtDonViTinh, Control txtTonKho, Control btThem, Control btSua,
            Control btXoa, Control btLuu, Control btHuy, Control dgv)
        {
            txtMaSP.Enabled = isEditing && isAdding;
            txtTenSP.Enabled = isEditing;
            cbbLoaiSP.Enabled = isEditing;
            txtNCC.Enabled = isEditing;
            dateTimeHSD.Enabled = isEditing;
            richTextBox1.Enabled = isEditing;
            txtGiaNhap.Enabled = isEditing;
            txtGiaBan.Enabled = isEditing;
            txtDonViTinh.Enabled = isEditing;
            txtTonKho.Enabled = isEditing;

            btThem.Enabled = !isEditing;
            btSua.Enabled = !isEditing;
            btXoa.Enabled = !isEditing;

            btLuu.Enabled = isEditing;
            btHuy.Enabled = isEditing;

            dgv.Enabled = !isEditing;
        }

        ///  
        /// Clears all input controls on the form.
        
        public static void ClearControls(
            TextBox txtMaSP, TextBox txtTenSP, ComboBox txtNCC, TextBox txtDonViTinh,
            TextBox txtGiaNhap, TextBox txtGiaBan, TextBox txtTonKho, RichTextBox richTextBox1,
            ComboBox cbbLoaiSP, DateTimePicker dateTimeHSD)
        {
            txtMaSP.Clear();
            txtTenSP.Clear();
            txtNCC.SelectedIndex = -1;
            txtNCC.Text = "";
            txtDonViTinh.Clear();
            txtGiaNhap.Clear();
            txtGiaBan.Clear();
            txtTonKho.Clear();
            richTextBox1.Clear();
            cbbLoaiSP.SelectedIndex = -1;
            cbbLoaiSP.Text = "";
            dateTimeHSD.Value = DateTime.Now;
        }

        ///  
        /// Populates form controls from a selected DataGridView row.
        
        public static void PopulateControlsFromGrid(
            DataGridViewRow row,
            TextBox txtMaSP, TextBox txtTenSP, ComboBox txtNCC, TextBox txtDonViTinh,
            TextBox txtGiaNhap, TextBox txtGiaBan, TextBox txtTonKho, RichTextBox richTextBox1,
            ComboBox cbbLoaiSP, DateTimePicker dateTimeHSD)
        {
            if (row == null) return;
            var dgv = row.DataGridView;

            if (dgv.Columns.Contains("MaSP")) txtMaSP.Text = row.Cells["MaSP"].Value?.ToString();
            if (dgv.Columns.Contains("TenSP")) txtTenSP.Text = row.Cells["TenSP"].Value?.ToString();
            if (dgv.Columns.Contains("MaNCC")) txtNCC.Text = row.Cells["MaNCC"].Value?.ToString();
            if (dgv.Columns.Contains("DVT")) txtDonViTinh.Text = row.Cells["DVT"].Value?.ToString();
            if (dgv.Columns.Contains("GiaNhap")) txtGiaNhap.Text = row.Cells["GiaNhap"].Value?.ToString();
            if (dgv.Columns.Contains("GiaBan")) txtGiaBan.Text = row.Cells["GiaBan"].Value?.ToString();

            if (dgv.Columns.Contains("SoLuongTon")) txtTonKho.Text = row.Cells["SoLuongTon"].Value?.ToString();
            else txtTonKho.Text = "";

            if (dgv.Columns.Contains("MoTa")) richTextBox1.Text = row.Cells["MoTa"].Value?.ToString();

            DateTime d;
            if (dgv.Columns.Contains("HanSuDung") && DateTime.TryParse(row.Cells["HanSuDung"].Value?.ToString(), out d))
                dateTimeHSD.Value = d;
            else
                dateTimeHSD.Value = DateTime.Now;

            if (dgv.Columns.Contains("LoaiSP"))
                cbbLoaiSP.Text = row.Cells["LoaiSP"].Value?.ToString();
            else
                cbbLoaiSP.Text = "";
        }

        ///  
        /// Gathers data from controls and creates a ProductSaveInput object.
        
        public static ProductSaveInput GetProductSaveInputFromControls(
            bool isAdding,
            TextBox txtMaSP, TextBox txtTenSP, ComboBox txtNCC, TextBox txtDonViTinh,
            TextBox txtGiaNhap, TextBox txtGiaBan, TextBox txtTonKho, RichTextBox richTextBox1,
            ComboBox cbbLoaiSP, DateTimePicker dateTimeHSD)
        {
            return new ProductSaveInput
            {
                IsAdding = isAdding,
                MaSP = txtMaSP.Text.Trim(),
                TenSP = txtTenSP.Text.Trim(),
                MaNCC = txtNCC.SelectedValue != null ? txtNCC.SelectedValue.ToString() : txtNCC.Text,
                DVT = txtDonViTinh.Text,
                GiaNhapText = txtGiaNhap.Text,
                GiaBanText = txtGiaBan.Text,
                HanSuDung = dateTimeHSD.Value,
                MoTa = richTextBox1.Text,
                LoaiSPComboText = cbbLoaiSP.Text,
                TonKhoText = txtTonKho.Text
            };
        }
    }
}
