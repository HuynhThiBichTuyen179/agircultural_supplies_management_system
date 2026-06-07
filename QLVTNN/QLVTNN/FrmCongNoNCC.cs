using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using QLVTNN.BUS;
using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN
{
    public partial class FrmCongNoNCC : Form
    {
        public static void AddAutoCongNoFromNhapHang(string maNCC, string tenNCC, string dienThoai, string diaChi, decimal congNo, string maNV, string tenNV, string maPN)
        {
            CongNoNccBUS.AddAutoFromNhapHang(maNCC, tenNCC, dienThoai, diaChi, congNo, maNV, tenNV, maPN);
        }

        private BindingSource _bsCongNo;
        private CongNoNccDTO _currentRow;
        private bool _dangLapPhieu;
        private string _filterMaNCC;
        private CongNoNccDTO _printRow;
        public FrmCongNoNCC()
        {
            InitializeComponent();
            _bsCongNo = new BindingSource();

            this.Load += FrmCongNoNCC_Load;

            lưuToolStripMenuItem.Click += lưuToolStripMenuItem_Click;
            lậpPhiếuChiToolStripMenuItem.Click += lậpPhiếuChiToolStripMenuItem_Click;
            inPhiếuChiToolStripMenuItem.Click += inPhiếuChiToolStripMenuItem_Click;
            lịchSửChiToolStripMenuItem.Click += lịchSửChiToolStripMenuItem_Click;  // ← thêm dòng này
            btTim.Click += btTim_Click;
            thoátToolStripMenuItem.Click += (s, e) => Close();
            datagvPhieuChi.CellClick += datagvPhieuChi_CellClick;
        }

        private void FrmCongNoNCC_Load(object sender, EventArgs e)
        {
            try
            {
                LoadComboData();
                CongNoNccBUS.LoadCongNoFromPhieuNhapHistory();
                SetChiMode(false);
                ReloadGrid();
            }
            catch
            {
            }
        }

        private void LoadComboData()
        {
            var dtNV = EmployeeBUS.GetBindingTable();
            cbbMaNV.DataSource = dtNV;
            cbbMaNV.DisplayMember = "MaNV";
            cbbMaNV.ValueMember = "MaNV";

            cbbTenNV.DataSource = dtNV;
            cbbTenNV.DisplayMember = "TenNV";
            cbbTenNV.ValueMember = "MaNV";

            var dtNCC = SupplierBUS.GetBindingTable();
            cbbMaNCC.DataSource = dtNCC;
            cbbMaNCC.DisplayMember = "MaNCC";
            cbbMaNCC.ValueMember = "MaNCC";

            cbbTenNCC.DataSource = dtNCC;
            cbbTenNCC.DisplayMember = "TenNCC";
            cbbTenNCC.ValueMember = "MaNCC";

            cbbMaNCCTimKiem.DataSource = dtNCC;
            cbbMaNCCTimKiem.DisplayMember = "MaNCC";
            cbbMaNCCTimKiem.ValueMember = "MaNCC";
        }

        private void ReloadGrid()
        {
            BindingList<CongNoNccDTO> dataSource;

            if (string.IsNullOrWhiteSpace(_filterMaNCC))
            {
                dataSource = CongNoNccBUS.GetAllCongNo();
            }
            else
            {
                dataSource = CongNoNccBUS.GetCongNoBySupplier(_filterMaNCC);
            }

            _bsCongNo.DataSource = dataSource;
            datagvPhieuChi.AutoGenerateColumns = true;
            datagvPhieuChi.DataSource = _bsCongNo;
            datagvPhieuChi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            datagvPhieuChi.MultiSelect = false;
            datagvPhieuChi.ReadOnly = true;

            if (datagvPhieuChi.Columns.Contains("MaPC")) datagvPhieuChi.Columns["MaPC"].HeaderText = "Mã phiếu chi";
            if (datagvPhieuChi.Columns.Contains("MaPN")) datagvPhieuChi.Columns["MaPN"].HeaderText = "Mã phiếu nhập";
            if (datagvPhieuChi.Columns.Contains("MaNCC")) datagvPhieuChi.Columns["MaNCC"].HeaderText = "Mã NCC";
            if (datagvPhieuChi.Columns.Contains("TenNCC")) datagvPhieuChi.Columns["TenNCC"].HeaderText = "Tên NCC";
            if (datagvPhieuChi.Columns.Contains("TienNo")) datagvPhieuChi.Columns["TienNo"].HeaderText = "Tiền nợ";
            if (datagvPhieuChi.Columns.Contains("TienChi")) datagvPhieuChi.Columns["TienChi"].HeaderText = "Tiền chi";
            if (datagvPhieuChi.Columns.Contains("ConLai")) datagvPhieuChi.Columns["ConLai"].HeaderText = "Còn lại";
            if (datagvPhieuChi.Columns.Contains("LichSuChi")) datagvPhieuChi.Columns["LichSuChi"].HeaderText = "Lịch sử chi";
        }


        private void SetChiMode(bool enabled)
        {
            _dangLapPhieu = enabled;
            cbbMaNV.Enabled = enabled;
            cbbTenNV.Enabled = enabled;
            txtTienChi.Enabled = enabled;
            textBox2.Enabled = enabled;
            cbbMaPN.Enabled = enabled;  // ← thêm dòng này
            lưuToolStripMenuItem.Enabled = enabled;

            cbbMaNCC.Enabled = false;
            cbbTenNCC.Enabled = false;
            txtDienThoaiNCC.ReadOnly = true;
            txtDiaChiNCC.ReadOnly = true;
            txtMaPC.ReadOnly = true;
            NgayChi.Enabled = false;
            cbbMaPN.Enabled = enabled;
        }

        private void LoadRowToForm(CongNoNccDTO row)
        {
            if (row == null)
                return;

            _currentRow = row;

            txtMaPC.Text = row.MaPC;
            NgayChi.Value = row.NgayChi == DateTime.MinValue ? DateTime.Now : row.NgayChi;
            cbbMaNCC.SelectedValue = row.MaNCC;
            cbbTenNCC.SelectedValue = row.MaNCC;
            txtDienThoaiNCC.Text = row.DienThoai;
            txtDiaChiNCC.Text = row.DiaChi;
            cbbMaNV.SelectedValue = row.MaNV;
            cbbTenNV.SelectedValue = row.MaNV;
            if (string.IsNullOrWhiteSpace(cbbTenNV.Text) && !string.IsNullOrWhiteSpace(row.TenNV))
                cbbTenNV.Text = row.TenNV;
            txtTienChi.Text = row.TienChi <= 0 ? string.Empty : row.TienChi.ToString("0.##");
            textBox2.Text = row.GhiChu;
        }
        private void LoadPhieuNhapConNo(string maNCC, string selectMaPN = null)
        {
            try
            {
                DataTable dt = DbHelper.GetData(
                    @"SELECT MaPN, 
                     CAST(MaPN AS NVARCHAR) + N' - Còn nợ: ' + 
                     FORMAT(ISNULL(NoNCC,0), 'N0') + N' VNĐ' AS HienThi
              FROM PhieuNhap
              WHERE MaNCC = @maNCC 
                AND ISNULL(NoNCC, 0) > 0
              ORDER BY NgayNhap DESC",
                    new[] { new System.Data.SqlClient.SqlParameter("@maNCC", maNCC) });

                cbbMaPN.DataSource = dt;
                cbbMaPN.DisplayMember = "HienThi";
                cbbMaPN.ValueMember = "MaPN";

                // Tự chọn đúng phiếu nhập nếu có
                if (!string.IsNullOrWhiteSpace(selectMaPN))
                    cbbMaPN.SelectedValue = selectMaPN;
                else
                    cbbMaPN.SelectedIndex = dt != null && dt.Rows.Count > 0 ? 0 : -1;
            }
            catch
            {
                cbbMaPN.DataSource = null;
            }
        }

        private CongNoNccDTO GetCurrentRow()
        {
            if (datagvPhieuChi.CurrentRow == null)
                return _currentRow;

            return datagvPhieuChi.CurrentRow.DataBoundItem as CongNoNccDTO ?? _currentRow;
        }

        private void ApplyPaymentToCurrentRow()
        {
            if (_currentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng công nợ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbbMaNV.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Hỗ trợ cả gõ tay (DropDown style): lấy MaPN từ Text nếu SelectedValue null
            string maPNInput = cbbMaPN.SelectedValue?.ToString();
            if (string.IsNullOrWhiteSpace(maPNInput))
                maPNInput = cbbMaPN.Text?.Trim();
            if (string.IsNullOrWhiteSpace(maPNInput))
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập cần trả nợ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtTienChi.Text.Trim(), out decimal tienChi) || tienChi <= 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền chi hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maNV = cbbMaNV.SelectedValue.ToString();
                string tenNV = cbbTenNV.Text;
                string ghiChu = textBox2.Text.Trim();
                string maPN = maPNInput;
                DateTime ngayChi = NgayChi.Value;

                string maPhieuChi = PhieuChiNoBUS.GenerateNextMa();

                // Lưu vào database
                CongNoNccBUS.SaveWithPhieuNhap(maPhieuChi, ngayChi, _currentRow.MaNCC, maNV, tienChi, ghiChu, maPN);

                // Cập nhật RAM
                CongNoNccBUS.UpdatePayment(_currentRow, tienChi, maNV, tenNV, ngayChi, ghiChu);

                _bsCongNo.ResetBindings(false);
                ReloadGrid();
                MessageBox.Show($"Đã lưu phiếu chi {maPhieuChi} thành công.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SetChiMode(false);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btTim_Click(object sender, EventArgs e)
        {
            _filterMaNCC = cbbMaNCCTimKiem.SelectedValue == null ? null : cbbMaNCCTimKiem.SelectedValue.ToString();
            ReloadGrid();
        }

        private void inPhiếuChiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Thử lấy từ GetCurrentRow() trước (chế độ xem nợ bình thường)
            _printRow = GetCurrentRow();

            // Nếu null (đang ở chế độ lịch sử chi — grid bind DataTable), xây dựng DTO từ DataRow
            if (_printRow == null && datagvPhieuChi.CurrentRow != null)
            {
                try
                {
                    var dr = (datagvPhieuChi.CurrentRow.DataBoundItem as DataRowView)?.Row;
                    if (dr != null)
                    {
                        _printRow = new CongNoNccDTO
                        {
                            MaPC = dr.Table.Columns.Contains("MaPhieuChi") ? dr["MaPhieuChi"]?.ToString() : string.Empty,
                            MaNCC = dr.Table.Columns.Contains("MaNCC") ? dr["MaNCC"]?.ToString() : string.Empty,
                            TenNCC = dr.Table.Columns.Contains("TenNCC") ? dr["TenNCC"]?.ToString() : string.Empty,
                            DienThoai = dr.Table.Columns.Contains("DienThoai") ? dr["DienThoai"]?.ToString() : string.Empty,
                            DiaChi = dr.Table.Columns.Contains("DiaChi") ? dr["DiaChi"]?.ToString() : string.Empty,
                            MaNV = dr.Table.Columns.Contains("MaNV") ? dr["MaNV"]?.ToString() : string.Empty,
                            TenNV = dr.Table.Columns.Contains("TenNV") ? dr["TenNV"]?.ToString() : string.Empty,
                            TienChi = dr.Table.Columns.Contains("SoTienChi") && dr["SoTienChi"] != DBNull.Value
                                        ? Convert.ToDecimal(dr["SoTienChi"]) : 0,
                            MaPN = dr.Table.Columns.Contains("MaPN") ? dr["MaPN"]?.ToString() : string.Empty,
                            GhiChu = dr.Table.Columns.Contains("GhiChu") ? dr["GhiChu"]?.ToString() : string.Empty,
                            NgayChi = dr.Table.Columns.Contains("NgayChi") && dr["NgayChi"] != DBNull.Value
                                        ? Convert.ToDateTime(dr["NgayChi"]) : DateTime.Now
                        };
                        // TienNo và ConLai không có trong bảng lịch sử — để 0, sẽ hiện "-" trên phiếu in
                    }
                }
                catch { }
            }

            if (_printRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng công nợ để in phiếu chi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument doc = new PrintDocument();
            doc.DocumentName = "PhieuChi_" + _printRow.MaPC;
            doc.PrintPage += PrintPhieuChi_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 1000;
                preview.Height = 800;
                preview.ShowDialog(this);
            }
        }

        private void PrintPhieuChi_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_printRow == null)
            {
                e.HasMorePages = false;
                return;
            }

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle margin = e.MarginBounds;
            int left = margin.Left;
            int top = margin.Top;
            int width = margin.Width;

            Color accent = Color.FromArgb(32, 99, 155);
            Color lightAccent = Color.FromArgb(239, 246, 252);
            Color borderColor = Color.FromArgb(190, 200, 210);
            Color textColor = Color.FromArgb(45, 45, 45);
            Color muted = Color.FromArgb(110, 110, 110);

            using (Font fCompany = new Font("Segoe UI", 11, FontStyle.Bold))
            using (Font fTitle = new Font("Segoe UI", 20, FontStyle.Bold))
            using (Font fSection = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fLabel = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fText = new Font("Segoe UI", 10, FontStyle.Regular))
            using (Font fMoney = new Font("Segoe UI", 11, FontStyle.Bold))
            using (Pen border = new Pen(borderColor, 1))
            using (Pen accentPen = new Pen(accent, 2))
            using (Brush accentBrush = new SolidBrush(accent))
            using (Brush lightBrush = new SolidBrush(lightAccent))
            using (Brush textBrush = new SolidBrush(textColor))
            using (Brush mutedBrush = new SolidBrush(muted))
            {
                string companyName = "CÔNG TY TNHH ...";
                string title = "PHIẾU CHI";
                string soText = $"Số: {_printRow.MaPC}";
                string ngayText = $"Ngày: {_printRow.NgayChi:dd/MM/yyyy}";

                int headerHeight = 82;
                Rectangle headerRect = new Rectangle(left, top, width, headerHeight);
                g.FillRectangle(Brushes.White, headerRect);
                g.DrawRectangle(border, headerRect);
                g.DrawLine(accentPen, left, top + headerHeight, left + width, top + headerHeight);

                g.DrawString(companyName, fCompany, accentBrush, left + 12, top + 12);
                SizeF titleSize = g.MeasureString(title, fTitle);
                g.DrawString(title, fTitle, accentBrush, left + (width - titleSize.Width) / 2, top + 18);
                g.DrawString(soText, fLabel, textBrush, left + width - 190, top + 14);
                g.DrawString(ngayText, fText, mutedBrush, left + width - 190, top + 36);

                int y = top + headerHeight + 16;

                Rectangle supplierHeader = new Rectangle(left, y, width, 26);
                g.FillRectangle(lightBrush, supplierHeader);
                g.DrawRectangle(border, supplierHeader);
                g.DrawString("THÔNG TIN NHÀ CUNG CẤP", fSection, accentBrush, left + 10, y + 5);
                y += 34;

                int labelWidth = 90;
                int valueWidth = width - labelWidth - 24;
                DrawInfoRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Tên NCC", _printRow.TenNCC);
                y += 26;
                DrawInfoRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Mã NCC", _printRow.MaNCC);
                y += 26;
                DrawInfoRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Điện thoại", string.IsNullOrWhiteSpace(_printRow.DienThoai) ? "-" : _printRow.DienThoai);
                y += 26;
                DrawInfoRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Địa chỉ", string.IsNullOrWhiteSpace(_printRow.DiaChi) ? "-" : _printRow.DiaChi);
                y += 34;

                Rectangle paymentHeader = new Rectangle(left, y, width, 26);
                g.FillRectangle(lightBrush, paymentHeader);
                g.DrawRectangle(border, paymentHeader);
                g.DrawString("THÔNG TIN THANH TOÁN", fSection, accentBrush, left + 10, y + 5);
                y += 34;

                DrawInfoRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Nhân viên", string.IsNullOrWhiteSpace(_printRow.TenNV) ? "-" : _printRow.TenNV);
                y += 26;
                DrawMoneyRow(g, border, fLabel, fText, textBrush, left, y, width, labelWidth, "Tổng nợ", $"{_printRow.TienNo:N0} VNĐ");
                y += 26;
                DrawMoneyRow(g, border, fLabel, fText, accentBrush, left, y, width, labelWidth, "Số tiền chi", $"{_printRow.TienChi:N0} VNĐ");
                y += 26;
                DrawMoneyRow(g, border, fLabel, fMoney, accentBrush, left, y, width, labelWidth, "Còn lại", $"{_printRow.ConLai:N0} VNĐ");
                y += 34;

                Rectangle noteHeader = new Rectangle(left, y, width, 26);
                g.FillRectangle(lightBrush, noteHeader);
                g.DrawRectangle(border, noteHeader);
                g.DrawString("GHI CHÚ", fSection, accentBrush, left + 10, y + 5);
                y += 34;

                string ghiChu = string.IsNullOrWhiteSpace(_printRow.GhiChu) ? "-" : _printRow.GhiChu;
                Rectangle noteRect = new Rectangle(left, y, width, 70);
                g.FillRectangle(Brushes.White, noteRect);
                g.DrawRectangle(border, noteRect);
                StringFormat noteFormat = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Near,
                    Trimming = StringTrimming.EllipsisWord
                };
                g.DrawString(ghiChu, fText, textBrush, new RectangleF(noteRect.X + 10, noteRect.Y + 10, noteRect.Width - 20, noteRect.Height - 20), noteFormat);

                int footerY = noteRect.Bottom + 34;
                int signerWidth = width / 3;
                DrawSigner(g, fLabel, fText, textBrush, left, footerY, signerWidth, "Người lập phiếu");
                DrawSigner(g, fLabel, fText, textBrush, left + signerWidth, footerY, signerWidth, "Kế toán");
                DrawSigner(g, fLabel, fText, textBrush, left + signerWidth * 2, footerY, width - signerWidth * 2, "Thủ quỹ");
            }

            e.HasMorePages = false;
        }

        private static void DrawInfoRow(Graphics g, Pen border, Font fLabel, Font fText, Brush labelBrush, int left, int top, int width, int labelWidth, string label, string value)
        {
            Rectangle row = new Rectangle(left, top, width, 24);
            g.FillRectangle(Brushes.White, row);
            g.DrawRectangle(border, row);
            g.DrawLine(border, left + labelWidth, top, left + labelWidth, top + row.Height);
            g.DrawString(label + ":", fLabel, new SolidBrush(Color.FromArgb(90, 90, 90)), left + 10, top + 4);
            g.DrawString(string.IsNullOrWhiteSpace(value) ? "-" : value, fText, labelBrush, left + labelWidth + 10, top + 4);
        }

        private static void DrawMoneyRow(Graphics g, Pen border, Font fLabel, Font fText, Brush valueBrush, int left, int top, int width, int labelWidth, string label, string value)
        {
            Rectangle row = new Rectangle(left, top, width, 24);
            g.FillRectangle(Brushes.White, row);
            g.DrawRectangle(border, row);
            g.DrawLine(border, left + labelWidth, top, left + labelWidth, top + row.Height);
            g.DrawString(label + ":", fLabel, new SolidBrush(Color.FromArgb(90, 90, 90)), left + 10, top + 4);
            g.DrawString(value, fText, valueBrush, left + labelWidth + 10, top + 4);
        }

        private static void DrawSigner(Graphics g, Font fLabel, Font fText, Brush textBrush, int left, int top, int width, string title)
        {
            g.DrawString(title, fLabel, textBrush, left + (width - g.MeasureString(title, fLabel).Width) / 2, top);
            g.DrawLine(Pens.Black, left + 20, top + 50, left + width - 20, top + 50);
            g.DrawString("(Ký, ghi rõ họ tên)", fText, textBrush, left + (width - g.MeasureString("(Ký, ghi rõ họ tên)", fText).Width) / 2, top + 58);
        }

        /// <summary>
        /// Double-click vào hàng → tự động lập phiếu chi cho hàng đó (tiết kiệm thao tác)
        /// </summary>
        private void datagvPhieuChi_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= datagvPhieuChi.Rows.Count)
                return;

            // Chỉ hoạt động khi grid đang ở chế độ xem nợ (bind CongNoNccDTO), không phải lịch sử
            CongNoNccDTO row = datagvPhieuChi.Rows[e.RowIndex].DataBoundItem as CongNoNccDTO;
            if (row == null)
                return;

            _currentRow = row;
            LoadRowToForm(row);
            LoadPhieuNhapConNo(row.MaNCC, row.MaPN);
            SetChiMode(true);
            NgayChi.Value = DateTime.Now;
        }

        private void datagvPhieuChi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= datagvPhieuChi.Rows.Count)
                return;

            CongNoNccDTO row = datagvPhieuChi.Rows[e.RowIndex].DataBoundItem as CongNoNccDTO;
            if (row == null) return;
            LoadRowToForm(row);
            // Load và chọn đúng phiếu nhập tương ứng với hàng đang click
            LoadPhieuNhapConNo(row.MaNCC, row.MaPN);
        }

        private void lậpPhiếuChiToolStripMenuItem_Click(object sender, EventArgs e)
        {

            _currentRow = GetCurrentRow();
            if (_currentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng công nợ trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadRowToForm(_currentRow);
            LoadPhieuNhapConNo(_currentRow.MaNCC);  // ← thêm dòng này
            SetChiMode(true);
            NgayChi.Value = DateTime.Now;
        }

        private void lưuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyPaymentToCurrentRow();
        }
        private void lịchSửChiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Lấy maNCC từ dòng đang chọn hoặc combobox
            string maNCC = null;
            if (datagvPhieuChi.CurrentRow != null)
            {
                var row = datagvPhieuChi.CurrentRow.DataBoundItem as CongNoNccDTO;
                maNCC = row?.MaNCC;
            }
            if (string.IsNullOrWhiteSpace(maNCC))
                maNCC = cbbMaNCC.SelectedValue?.ToString();

            try
            {
                // Load lịch sử từ DB
                DataTable dt = CongNoNccBUS.GetLichSuChiByNCC(maNCC);

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(maNCC)
                            ? "Chưa có lịch sử phiếu chi nào."
                            : $"NCC {maNCC} chưa có lịch sử phiếu chi nào.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Hiển thị lên grid
                datagvPhieuChi.DataSource = null;
                datagvPhieuChi.AutoGenerateColumns = false;
                datagvPhieuChi.Columns.Clear();
                datagvPhieuChi.DataSource = dt;
                datagvPhieuChi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                datagvPhieuChi.MultiSelect = false;
                datagvPhieuChi.ReadOnly = true;

                // Style header
                datagvPhieuChi.EnableHeadersVisualStyles = false;
                datagvPhieuChi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(39, 174, 96);
                datagvPhieuChi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                datagvPhieuChi.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                datagvPhieuChi.ColumnHeadersHeight = 32;
                datagvPhieuChi.RowTemplate.Height = 28;
                datagvPhieuChi.BackgroundColor = Color.White;
                datagvPhieuChi.GridColor = Color.LightGray;
                datagvPhieuChi.BorderStyle = BorderStyle.None;
                datagvPhieuChi.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 245);

                // Thêm cột thủ công để kiểm soát thứ tự và format
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaPhieuChi", HeaderText = "Mã phiếu chi", DataPropertyName = "MaPhieuChi", Width = 110 });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "NgayChi",
                    HeaderText = "Ngày chi",
                    DataPropertyName = "NgayChi",
                    Width = 110,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
                });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaNCC", HeaderText = "Mã NCC", DataPropertyName = "MaNCC", Width = 90 });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNCC", HeaderText = "Tên NCC", DataPropertyName = "TenNCC", Width = 180 });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenNV", HeaderText = "Nhân viên", DataPropertyName = "TenNV", Width = 130 });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "SoTienChi",
                    HeaderText = "Số tiền chi (VNĐ)",
                    DataPropertyName = "SoTienChi",
                    Width = 140,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", Alignment = DataGridViewContentAlignment.MiddleRight, ForeColor = Color.DarkGreen }
                });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaPN", HeaderText = "Mã phiếu nhập", DataPropertyName = "MaPN", Width = 110 });
                datagvPhieuChi.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Ghi chú", DataPropertyName = "GhiChu", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // load lại 
        private void thêmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _filterMaNCC = null;
            SetChiMode(false);
            CongNoNccBUS.LoadCongNoFromPhieuNhapHistory();
            ReloadGrid();
        }

       
        private void lậpPhiếuChiToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void inPhiếuChiToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }
    }
}