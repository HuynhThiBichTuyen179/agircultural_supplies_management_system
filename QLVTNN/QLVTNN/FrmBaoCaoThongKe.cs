using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLVTNN.BUS;
using QLVTNN.GUI;

namespace QLVTNN
{
    public partial class FrmBaoCaoThongKe : Form
    {
        // ── Tab names ────────────────────────────────────────────────────────
        private readonly string[] _tabNames =
        {
            "Doanh thu ngày",
            "Doanh thu tháng",
            "Lợi nhuận",
            "Công nợ",
            "Bán hàng",
            "Nhập hàng",
            "Tồn kho"
        };

        // ── State ────────────────────────────────────────────────────────────
        private Button[] _tabButtons;
        private string _activeModule = "";
        private bool _monthWireDone;
        private readonly Dictionary<string, DataTable> _sourceTables = new Dictionary<string, DataTable>();
        private readonly Dictionary<string, string> _kpiTexts = new Dictionary<string, string>();
        private readonly Dictionary<string, Image> _chartImages = new Dictionary<string, Image>();

        // ── Colors ───────────────────────────────────────────────────────────
        private static readonly Color AccentBlue = Color.FromArgb(54, 104, 179);
        private static readonly Color AccentGreen = Color.FromArgb(35, 166, 97);
        private static readonly Color AccentYellow = Color.FromArgb(234, 179, 8);
        private static readonly Color TextDark = Color.FromArgb(36, 41, 46);

        // ── Constructor ──────────────────────────────────────────────────────
        public FrmBaoCaoThongKe()
        {
            InitializeComponent();
            WireUi();
            InitMonthFilter();
            Load += (s, e) => SelectTab(0);
        }

        // UI WIRING
        private void WireUi()
        {
            _tabButtons = new[] { btnTab1, btnTab2, btnTab3, btnTab4, btnTab5, btnTab6, btnTab7 };
            for (int i = 0; i < _tabButtons.Length; i++)
            {
                _tabButtons[i].Tag = i;
                _tabButtons[i].Click += TabButton_Click;
            }

            btnRefresh.Click += (s, e) => RefreshActive();

            btnPdfCurrent.Click += BtnPdfCurrent_Click;
            btnPdfAll.Click += BtnPdfAll_Click;

            if (!_monthWireDone)
            {
                _monthWireDone = true;
                cbMonth.SelectedIndexChanged += (s, e) =>
                {
                    if (_activeModule == _tabNames[0]) RefreshDoanhThuNgay();
                };
            }

            lblSubtitle.Text = "Backend báo cáo";
        }

        private void InitMonthFilter()
        {
            if (cbMonth == null) return;
            cbMonth.BeginUpdate();
            cbMonth.Items.Clear();
            for (int m = 1; m <= 12; m++)
                cbMonth.Items.Add(new KeyValuePair<int, string>(m, $"Tháng {m}"));
            cbMonth.DisplayMember = "Value";
            cbMonth.ValueMember = "Key";
            cbMonth.SelectedIndex = Math.Max(0, DateTime.Now.Month - 1);
            cbMonth.EndUpdate();
        }

        private void SelectTab(int index)
        {
            if (_tabButtons == null || index < 0 || index >= _tabButtons.Length) return;

            _activeModule = _tabNames[index];

            for (int i = 0; i < _tabButtons.Length; i++)
            {
                bool active = i == index;
                _tabButtons[i].BackColor = active ? AccentBlue : Color.FromArgb(240, 244, 249);
                _tabButtons[i].ForeColor = active ? Color.White : TextDark;
            }

            lblModuleTitle.Text = _tabNames[index];
            lblSubtitle.Text = "Tab: " + _tabNames[index];
            filterRow.Visible = index == 0;

            RefreshActive();
        }

        private void RefreshActive()
        {
            if (_activeModule == _tabNames[0]) RefreshDoanhThuNgay();
            else if (_activeModule == _tabNames[1]) RefreshDoanhThuThang();
            else if (_activeModule == _tabNames[2]) RefreshLoiNhuan();
            else if (_activeModule == _tabNames[3]) RefreshCongNo();
            else if (_activeModule == _tabNames[4]) RefreshBanHang();
            else if (_activeModule == _tabNames[5]) RefreshNhapHang();
            else if (_activeModule == _tabNames[6]) RefreshTonKho();
            else SetEmpty("Chưa có dữ liệu cho tab này.");
        }

        private void TabButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int idx) SelectTab(idx);
        }

        // PDF EXPORT
        private void BtnPdfCurrent_Click(object sender, EventArgs e) => ExportPdf(false);
        private void BtnPdfAll_Click(object sender, EventArgs e) => ExportPdf(true);

        private void ExportPdf(bool allTabs)
        {
            try
            {
                var tabs = allTabs ? _tabNames.ToList() : new List<string> { _activeModule };

                // Đảm bảo tất cả tab có dữ liệu
                foreach (var tab in tabs) EnsureReportData(tab);

                using (var sfd = new SaveFileDialog())
                {
                    sfd.Filter = "PDF files (*.pdf)|*.pdf";
                    sfd.FileName = allTabs
                        ? "BaoCaoTongHop.pdf"
                        : $"BaoCao_{SanitizeFileName(_activeModule)}.pdf";
                    sfd.Title = allTabs ? "Lưu báo cáo tổng hợp" : "Lưu báo cáo hiện tại";
                    if (sfd.ShowDialog(this) != DialogResult.OK) return;

                    // Build chart images từ _chartImages đã lưu sẵn
                    var chartImages = new Dictionary<string, Image>();
                    foreach (var tab in tabs)
                    {
                        if (_chartImages.TryGetValue(tab, out var img) && img != null)
                            chartImages[tab] = (Image)img.Clone();
                    }

                    var pdf = PdfServices.Create();
                    pdf.Export(sfd.FileName, tabs, _sourceTables, _kpiTexts, chartImages);

                    // Giải phóng clone
                    foreach (var img in chartImages.Values) img?.Dispose();

                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xuất PDF: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EnsureReportData(string tab)
        {
            // Nếu đã có dữ liệu thì bỏ qua
            if (_sourceTables.TryGetValue(tab, out var t) && t != null && t.Rows.Count > 0)
                return;

            // Chuyển sang tab đó để render + lưu data
            int idx = Array.IndexOf(_tabNames, tab);
            if (idx < 0) return;

            string saved = _activeModule;
            _activeModule = tab;

            if (tab == _tabNames[0]) RefreshDoanhThuNgay();
            else if (tab == _tabNames[1]) RefreshDoanhThuThang();
            else if (tab == _tabNames[2]) RefreshLoiNhuan();
            else if (tab == _tabNames[3]) RefreshCongNo();
            else if (tab == _tabNames[4]) RefreshBanHang();
            else if (tab == _tabNames[5]) RefreshNhapHang();
            else if (tab == _tabNames[6]) RefreshTonKho();

            _activeModule = saved;
        }

        // REFRESH METHODS
        private void RefreshDoanhThuNgay()
        {
            filterRow.Visible = true;
            DataTable dt = SafeGetDataTable(ReportBUS.GetChiTietWithNgayLap);
            if (dt == null || dt.Rows.Count == 0) { SetEmpty("Không có dữ liệu doanh thu theo ngày."); return; }

            string dateCol = FindColumn(dt, "NgayLap", "Ngay", "NgayTao", "NgayNhap", "NgayBan");
            if (string.IsNullOrEmpty(dateCol)) { SetEmpty("Không tìm thấy cột ngày."); return; }

            int? month = GetSelectedMonth();
            var rows = dt.AsEnumerable()
                .Where(r => TryParseDate(r[dateCol], out var d) && (!month.HasValue || d.Month == month.Value))
                .ToList();

            if (rows.Count == 0)
            {
                SetEmpty(month.HasValue ? $"Không có dữ liệu tháng {month.Value}." : "Không có dữ liệu hợp lệ.");
                return;
            }

            var daily = rows
                .GroupBy(r => { TryParseDate(r[dateCol], out var d); return d.Date; })
                .Select(g => new
                {
                    Ngay = g.Key.ToString("dd/MM"),
                    DoanhThu = g.Sum(r => ParseMoney(r, "ThanhTien", "TongTien", "DoanhThu", "GiaTri")),
                    SoHoaDon = g.Select(r => GetStringValue(r, "MaHD", "SoHD"))
                                 .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Count()
                })
                .OrderBy(x => DateTime.ParseExact(x.Ngay + "/2000", "dd/MM/yyyy", null))
                .ToList();

            if (daily.Count == 0) { SetEmpty("Không có dữ liệu hợp lệ."); return; }

            decimal total = daily.Sum(x => x.DoanhThu);
            int totalHd = daily.Sum(x => x.SoHoaDon);

            SetKpiCard(pnlKpi1, "Doanh thu", FormatMoney(total) + " VNĐ", "📅", AccentBlue);
            SetKpiCard(pnlKpi2, "Số hóa đơn", totalHd.ToString(), "🧾", AccentGreen);
            SetKpiCard(pnlKpi3, "Ngày có doanh thu", daily.Count.ToString(), "📈", AccentYellow);
            SetKpiCard(pnlKpi4, "TB/ngày", FormatMoney(total / Math.Max(1, daily.Count)) + " VNĐ", "💹", AccentBlue);

            _kpiTexts[_tabNames[0]] = $"Doanh thu: {FormatMoney(total)} VNĐ | Hóa đơn: {totalHd}";
            _sourceTables[_tabNames[0]] = MakeTable(
                new[] { "Ngày", "Doanh thu", "Số hóa đơn" },
                daily.Select(x => new object[] { x.Ngay, FormatMoney(x.DoanhThu), x.SoHoaDon }));

            SetupChart("Doanh thu ngày", "Ngày", "Doanh thu",
                daily.Select(x => (x.Ngay, x.DoanhThu)).ToList());
            SaveChart(_tabNames[0]);
            BindGrid(_sourceTables[_tabNames[0]].Copy());
        }

        private void RefreshDoanhThuThang()
        {
            filterRow.Visible = false;
            DataTable dt = SafeGetDataTable(ReportBUS.GetChiTietWithNgayLap);
            if (dt == null || dt.Rows.Count == 0) { SetEmpty("Không có dữ liệu doanh thu theo tháng."); return; }

            string dateCol = FindColumn(dt, "NgayLap", "Ngay", "NgayTao", "NgayNhap", "NgayBan");
            if (string.IsNullOrEmpty(dateCol)) { SetEmpty("Không tìm thấy cột ngày."); return; }

            var monthly = dt.AsEnumerable()
                .Where(r => TryParseDate(r[dateCol], out _))
                .GroupBy(r => { TryParseDate(r[dateCol], out var d); return new { d.Year, d.Month }; })
                .Select(g => new
                {
                    Ky = $"{g.Key.Month:D2}/{g.Key.Year}",
                    DoanhThu = g.Sum(r => ParseMoney(r, "ThanhTien", "TongTien", "DoanhThu", "GiaTri")),
                    SoHoaDon = g.Select(r => GetStringValue(r, "MaHD", "SoHD"))
                                .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Count()
                })
                .OrderBy(x => x.Ky)
                .ToList();

            if (monthly.Count == 0) { SetEmpty("Không có dữ liệu doanh thu theo tháng."); return; }

            decimal total = monthly.Sum(x => x.DoanhThu);
            decimal max = monthly.Max(x => x.DoanhThu);

            SetKpiCard(pnlKpi1, "Tổng 12 tháng", FormatMoney(total) + " VNĐ", "📆", AccentBlue);
            SetKpiCard(pnlKpi2, "Tháng cao nhất", FormatMoney(max) + " VNĐ", "🏆", AccentGreen);
            SetKpiCard(pnlKpi3, "Số tháng có dữ liệu", monthly.Count.ToString(), "📊", AccentYellow);
            SetKpiCard(pnlKpi4, "TB/tháng", FormatMoney(total / Math.Max(1, monthly.Count)) + " VNĐ", "💵", AccentBlue);

            _kpiTexts[_tabNames[1]] = $"Doanh thu: {FormatMoney(total)} VNĐ | Tháng: {monthly.Count}";
            _sourceTables[_tabNames[1]] = MakeTable(
                new[] { "Kỳ", "Doanh thu", "Số hóa đơn" },
                monthly.Select(x => new object[] { x.Ky, FormatMoney(x.DoanhThu), x.SoHoaDon }));

            SetupChart("Doanh thu theo tháng", "Tháng", "Doanh thu",
                monthly.Select(x => (x.Ky, x.DoanhThu)).ToList(), SeriesChartType.Line);
            SaveChart(_tabNames[1]);
            BindGrid(_sourceTables[_tabNames[1]].Copy());
        }

        private void RefreshLoiNhuan()
        {
            filterRow.Visible = false;
            DataTable dt = SafeGetDataTable(ReportBUS.GetChiTietHistoryWithSanPham);
            if (dt == null || dt.Rows.Count == 0) { SetEmpty("Không có dữ liệu lợi nhuận."); return; }

            string codeCol = FindColumn(dt, "MaSP", "MaSanPham");
            string nameCol = FindColumn(dt, "TenSP", "TenSanPham");

            var items = dt.AsEnumerable()
                .Where(r => !string.IsNullOrWhiteSpace(GetStringValue(r, codeCol, nameCol)))
                .GroupBy(r => GetStringValue(r, codeCol, nameCol))
                .Select(g =>
                {
                    decimal sl = g.Sum(r => ParseMoney(r, "SoLuong", "SL", "SoLuongBan"));
                    decimal dtThu = g.Sum(r => ParseMoney(r, "ThanhTien", "TongTien", "DoanhThu", "GiaTri"));
                    decimal giaVon = g.Sum(r => ParseMoney(r, "GiaNhap")) * sl;
                    decimal loiNhuan = dtThu - giaVon;
                    return new
                    {
                        MaSP = g.Key,
                        TenSP = GetStringValue(g.First(), nameCol),
                        SoLuong = sl,
                        DoanhThu = dtThu,
                        GiaVon = giaVon,
                        LoiNhuan = loiNhuan
                    };
                })
                .OrderByDescending(x => x.LoiNhuan)
                .ToList();

            if (items.Count == 0) { SetEmpty("Không có dữ liệu lợi nhuận hợp lệ."); return; }

            decimal totalDt = items.Sum(x => x.DoanhThu);
            decimal totalLn = items.Sum(x => x.LoiNhuan);

            SetKpiCard(pnlKpi1, "Doanh thu", FormatMoney(totalDt) + " VNĐ", "💵", AccentBlue);
            SetKpiCard(pnlKpi2, "Lợi nhuận", FormatMoney(totalLn) + " VNĐ", "📈", AccentGreen);
            SetKpiCard(pnlKpi3, "Tỷ suất", (totalDt == 0 ? 0 : totalLn / totalDt * 100m).ToString("0.##") + "%", "🏷️", AccentYellow);
            SetKpiCard(pnlKpi4, "Sản phẩm", items.Count.ToString(), "📦", AccentBlue);

            _kpiTexts[_tabNames[2]] = $"Doanh thu: {FormatMoney(totalDt)} VNĐ | Lợi nhuận: {FormatMoney(totalLn)} VNĐ";
            _sourceTables[_tabNames[2]] = MakeTable(
                new[] { "Mã SP", "Tên SP", "Số lượng", "Doanh thu", "Giá vốn", "Lợi nhuận" },
                items.Select(x => new object[]
                {
                    x.MaSP, x.TenSP, x.SoLuong.ToString("0.##"),
                    FormatMoney(x.DoanhThu), FormatMoney(x.GiaVon), FormatMoney(x.LoiNhuan)
                }));

            SetupChart("Lợi nhuận theo sản phẩm", "Sản phẩm", "Lợi nhuận",
                items.Take(15).Select(x =>
                    (string.IsNullOrWhiteSpace(x.TenSP) ? x.MaSP : x.TenSP, x.LoiNhuan)).ToList());
            SaveChart(_tabNames[2]);
            BindGrid(_sourceTables[_tabNames[2]].Copy());
        }

        private void RefreshCongNo()
        {
            filterRow.Visible = false;
            try { CongNoKhBUS.LoadCongNoFromHoaDonHistory(); } catch { }
            try { CongNoNccBUS.LoadCongNoFromPhieuNhapHistory(); } catch { }

            DataTable merged = BuildCongNoMergedTable();
            if (merged == null || merged.Rows.Count == 0) { SetEmpty("Không có dữ liệu công nợ."); return; }

            decimal total = merged.AsEnumerable().Sum(r => ParseMoney(r, "Còn lại"));
            decimal kh = merged.AsEnumerable().Where(r => GetStringValue(r, "Loại") == "Khách hàng")
                                  .Sum(r => ParseMoney(r, "Còn lại"));
            decimal ncc = merged.AsEnumerable().Where(r => GetStringValue(r, "Loại") == "Nhà cung cấp")
                                  .Sum(r => ParseMoney(r, "Còn lại"));

            SetKpiCard(pnlKpi1, "Tổng công nợ", FormatMoney(total) + " VNĐ", "⚠️", AccentBlue);
            SetKpiCard(pnlKpi2, "Nợ KH", FormatMoney(kh) + " VNĐ", "👤", AccentYellow);
            SetKpiCard(pnlKpi3, "Nợ NCC", FormatMoney(ncc) + " VNĐ", "🏭", AccentGreen);
            SetKpiCard(pnlKpi4, "Đối tác", merged.Rows.Count.ToString(), "📋", AccentBlue);

            _kpiTexts[_tabNames[3]] = $"Tổng: {FormatMoney(total)} VNĐ | KH: {FormatMoney(kh)} | NCC: {FormatMoney(ncc)}";
            _sourceTables[_tabNames[3]] = merged;

            SetupChart("Công nợ còn lại", "Đối tác", "Còn lại",
                merged.AsEnumerable()
                    .OrderByDescending(r => ParseMoney(r, "Còn lại"))
                    .Take(15)
                    .Select(r => (GetStringValue(r, "Tên"), ParseMoney(r, "Còn lại")))
                    .ToList());
            SaveChart(_tabNames[3]);
            BindGrid(merged.Copy());
        }

        private void RefreshBanHang()
        {
            filterRow.Visible = false;
            DataTable dt = SafeGetDataTable(ReportBUS.GetChiTietHistoryWithSanPham);
            if (dt == null || dt.Rows.Count == 0) { SetEmpty("Không có dữ liệu bán hàng."); return; }

            List<SaleRow> items = BuildSaleRows(dt);
            if (items.Count == 0) { SetEmpty("Không có dữ liệu bán hàng hợp lệ."); return; }

            decimal totalRevenue = items.Sum(x => x.Revenue);
            int totalInvoice = items.Sum(x => x.InvoiceCount);
            SaleRow best = items.First();

            SetKpiCard(pnlKpi1, "Tổng doanh thu", FormatMoney(totalRevenue) + " VNĐ", "💵", AccentGreen);
            SetKpiCard(pnlKpi2, "Tổng hóa đơn", totalInvoice.ToString(), "🛒", AccentBlue);
            SetKpiCard(pnlKpi3, "Sản phẩm bán", items.Count.ToString(), "📦", AccentYellow);
            SetKpiCard(pnlKpi4, "SP bán chạy nhất",
                (best.ProductName?.Length > 14 ? best.ProductName.Substring(0, 12) + ".." : best.ProductName)
                + " — " + FormatMoney(best.Revenue), "🏆", AccentGreen);

            _kpiTexts[_tabNames[4]] = $"Doanh thu: {FormatMoney(totalRevenue)} VNĐ | Hóa đơn: {totalInvoice}";
            _sourceTables[_tabNames[4]] = MakeTable(
                new[] { "Mã SP", "Tên SP", "Số lượng", "Số HĐ", "Doanh thu (VNĐ)", "TB/HĐ (VNĐ)" },
                items.Select(x => new object[]
                {
                    x.ProductCode, x.ProductName,
                    x.Quantity.ToString("0.##"),
                    x.InvoiceCount,
                    FormatMoney(x.Revenue),
                    FormatMoney(x.AveragePerInvoice)
                }));

            SetupChart("Top 15 sản phẩm doanh thu cao nhất", "Sản phẩm", "Doanh thu",
                items.Take(15).Select(x =>
                {
                    string lbl = x.ProductName?.Length > 12
                        ? x.ProductName.Substring(0, 10) + ".."
                        : x.ProductName;
                    return (string.IsNullOrWhiteSpace(lbl) ? x.ProductCode : lbl, x.Revenue);
                }).ToList(), SeriesChartType.Column);
            SaveChart(_tabNames[4]);
            BindGrid(_sourceTables[_tabNames[4]].Copy());
        }

        private void RefreshNhapHang()
        {
            filterRow.Visible = false;
            DataTable dt = SafeGetDataTable(ReportBUS.GetPhieuNhapAll);
            if (dt == null || dt.Rows.Count == 0) { SetEmpty("Không có dữ liệu nhập hàng."); return; }

            string totalCol = FindColumn(dt, "TongTien", "TongTienNhap", "ThanhTien", "GiaTri", "ThanhToan");
            string dateCol = FindColumn(dt, "NgayNhap", "NgayLap", "Ngay", "NgayTao");
            string nccCol = FindColumn(dt, "TenNCC", "NhaCungCap", "MaNCC", "NCC");

            decimal totalValue = 0m;
            if (!string.IsNullOrEmpty(totalCol))
                foreach (DataRow r in dt.Rows)
                    totalValue += ParseMoney(r, totalCol);

            string latestDate = "—";
            if (!string.IsNullOrEmpty(dateCol))
            {
                DateTime latest = DateTime.MinValue;
                foreach (DataRow r in dt.Rows)
                    if (TryParseDate(r[dateCol], out DateTime d) && d > latest) latest = d;
                if (latest != DateTime.MinValue) latestDate = latest.ToString("dd/MM/yyyy");
            }

            string topNCC = "—";
            if (!string.IsNullOrEmpty(nccCol))
            {
                topNCC = dt.AsEnumerable()
                    .GroupBy(r => r[nccCol]?.ToString())
                    .Where(g => !string.IsNullOrWhiteSpace(g.Key))
                    .OrderByDescending(g => g.Count())
                    .Select(g => g.Key)
                    .FirstOrDefault() ?? "—";
                if (topNCC.Length > 16) topNCC = topNCC.Substring(0, 14) + "..";
            }

            SetKpiCard(pnlKpi1, "Tổng phiếu nhập", dt.Rows.Count.ToString(), "📦", AccentBlue);
            SetKpiCard(pnlKpi2, "Tổng giá trị nhập", FormatMoney(totalValue) + " VNĐ", "💵", AccentGreen);
            SetKpiCard(pnlKpi3, "Phiếu gần nhất", latestDate, "📅", AccentYellow);
            SetKpiCard(pnlKpi4, "NCC nhiều nhất", topNCC, "🏭", AccentGreen);

            _kpiTexts[_tabNames[5]] = $"Tổng {dt.Rows.Count} phiếu | Giá trị: {FormatMoney(totalValue)} VNĐ";

            // Chart theo tháng
            bool chartDone = false;
            if (!string.IsNullOrEmpty(dateCol) && !string.IsNullOrEmpty(totalCol))
            {
                var byMonth = dt.AsEnumerable()
                    .Select(r => TryParseDate(r[dateCol], out DateTime d)
                        ? new { M = new DateTime(d.Year, d.Month, 1), V = ParseMoney(r, totalCol) }
                        : null)
                    .Where(x => x != null)
                    .GroupBy(x => x.M)
                    .Select(g => (g.Key.ToString("MM/yyyy"), g.Sum(x => x.V)))
                    .OrderBy(x => DateTime.ParseExact("01/" + x.Item1, "dd/MM/yyyy", null))
                    .ToList();

                if (byMonth.Count > 0)
                {
                    SetupChart("Giá trị nhập hàng theo tháng", "Tháng", "Giá trị",
                        byMonth, SeriesChartType.Column);
                    SaveChart(_tabNames[5]);
                    chartDone = true;
                }
            }
            if (!chartDone) chart1.Visible = false;

            // Grid — toàn bộ phiếu nhập, sort theo ngày mới nhất
            DataTable display = dt.Copy();
            if (!string.IsNullOrEmpty(dateCol) && display.Columns.Contains(dateCol))
                display.DefaultView.Sort = dateCol + " DESC";
            _sourceTables[_tabNames[5]] = display.DefaultView.ToTable();
            BindGrid(_sourceTables[_tabNames[5]].Copy());
        }

        private void RefreshTonKho()
        {
            filterRow.Visible = false;
            DataTable dt = SafeGetDataTable(ReportBUS.GetSanPhamAll);
            if (dt == null || dt.Rows.Count == 0) { SetEmpty("Không có dữ liệu tồn kho."); return; }

            string stockCol = FindColumn(dt, "SoLuongTon", "TonKho", "SoLuong", "SoLuongHienCo");
            string minCol = FindColumn(dt, "SoLuongToiThieu", "TonToiThieu", "MucToiThieu", "MinQty");
            string priceCol = FindColumn(dt, "GiaNhap", "DonGiaNhap", "GiaVon", "DonGia");
            string nameCol = FindColumn(dt, "TenSP", "TenSanPham", "ProductName");

            bool hasMin = !string.IsNullOrEmpty(minCol);
            bool hasStock = !string.IsNullOrEmpty(stockCol);
            bool hasPrice = !string.IsNullOrEmpty(priceCol);

            int totalSku = dt.Rows.Count;
            int lowCount = 0, okCount = 0;
            decimal totalVal = 0m;

            foreach (DataRow r in dt.Rows)
            {
                decimal stock = hasStock ? ParseMoney(r, stockCol) : 0m;
                decimal min = hasMin ? ParseMoney(r, minCol) : 0m;
                decimal price = hasPrice ? ParseMoney(r, priceCol) : 0m;
                totalVal += stock * price;
                if (hasMin && hasStock) { if (stock < min) lowCount++; else okCount++; }
            }
            if (!hasMin || !hasStock) { okCount = totalSku; lowCount = 0; }

            SetKpiCard(pnlKpi1, "Tổng SKU", totalSku.ToString(), "📦", AccentBlue);
            SetKpiCard(pnlKpi2, "Đủ hàng", okCount + " SKU", "✅", AccentGreen);
            SetKpiCard(pnlKpi3, "Cần nhập thêm", lowCount + " SKU", "⚠️", Color.FromArgb(220, 53, 69));
            SetKpiCard(pnlKpi4, "Giá trị tồn kho", FormatMoney(totalVal) + " VNĐ", "💵", AccentYellow);

            _kpiTexts[_tabNames[6]] = $"Tổng {totalSku} SKU | Cần nhập: {lowCount} | Đủ hàng: {okCount}";

            // Chart pie
            if (hasStock)
            {
                var pieData = dt.AsEnumerable()
                    .Select(r => new
                    {
                        Name = !string.IsNullOrEmpty(nameCol) ? GetStringValue(r, nameCol) : GetStringValue(r, stockCol),
                        Stock = ParseMoney(r, stockCol),
                        Min = hasMin ? ParseMoney(r, minCol) : 0m
                    })
                    .OrderByDescending(x => x.Min > 0 ? x.Min - x.Stock : -x.Stock)
                    .Take(20).ToList();

                decimal totalLow = hasMin ? pieData.Where(x => x.Stock < x.Min).Sum(x => x.Stock) : 0m;
                decimal totalOk = hasMin ? pieData.Where(x => x.Stock >= x.Min).Sum(x => x.Stock) : 0m;

                chart1.Series.Clear();
                if (chart1.ChartAreas.Count == 0) chart1.ChartAreas.Add(new ChartArea("Main"));
                if (chart1.Titles.Count == 0) chart1.Titles.Add(new Title());
                if (chart1.Legends.Count == 0) chart1.Legends.Add(new Legend());
                chart1.Titles[0].Text = hasMin ? "Tỷ lệ tồn kho theo trạng thái" : "Tỷ lệ tồn kho theo sản phẩm";
                chart1.ChartAreas[0].AxisX.Title = string.Empty;
                chart1.ChartAreas[0].AxisY.Title = string.Empty;

                var pieSeries = new Series("Tồn kho")
                {
                    ChartType = SeriesChartType.Pie,
                    ChartArea = "Main",
                    IsValueShownAsLabel = true,
                    Label = "#PERCENT{P0}",
                    LegendText = "#VALX",
                    BorderColor = Color.White,
                    BorderWidth = 2,
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold)
                };

                Color[] palette =
                {
                    Color.FromArgb(79,195,247), Color.FromArgb(129,199,132),
                    Color.FromArgb(255,213,79),  Color.FromArgb(244,143,177),
                    Color.FromArgb(255,171,145), Color.FromArgb(149,117,205),
                    Color.FromArgb(77,182,172),  Color.FromArgb(255,202,40),
                    Color.FromArgb(100,181,246), Color.FromArgb(255,138,128)
                };

                if (hasMin)
                {
                    pieSeries.Points.AddXY("Cần nhập", (double)totalLow);
                    pieSeries.Points[0].Color = Color.FromArgb(255, 111, 97);
                    pieSeries.Points.AddXY("Đủ hàng", (double)totalOk);
                    pieSeries.Points[1].Color = Color.FromArgb(102, 187, 106);
                }
                else
                {
                    int pi = 0;
                    foreach (var item in pieData)
                    {
                        string lbl = string.IsNullOrWhiteSpace(item.Name) ? "Không rõ" : item.Name;
                        if (lbl.Length > 20) lbl = lbl.Substring(0, 18) + "..";
                        pieSeries.Points.AddXY(lbl, (double)item.Stock);
                        pieSeries.Points[pieSeries.Points.Count - 1].Color = palette[pi % palette.Length];
                        pi++;
                    }
                }

                chart1.Series.Add(pieSeries);
                chart1.Visible = true;
                SaveChart(_tabNames[6]);
            }
            else
            {
                chart1.Visible = false;
            }

            // Grid + cột Trạng thái
            DataTable display = dt.Copy();
            if (hasMin && hasStock)
            {
                display.Columns.Add("Trạng thái");
                DataTable sorted = display.Clone();
                var sortedRows = dt.AsEnumerable()
                    .OrderBy(r => ParseMoney(r, stockCol) >= ParseMoney(r, minCol) ? 1 : 0)
                    .ThenBy(r => !string.IsNullOrEmpty(nameCol) ? GetStringValue(r, nameCol) : string.Empty)
                    .ToList();

                foreach (var r in sortedRows)
                {
                    DataRow nr = sorted.NewRow();
                    foreach (DataColumn col in dt.Columns)
                        nr[col.ColumnName] = r[col.ColumnName];
                    decimal stk = hasStock ? ParseMoney(r, stockCol) : 0m;
                    decimal mn = ParseMoney(r, minCol);
                    nr["Trạng thái"] = stk < mn ? "⚠ Cần nhập" : "✓ Đủ hàng";
                    sorted.Rows.Add(nr);
                }

                _sourceTables[_tabNames[6]] = sorted;
                BindGrid(sorted.Copy());
            }
            else
            {
                _sourceTables[_tabNames[6]] = display;
                BindGrid(display.Copy());
            }
        }

        // HELPER — CHART
        private void SetupChart(string title, string xTitle, string yTitle,
            List<(string Label, decimal Value)> points,
            SeriesChartType type = SeriesChartType.Column)
        {
            chart1.Series.Clear();
            if (chart1.ChartAreas.Count == 0) chart1.ChartAreas.Add(new ChartArea("Main"));
            if (chart1.Titles.Count == 0) chart1.Titles.Add(new Title());
            if (chart1.Legends.Count == 0) chart1.Legends.Add(new Legend());

            chart1.Titles[0].Text = title;
            chart1.Titles[0].ForeColor = TextDark;
            chart1.ChartAreas[0].AxisX.Title = xTitle;
            chart1.ChartAreas[0].AxisY.Title = yTitle;

            var series = new Series(title)
            {
                ChartType = type,
                ChartArea = "Main",
                Color = type == SeriesChartType.Line ? AccentGreen : AccentBlue,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7
            };
            foreach (var p in points)
                series.Points.AddXY(p.Label, (double)p.Value);

            chart1.Series.Add(series);
            chart1.Visible = true;
        }

        /// <summary>Chụp chart hiện tại và lưu vào _chartImages.</summary>
        private void SaveChart(string tab)
        {
            if (string.IsNullOrWhiteSpace(tab)) return;
            var img = CaptureChartImage();
            if (img == null) return;
            if (_chartImages.TryGetValue(tab, out var old)) old?.Dispose();
            _chartImages[tab] = img;
        }

        private Image CaptureChartImage()
        {
            if (chart1 == null || !chart1.Visible || chart1.Width <= 0 || chart1.Height <= 0)
                return null;
            var bmp = new Bitmap(chart1.Width, chart1.Height);
            chart1.DrawToBitmap(bmp, new Rectangle(0, 0, chart1.Width, chart1.Height));
            return bmp;
        }

        // HELPER — GRID / UI
        private void BindGrid(DataTable dt)
        {
            gridReports.DataSource = null;
            gridReports.DataSource = dt;
            gridReports.EnableHeadersVisualStyles = false;
            gridReports.ColumnHeadersDefaultCellStyle.BackColor = AccentBlue;
            gridReports.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gridReports.DefaultCellStyle.ForeColor = TextDark;
            gridReports.DefaultCellStyle.SelectionBackColor = Color.FromArgb(220, 232, 246);
            gridReports.DefaultCellStyle.SelectionForeColor = TextDark;
        }

        private void SetKpiCard(Panel panel, string title, string value, string icon, Color accent)
        {
            if (panel == null || panel.Controls.Count < 3) return;
            panel.Controls[0].Text = title;
            panel.Controls[1].Text = value;
            panel.Controls[2].Text = icon;
            panel.Controls[2].ForeColor = accent;
        }

        private void SetEmpty(string message)
        {
            SetKpiCard(pnlKpi1, string.Empty, message, string.Empty, AccentBlue);
            SetKpiCard(pnlKpi2, string.Empty, string.Empty, string.Empty, AccentBlue);
            SetKpiCard(pnlKpi3, string.Empty, string.Empty, string.Empty, AccentBlue);
            SetKpiCard(pnlKpi4, string.Empty, string.Empty, string.Empty, AccentBlue);
            chart1.Series.Clear();
            if (chart1.ChartAreas.Count == 0) chart1.ChartAreas.Add(new ChartArea("Main"));
            if (chart1.Titles.Count == 0) chart1.Titles.Add(new Title());
            chart1.Titles[0].Text = message;
            chart1.Visible = false;
            gridReports.DataSource = null;
        }

        // HELPER — DATA
        private DataTable BuildCongNoMergedTable()
        {
            var table = new DataTable();
            table.Columns.Add("Loại");
            table.Columns.Add("Mã");
            table.Columns.Add("Tên");
            table.Columns.Add("Còn lại");

            try
            {
                foreach (var item in CongNoKhBUS.GetAllCongNo())
                    table.Rows.Add("Khách hàng", item.MaKH, item.TenKH, item.ConLai);
            }
            catch { }

            try
            {
                foreach (var item in CongNoNccBUS.GetAllCongNo())
                    table.Rows.Add("Nhà cung cấp", item.MaNCC, item.TenNCC, item.ConLai);
            }
            catch { }

            return table;
        }

        private List<SaleRow> BuildSaleRows(DataTable dt)
        {
            string codeCol = FindColumn(dt, "MaSP", "MaSanPham", "ProductCode");
            string nameCol = FindColumn(dt, "TenSP", "TenSanPham", "ProductName");

            var result = dt.AsEnumerable()
                .Where(r => !string.IsNullOrWhiteSpace(GetStringValue(r, codeCol, nameCol)))
                .GroupBy(r => GetStringValue(r, codeCol, nameCol))
                .Select(g =>
                {
                    decimal qty = g.Sum(r => ParseMoney(r, "SoLuong", "SL", "SoLuongBan", "Quantity"));
                    decimal revenue = g.Sum(r => ParseMoney(r, "ThanhTien", "TongTien", "DoanhThu", "GiaTri", "SoTien"));
                    int invCnt = g.Select(r => GetStringValue(r, "MaHD", "SoHD", "MaHoaDon", "InvoiceCode"))
                                      .Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().Count();
                    return new SaleRow
                    {
                        ProductCode = GetStringValue(g.First(), codeCol).Let(v => string.IsNullOrWhiteSpace(v) ? g.Key : v),
                        ProductName = GetStringValue(g.First(), nameCol).Let(v => string.IsNullOrWhiteSpace(v) ? g.Key : v),
                        Quantity = qty,
                        InvoiceCount = invCnt,
                        Revenue = revenue
                    };
                })
                .OrderByDescending(x => x.Revenue)
                .ToList();

            foreach (var item in result)
                item.AveragePerInvoice = item.InvoiceCount <= 0 ? 0m : item.Revenue / item.InvoiceCount;

            return result;
        }

        private sealed class SaleRow
        {
            public string ProductCode { get; set; }
            public string ProductName { get; set; }
            public decimal Quantity { get; set; }
            public int InvoiceCount { get; set; }
            public decimal Revenue { get; set; }
            public decimal AveragePerInvoice { get; set; }
        }

        // HELPER — UTILITY
        private string FindColumn(DataTable dt, params string[] candidates)
        {
            if (dt == null) return string.Empty;
            foreach (string name in candidates)
                if (!string.IsNullOrWhiteSpace(name) && dt.Columns.Contains(name)) return name;
            return string.Empty;
        }

        private string GetStringValue(DataRow row, params string[] columns)
        {
            foreach (string col in columns)
            {
                if (string.IsNullOrWhiteSpace(col)) continue;
                if (row?.Table == null || !row.Table.Columns.Contains(col) || row[col] == DBNull.Value) continue;
                string s = Convert.ToString(row[col]);
                if (!string.IsNullOrWhiteSpace(s)) return s;
            }
            return string.Empty;
        }

        private decimal ParseMoney(DataRow row, params string[] columns)
        {
            foreach (string col in columns)
            {
                if (string.IsNullOrWhiteSpace(col)) continue;
                if (row?.Table == null || !row.Table.Columns.Contains(col) || row[col] == DBNull.Value) continue;
                string text = Convert.ToString(row[col])
                    .Replace("VNĐ", "").Replace("VND", "").Replace(",", "").Trim();
                if (decimal.TryParse(text, out var d)) return d;
            }
            return 0m;
        }

        private bool TryParseDate(object value, out DateTime result)
        {
            result = DateTime.MinValue;
            return value != null && value != DBNull.Value
                && DateTime.TryParse(Convert.ToString(value), out result);
        }

        private int? GetSelectedMonth()
        {
            if (cbMonth == null) return null;
            if (cbMonth.SelectedItem is KeyValuePair<int, string> kv) return kv.Key;
            if (cbMonth.SelectedValue is int i) return i;
            if (cbMonth.SelectedIndex >= 0) return cbMonth.SelectedIndex + 1;
            return null;
        }

        private string FormatMoney(decimal value)
            => string.Format(System.Globalization.CultureInfo.GetCultureInfo("vi-VN"), "{0:N0}", value);

        private DataTable SafeGetDataTable(Func<DataTable> provider)
        {
            try { return provider() ?? new DataTable(); }
            catch { return new DataTable(); }
        }

        private DataTable MakeTable(string[] columns, IEnumerable<object[]> rows)
        {
            var table = new DataTable();
            foreach (string c in columns) table.Columns.Add(c);
            foreach (object[] row in rows) table.Rows.Add(row);
            return table;
        }

        private string SanitizeFileName(string text)
        {
            foreach (char c in Path.GetInvalidFileNameChars()) text = text.Replace(c, '_');
            return text;
        }

        // MENU / DESIGNER EVENTS
        private void báoCáoDoangThuTheoNgàyToolStripMenuItem_Click(object sender, EventArgs e) => SelectTab(0);
        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e) { }
    }

    // ── Extension helper ──────────────────────────────────────────────────
    internal static class StringExt
    {
        public static string Let(this string s, Func<string, string> fn) => fn(s);
    }
}