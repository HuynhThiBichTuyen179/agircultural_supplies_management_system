using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVTNN
{
    public partial class FrmTrangChu : Form
    {
        public FrmTrangChu()
        {
            InitializeComponent();
        }




        private void ShowModule(string module)
        {
          

        }

        private void lstModuleFunctions_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void lblHeaderTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblModuleTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }

        // ★ BỔ SUNG: Khi form load → áp dụng phân quyền ngay lập tức
        private void FrmTrangChu_Load(object sender, EventArgs e)
        {
            ApplyPermissions();
        }

        private void ApplyPermissions()
        {
            if (Session.IsAdmin)
            {
                return;
            }

            // Nhân viên: chỉ được dùng 4 nút này
            btQLVN.Enabled = false;  // Quản lý nhân viên
            btQLUser.Enabled = false;  // Quản lý tài khoản
            btQLSP.Enabled = false;  // Quản lý sản phẩm
            btQLNCC.Enabled = false;  // Quản lý nhà cung cấp
            btQLNhapHang.Enabled = false;  // Nhập hàng
            btBaoCaoThongKe.Enabled = false; // Báo cáo thống kê


        }

        private Form currentFormChild;

        private void OpenChildForm(Form ChildForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }
            currentFormChild = ChildForm;
            ChildForm.TopLevel = false;
            ChildForm.FormBorderStyle = FormBorderStyle.None;
            ChildForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(ChildForm);
            pnlContent.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanLyTaiKhoan());
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btQLSP_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanLySP());
        }

        private void btQLKH_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmKhachHang());
        }

        private void btQLNCC_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmNhaCungCap());
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btQLKho_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanLyKhoHang());
        }

        private void btQLBanHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanLyBanHang());
        }

        private void btQLNhapHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanLyNhapHang());
        }

        private void btQLCongNo_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmQuanLyCongNo());
        }

        private void btBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmBaoCaoThongKe());
        }

        private void btThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Nút Quản lý nhân viên (Tên trên giao diện là btQLVN)
        private void btQLVN_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmNhanVien());
        }
    }

        
}

