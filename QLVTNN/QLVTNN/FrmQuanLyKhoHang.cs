using System;
using System.Data;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmQuanLyKhoHang : Form
    {
        public FrmQuanLyKhoHang()
        {
            InitializeComponent();

            this.Load += FrmQuanLyKhoHang_Load;
            btThemTK.Click += BtXem_Click;
        }

        private void FrmQuanLyKhoHang_Load(object sender, EventArgs e)
        {
            LoadMaSanPhamToCombo();
            LoadData(null);
        }

        private void LoadMaSanPhamToCombo()
        {
            try
            {
                DataTable dt = WarehouseBUS.GetDistinctMaSPForCombo();
                comboBox1.DisplayMember = "MaSP";
                comboBox1.ValueMember = "MaSP";
                comboBox1.DataSource = dt;
            }
            catch
            {
                comboBox1.DataSource = null;
            }
        }

        private void LoadData(string maSP)
        {
            try
            {
                DataTable dt = WarehouseBUS.GetInventoryDisplay(maSP);

                DataGridViewUIHelper.BindDataSourceFresh(datagvKhoHang, dt);
                DataGridViewUIHelper.ApplyWarehouseInventoryGridLayout(datagvKhoHang);
                DataGridViewUIHelper.ApplyReadOnlySingleSelect(datagvKhoHang);

                label2.Text = DataGridViewUIHelper.FormatListCaption("Thông tin chi tiết", dt.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtXem_Click(object sender, EventArgs e)
        {
            string maSP = comboBox1.SelectedValue?.ToString();
            LoadData(maSP);
        }

        private void btxemall_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = -1;
            LoadData(null);

        }

        private void datagvKhoHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
