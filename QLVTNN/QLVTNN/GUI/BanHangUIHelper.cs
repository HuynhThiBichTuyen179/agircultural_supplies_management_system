using System;
using System.Windows.Forms;

namespace QLVTNN.GUI
{
    public static class BanHangUIHelper
    {
        public static void PopulateChiTietLineFromGridRow(
            DataGridView dgv,
            DataGridViewRow row,
            TextBox txtMaHD,
            ComboBox cbbTenSP,
            TextBox txtSoLuong,
            TextBox txtDonGia,
            TextBox txtGiamGia,
            Action recalc)
        {
            if (dgv == null || row == null)
                return;

            if (dgv.Columns.Contains("MaHD"))
            {
                string maHD = row.Cells["MaHD"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(maHD))
                    txtMaHD.Text = maHD;
            }

            if (dgv.Columns.Contains("MaSP"))
            {
                string maSP = row.Cells["MaSP"].Value?.ToString();
                if (!string.IsNullOrWhiteSpace(maSP))
                {
                    try { cbbTenSP.SelectedValue = maSP; }
                    catch { }
                }
            }

            if (dgv.Columns.Contains("SoLuong"))
                txtSoLuong.Text = row.Cells["SoLuong"].Value?.ToString();
            else if (dgv.Columns.Contains("SL"))
                txtSoLuong.Text = row.Cells["SL"].Value?.ToString();

            if (dgv.Columns.Contains("DonGia"))
                txtDonGia.Text = row.Cells["DonGia"].Value?.ToString();
            else if (dgv.Columns.Contains("DonGiaBan"))
                txtDonGia.Text = row.Cells["DonGiaBan"].Value?.ToString();
            else if (dgv.Columns.Contains("GiaBan"))
                txtDonGia.Text = row.Cells["GiaBan"].Value?.ToString();

            if (dgv.Columns.Contains("GiamGia"))
                txtGiamGia.Text = row.Cells["GiamGia"].Value?.ToString();
            else if (dgv.Columns.Contains("ChietKhauSP"))
                txtGiamGia.Text = row.Cells["ChietKhauSP"].Value?.ToString();

            recalc?.Invoke();
        }
    }
}
