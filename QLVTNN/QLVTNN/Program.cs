using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVTNN
{
    // Điểm khởi động của ứng dụng WinForms
    internal static class Program
    {
        // Cấu hình giao diện rồi mở form đăng nhập đầu tiên
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmLogin());
        }
    }
}
