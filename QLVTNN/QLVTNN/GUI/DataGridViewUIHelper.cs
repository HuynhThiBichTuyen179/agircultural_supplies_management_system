using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QLVTNN.GUI
{
    ///  
    /// Chuẩn hóa gắn dữ liệu và cấu hình hiển thị cho DataGridView.
    
    public static class DataGridViewUIHelper
    {
        public static string FormatListCaption(string title, int count)
        {
            return $"{title} ({count})";
        }

        public static void BindDataSourceFresh(DataGridView dgv, object dataSource)
        {
            if (dgv == null)
                return;

            dgv.AutoGenerateColumns = true;
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.DataSource = dataSource;
        }

        public static void ApplyReadOnlySingleSelect(DataGridView dgv)
        {
            if (dgv == null)
                return;

            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
        }

        ///  
        /// Bind nguồn dữ liệu mới và bật chế độ xem chỉ đọc, chọn cả hàng (dùng cho danh mục CRUD).
        
        public static void BindReadOnlyBrowse(DataGridView dgv, object dataSource)
        {
            BindDataSourceFresh(dgv, dataSource);
            ApplyReadOnlySingleSelect(dgv);
            ApplyStandardBrowseGridLayout(dgv);
        }

        public static void SetColumnHeaderIfExists(DataGridView dgv, string columnName, string headerText)
        {
            if (dgv == null || string.IsNullOrEmpty(columnName) || !dgv.Columns.Contains(columnName))
                return;

            dgv.Columns[columnName].HeaderText = headerText;
        }

        public static void SetColumnHeaders(DataGridView dgv, IEnumerable<KeyValuePair<string, string>> mapping)
        {
            if (dgv == null || mapping == null)
                return;

            foreach (var kv in mapping)
                SetColumnHeaderIfExists(dgv, kv.Key, kv.Value);
        }

        ///  
        /// Giao diện lưới xem danh sách: cột trải đều theo chiều ngang, dòng cao, header và dòng xen kẽ.
        /// Gọi sau khi đã có cột (sau khi gán DataSource).
        
        public static void ApplyStandardBrowseGridLayout(DataGridView dgv)
        {
            if (dgv == null)
                return;

            ApplyGridChrome(dgv);
            DistributeColumnFillEvenly(dgv);
        }

        ///  
        /// Giao diện lưới kho: áp chuẩn chung, rồi ưu tiên cột Tên SP / Mã SP.
        
        public static void ApplyWarehouseInventoryGridLayout(DataGridView dgv)
        {
            if (dgv == null)
                return;

            ApplyStandardBrowseGridLayout(dgv);
            SetColumnFillWeightIfExists(dgv, "TenSP", 200);
            SetColumnFillWeightIfExists(dgv, "MaSP", 100);
            dgv.Dock = DockStyle.Fill;
        }

        private static void ApplyGridChrome(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.BackgroundColor = SystemColors.Window;
            dgv.GridColor = Color.FromArgb(220, 225, 230);

            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 34;
            var headerFont = new Font(dgv.Font, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Font = headerFont;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 244, 232);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(30, 60, 30);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = dgv.ColumnHeadersDefaultCellStyle.BackColor;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = dgv.ColumnHeadersDefaultCellStyle.ForeColor;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 4, 4, 4);

            dgv.RowTemplate.Height = 30;
            dgv.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 252, 247);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(56, 142, 60);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
        }

        private static void DistributeColumnFillEvenly(DataGridView dgv)
        {
            if (dgv.Columns.Count == 0)
                return;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (!col.Visible)
                    continue;

                col.MinimumWidth = 72;
                col.FillWeight = 100;
            }
        }

        private static void SetColumnFillWeightIfExists(DataGridView dgv, string columnName, int fillWeight)
        {
            if (dgv == null || string.IsNullOrEmpty(columnName) || !dgv.Columns.Contains(columnName))
                return;

            dgv.Columns[columnName].FillWeight = fillWeight;
        }
    }
}
