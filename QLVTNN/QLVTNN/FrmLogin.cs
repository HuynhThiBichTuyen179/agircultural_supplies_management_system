using System;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DTO;

namespace QLVTNN
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoginResultDTO result = AuthBUS.Login(username, password);

                if (result.Success)
                {
                    Session.Username = username;
                    Session.MaNV = result.MaNV;
                    Session.Quyen = result.Quyen;
                    Session.TenNV = result.TenNV;

                    MessageBox.Show($"Đăng nhập thành công! Xin chào {Session.TenNV}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FrmTrangChu mainForm = new FrmTrangChu();
                    this.Hide();
                    mainForm.ShowDialog();

                    Session.Clear();
                    this.Show();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
