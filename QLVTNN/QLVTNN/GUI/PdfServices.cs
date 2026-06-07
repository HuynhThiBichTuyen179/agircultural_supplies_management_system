using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using DrawingImage = System.Drawing.Image;
using ITextSharpImage = iTextSharp.text.Image;
using ITextSharpFont = iTextSharp.text.Font;
using iTextSharpRectangle = iTextSharp.text.Rectangle;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace QLVTNN.GUI
{
    internal sealed class PdfServices
    {
        // ── Màu sắc ──────────────────────────────────────────────────────────
        private static readonly BaseColor AccentBlue = new BaseColor(54, 104, 179);
        private static readonly BaseColor AccentGreen = new BaseColor(35, 166, 97);
        private static readonly BaseColor TextDark = new BaseColor(36, 41, 46);
        private static readonly BaseColor LightRow = new BaseColor(240, 244, 250);
        private static readonly BaseColor BorderColor = new BaseColor(200, 212, 228);
        private static readonly BaseColor HeaderBg = new BaseColor(54, 104, 179);

        // ── Font ─────────────────────────────────────────────────────────────
        private static readonly ITextSharpFont FontTitle = MkFont(16, ITextSharpFont.BOLD, TextDark);
        private static readonly ITextSharpFont FontModule = MkFont(12, ITextSharpFont.BOLD, AccentBlue);
        private static readonly ITextSharpFont FontKpi = MkFont(9, ITextSharpFont.NORMAL, BaseColor.WHITE);
        private static readonly ITextSharpFont FontHeader = MkFont(8, ITextSharpFont.BOLD, BaseColor.WHITE);
        private static readonly ITextSharpFont FontCell = MkFont(8, ITextSharpFont.NORMAL, TextDark);
        private static readonly ITextSharpFont FontSmall = MkFont(7, ITextSharpFont.ITALIC, BaseColor.GRAY);
        private static readonly ITextSharpFont FontSection = MkFont(9, ITextSharpFont.BOLD, BaseColor.WHITE);

        private PdfServices() { }
        public static PdfServices Create() => new PdfServices();

        private static ITextSharpFont MkFont(float size, int style, BaseColor color)
            => FontFactory.GetFont(FontFactory.HELVETICA, size, style, color);

        // ── Entry point ──────────────────────────────────────────────────────
        public void Export(
            string filePath,
            IEnumerable<string> tabs,
            IDictionary<string, DataTable> sourceTables,
            IDictionary<string, string> kpiTexts = null,
            Dictionary<string, DrawingImage> chartImages = null)
        {
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("filePath");
            if (tabs == null) throw new ArgumentNullException(nameof(tabs));
            if (sourceTables == null) throw new ArgumentNullException(nameof(sourceTables));

            var tabList = tabs.Where(t => !string.IsNullOrWhiteSpace(t)).Distinct().ToList();
            if (tabList.Count == 0) throw new InvalidOperationException("Không có dữ liệu để xuất PDF.");

            using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            using (var doc = new Document(PageSize.A4.Rotate(), 24, 24, 28, 24))
            {
                PdfWriter.GetInstance(doc, fs);
                doc.Open();

                for (int i = 0; i < tabList.Count; i++)
                {
                    var tab = tabList[i];

                    DataTable table = null;
                    sourceTables.TryGetValue(tab, out table);

                    string kpi = string.Empty;
                    if (kpiTexts != null) kpiTexts.TryGetValue(tab, out kpi);

                    DrawingImage chart = null;
                    if (chartImages != null) chartImages.TryGetValue(tab, out chart);

                    WritePage(doc, tab, table, kpi, chart, i + 1, tabList.Count);

                    if (chart != null) chart.Dispose();
                    if (i < tabList.Count - 1) doc.NewPage();
                }

                doc.Close();
            }
        }

        // ── Viết 1 trang ─────────────────────────────────────────────────────
        private void WritePage(Document doc, string tab, DataTable table, string kpi, DrawingImage chartImage, int pageNo, int pageCount)
        {
            // 1. TIÊU ĐỀ MODULE
            doc.Add(new Paragraph("BÁO CÁO & THỐNG KÊ", FontTitle)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 2f
            });
            doc.Add(new Paragraph(tab.ToUpperInvariant(), FontModule)
            {
                Alignment = Element.ALIGN_CENTER,
                SpacingAfter = 8f
            });

            // 2. KPI BAR (nền xanh lá)
            if (!string.IsNullOrWhiteSpace(kpi))
            {
                var kpiTbl = new PdfPTable(1) { WidthPercentage = 100, SpacingAfter = 10f };
                var kpiCell = new PdfPCell(new Phrase(kpi, FontKpi))
                {
                    BackgroundColor = AccentGreen,
                    Border = iTextSharpRectangle.NO_BORDER,
                    Padding = 10f,
                    HorizontalAlignment = Element.ALIGN_LEFT,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };
                kpiTbl.AddCell(kpiCell);
                doc.Add(kpiTbl);
            }

            // 3. BIỂU ĐỒ
            AddSectionHeader(doc, "BIEU DO");
            if (chartImage != null)
            {
                try
                {
                    using (var ms = new MemoryStream())
                    {
                        chartImage.Save(ms, ImageFormat.Png);
                        var img = ITextSharpImage.GetInstance(ms.ToArray());
                        // A4 ngang rộng ~800pt trừ margin 48pt = ~752pt; để 90%
                        img.ScaleToFit(680f, 240f);
                        img.Alignment = Element.ALIGN_CENTER;
                        img.SpacingAfter = 10f;
                        doc.Add(img);
                    }
                }
                catch
                {
                    AddNoDataRow(doc, "Không thể hiển thị biểu đồ.");
                }
            }
            else
            {
                AddNoDataRow(doc, "Không có biểu đồ cho module này.");
            }

            // 4. BẢNG DỮ LIỆU
            AddSectionHeader(doc, "BANG DU LIEU");
            if (table != null && table.Columns.Count > 0 && table.Rows.Count > 0)
            {
                doc.Add(BuildDataTable(table));
            }
            else
            {
                AddNoDataRow(doc, "Không có dữ liệu.");
            }

            // 5. FOOTER
            doc.Add(new Paragraph($"Xuất lúc: {DateTime.Now:dd/MM/yyyy HH:mm}  —  Trang {pageNo}/{pageCount}", FontSmall)
            {
                Alignment = Element.ALIGN_RIGHT,
                SpacingBefore = 6f
            });
        }

        // ── Header section (nền xanh dương, chữ trắng) ───────────────────────
        private void AddSectionHeader(Document doc, string title)
        {
            var tbl = new PdfPTable(1) { WidthPercentage = 100, SpacingBefore = 4f, SpacingAfter = 4f };
            tbl.AddCell(new PdfPCell(new Phrase(title, FontSection))
            {
                BackgroundColor = HeaderBg,
                Border = iTextSharpRectangle.NO_BORDER,
                Padding = 7f,
                HorizontalAlignment = Element.ALIGN_LEFT
            });
            doc.Add(tbl);
        }

        // ── Dòng thông báo không có dữ liệu ─────────────────────────────────
        private void AddNoDataRow(Document doc, string message)
        {
            var tbl = new PdfPTable(1) { WidthPercentage = 100, SpacingAfter = 6f };
            tbl.AddCell(new PdfPCell(new Phrase(message, FontCell))
            {
                BackgroundColor = LightRow,
                Border = iTextSharpRectangle.BOX,
                BorderColor = BorderColor,
                Padding = 12f,
                FixedHeight = 40f,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE
            });
            doc.Add(tbl);
        }

        // ── Build bảng dữ liệu ───────────────────────────────────────────────
        private PdfPTable BuildDataTable(DataTable table)
        {
            int maxCols = Math.Min(table.Columns.Count, 10);
            var cols = table.Columns.Cast<DataColumn>().Take(maxCols).ToList();

            var grid = new PdfPTable(maxCols)
            {
                WidthPercentage = 100,
                SpacingAfter = 6f,
                HeaderRows = 1
            };
            grid.SetWidths(Enumerable.Repeat(1f, maxCols).ToArray());

            // Header row
            foreach (var col in cols)
            {
                grid.AddCell(new PdfPCell(new Phrase(col.ColumnName, FontHeader))
                {
                    BackgroundColor = HeaderBg,
                    Border = iTextSharpRectangle.BOX,
                    BorderColor = BorderColor,
                    Padding = 6f,
                    FixedHeight = 22f,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                });
            }

            // Data rows — toàn bộ, không giới hạn
            for (int r = 0; r < table.Rows.Count; r++)
            {
                var row = table.Rows[r];
                var bg = r % 2 == 0 ? BaseColor.WHITE : LightRow;

                for (int c = 0; c < cols.Count; c++)
                {
                    string text = Convert.ToString(row[cols[c]]) ?? string.Empty;
                    if (text.Length > 30) text = text.Substring(0, 27) + "...";

                    grid.AddCell(new PdfPCell(new Phrase(text, FontCell))
                    {
                        BackgroundColor = bg,
                        Border = iTextSharpRectangle.BOX,
                        BorderColor = BorderColor,
                        Padding = 5f,
                        FixedHeight = 20f,
                        HorizontalAlignment = Element.ALIGN_LEFT,
                        VerticalAlignment = Element.ALIGN_MIDDLE
                    });
                }
            }

            return grid;
        }
    }
}