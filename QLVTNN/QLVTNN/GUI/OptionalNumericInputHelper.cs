using System.Windows.Forms;

namespace QLVTNN.GUI
{
    public static class OptionalNumericInputHelper
    {
        ///  
        /// Nếu có nhập liệu, chỉ cho phép số nguyên (long). Trả về false nếu không hợp lệ (đã hiện MessageBox).
        
        public static bool TryValidateOptionalDigitsOnly(TextBox textBox, string message = "Giá trị chỉ được nhập số.", string title = "Thông báo")
        {
            string t = textBox.Text.Trim();
            if (string.IsNullOrEmpty(t))
                return true;

            if (!long.TryParse(t, out _))
            {
                MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox.Focus();
                return false;
            }

            return true;
        }
    }
}
