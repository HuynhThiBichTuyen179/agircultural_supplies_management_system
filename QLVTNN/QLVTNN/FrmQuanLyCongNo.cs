using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLVTNN
{
    public partial class FrmQuanLyCongNo : Form
    {
        public FrmQuanLyCongNo()
        {
            InitializeComponent();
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
            pnlCongNo.Controls.Add(ChildForm);
            pnlCongNo.Tag = ChildForm;
            ChildForm.BringToFront();
            ChildForm.Show();
        }

        private void côngNợKháchHàngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmCongNoKH());
        }

        private void côngNợNhàCungCấpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FrmCongNoNCC());

        }

        private void pnlCongNo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void FrmQuanLyCongNo_Load(object sender, EventArgs e)
        {
            OpenChildForm(new FrmCongNoKH());
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

}

