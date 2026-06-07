using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    // Xử lý nghiệp vụ liên quan đến sản phẩm
    public static class ProductBUS
    {
        // Lấy schema bảng sản phẩm để biết cột nào đang tồn tại
        public static DataTable GetSchemaTop0()
        {
            try
            {
                return ProductDAL.GetSchemaTop0();
            }
            catch
            {
                return new DataTable();
            }
        }

        // Kiểm tra DataTable có chứa một cột cụ thể hay không
        // schema: bảng schema của sản phẩm
        // columnName: tên cột cần kiểm tra
        public static bool HasColumn(DataTable schema, string columnName)
        {
            return schema != null && schema.Columns.Contains(columnName);
        }

        // Nạp danh sách loại sản phẩm cho combobox
        // displayMember/valueMember: luôn trả về cùng tên cột LoaiSP để bind đơn giản
        public static DataTable LoadLoaiSanPhamForCombo(out string displayMember, out string valueMember)
        {
            displayMember = "LoaiSP";
            valueMember = "LoaiSP";
            return ProductDAL.TryGetDistinctLoaiSP();
        }

        // Tìm kiếm sản phẩm theo các tiêu chí đã nhập
        // sanPhamSchema: schema hiện có để map đúng cột
        // keywordTen: từ khóa tìm theo tên
        // keywordMa: từ khóa tìm theo mã
        // keywordMoTa: từ khóa tìm theo mô tả, nếu có
        public static List<ProductDTO> Search(DataTable sanPhamSchema, string keywordTen, string keywordMa, string keywordMoTa = null)
        {
            DataTable dt = ProductDAL.ExecuteSearch(keywordTen, keywordMa, keywordMoTa);
            return MapList(dt);
        }

        // Chuyển toàn bộ dòng DataTable sang danh sách DTO sản phẩm
        private static List<ProductDTO> MapList(DataTable dt)
        {
            var list = new List<ProductDTO>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(MapRow(dt, r));
            }
            return list;
        }

        // Ánh xạ một dòng dữ liệu sang ProductDTO, chỉ lấy các cột thật sự tồn tại
        private static ProductDTO MapRow(DataTable dt, DataRow r)
        {
            var d = new ProductDTO();
            if (dt.Columns.Contains("MaSP")) d.MaSP = r["MaSP"]?.ToString();
            if (dt.Columns.Contains("TenSP")) d.TenSP = r["TenSP"]?.ToString();
            if (dt.Columns.Contains("LoaiSP")) d.LoaiSP = r["LoaiSP"]?.ToString();
            if (dt.Columns.Contains("MaNCC")) d.MaNCC = r["MaNCC"]?.ToString();
            if (dt.Columns.Contains("DVT")) d.DVT = r["DVT"]?.ToString();
            if (dt.Columns.Contains("GiaNhap") && r["GiaNhap"] != DBNull.Value) d.GiaNhap = Convert.ToDecimal(r["GiaNhap"]);
            if (dt.Columns.Contains("GiaBan") && r["GiaBan"] != DBNull.Value) d.GiaBan = Convert.ToDecimal(r["GiaBan"]);
            if (dt.Columns.Contains("HanSuDung") && r["HanSuDung"] != DBNull.Value) d.HanSuDung = Convert.ToDateTime(r["HanSuDung"]);
            if (dt.Columns.Contains("SoLuongTon") && r["SoLuongTon"] != DBNull.Value) d.SoLuongTon = Convert.ToInt32(r["SoLuongTon"]);
            if (dt.Columns.Contains("MoTa")) d.MoTa = r["MoTa"]?.ToString();
            return d;
        }

        // Lấy dữ liệu sản phẩm để đổ vào combobox bán hàng
        public static DataTable GetSanPhamForBanHangCombo()
        {
            return ProductDAL.GetSanPhamForBanHangCombo();
        }

        // Lấy dữ liệu sản phẩm để đổ vào combobox nhập hàng
        public static DataTable GetSanPhamForNhapHangCombo()
        {
            return ProductDAL.GetSanPhamForNhapHangCombo();
        }

        // Thêm mới hoặc cập nhật sản phẩm theo schema đang có của bảng SanPham
        // sanPhamSchema: schema để xác định cột nào được phép lưu
        // input: dữ liệu đầu vào từ form
        public static void SaveProduct(DataTable sanPhamSchema, ProductSaveInput input)
        {
            string maSP = input.MaSP?.Trim();
            string tenSP = input.TenSP?.Trim();

            if (input.IsAdding && HasColumn(sanPhamSchema, "MaSP") && ProductDAL.ExistsMaSP(maSP))
                throw new InvalidOperationException("Mã sản phẩm đã tồn tại!");

            var cols = new List<string>();
            var prms = new List<SqlParameter>();

            if (HasColumn(sanPhamSchema, "MaSP"))
            {
                cols.Add("MaSP");
                prms.Add(new SqlParameter("@MaSP", maSP));
            }
            if (HasColumn(sanPhamSchema, "TenSP"))
            {
                cols.Add("TenSP");
                prms.Add(new SqlParameter("@TenSP", tenSP));
            }
            if (HasColumn(sanPhamSchema, "MaNCC"))
            {
                cols.Add("MaNCC");
                prms.Add(new SqlParameter("@MaNCC", string.IsNullOrWhiteSpace(input.MaNCC) ? (object)DBNull.Value : input.MaNCC.Trim()));
            }
            if (HasColumn(sanPhamSchema, "DVT"))
            {
                cols.Add("DVT");
                prms.Add(new SqlParameter("@DVT", string.IsNullOrWhiteSpace(input.DVT) ? (object)DBNull.Value : input.DVT.Trim()));
            }
          
            if (HasColumn(sanPhamSchema, "GiaNhap"))
            {
                cols.Add("GiaNhap");
                prms.Add(new SqlParameter("@GiaNhap", ParseDecimalOrDbNull(input.GiaNhapText)));
            }
            if (HasColumn(sanPhamSchema, "GiaBan"))
            {
                cols.Add("GiaBan");
                prms.Add(new SqlParameter("@GiaBan", ParseDecimalOrDbNull(input.GiaBanText)));
            }
            if (HasColumn(sanPhamSchema, "HanSuDung"))
            {
                cols.Add("HanSuDung");
                prms.Add(new SqlParameter("@HanSuDung", input.HanSuDung.Date));
            }

            if (HasColumn(sanPhamSchema, "MoTa"))
            {
                cols.Add("MoTa");
                prms.Add(new SqlParameter("@MoTa", string.IsNullOrWhiteSpace(input.MoTa) ? (object)DBNull.Value : input.MoTa));
            }

            if (HasColumn(sanPhamSchema, "LoaiSP"))
            {
                cols.Add("LoaiSP");
                prms.Add(new SqlParameter("@LoaiSP", string.IsNullOrWhiteSpace(input.LoaiSPComboText) ? (object)DBNull.Value : input.LoaiSPComboText.Trim()));
            }
            if (HasColumn(sanPhamSchema, "SoLuongTon"))
            {
                cols.Add("SoLuongTon");
                prms.Add(new SqlParameter("@SoLuongTon", ParseIntOrDbNull(input.TonKhoText)));
            }

            if (cols.Count == 0)
                throw new Exception("Không xác định được cột trong bảng SanPham để lưu.");

            if (input.IsAdding)
                ProductDAL.InsertDynamic(cols, prms.ToArray());
            else
                ProductDAL.UpdateDynamic(cols, prms.ToArray());
        }

        // Kiểm tra sản phẩm có bị tham chiếu ở bảng khác hay không trước khi xóa
        // maSP: mã sản phẩm cần xóa
        // errorMessage: nhận lý do nếu không xóa được
        public static bool CanDeleteProduct(string maSP, out string errorMessage)
        {
            errorMessage = null;
            if (ProductDAL.HasReferenceInTable("ChiTietPhieuNhap", maSP) ||
                ProductDAL.HasReferenceInTable("ChiTietHoaDon", maSP) ||
                ProductDAL.HasReferenceInTable("KhoHang", maSP))
            {
                errorMessage = "Không thể xóa vật tư này vì đã có dữ liệu liên quan!";
                return false;
            }
            return true;
        }

        // Xóa sản phẩm theo mã
        public static void DeleteProduct(string maSP)
        {
            ProductDAL.DeleteMaSP(maSP);
        }

        // Tìm cột đầu tiên phù hợp trong danh sách lựa chọn rồi thêm vào câu lệnh lưu
        private static void AddFirstAvailableColumn(List<string> cols, List<SqlParameter> prms, DataTable schema, object value, params (string Column, string Param)[] choices)
        {
            if (cols == null || prms == null || schema == null || choices == null)
                return;

            foreach (var choice in choices)
            {
                if (!HasColumn(schema, choice.Column))
                    continue;

                cols.Add(choice.Column);
                prms.Add(new SqlParameter(choice.Param, value ?? (object)DBNull.Value));
                return;
            }
        }

        // Chuyển chuỗi sang decimal, nếu rỗng hoặc sai định dạng thì trả DBNull
        private static object ParseDecimalOrDbNull(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return DBNull.Value;
            if (decimal.TryParse(s.Trim(), out decimal v))
                return v;
            return DBNull.Value;
        }

        // Chuyển chuỗi sang int, nếu rỗng hoặc sai định dạng thì trả DBNull
        private static object ParseIntOrDbNull(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return DBNull.Value;
            if (int.TryParse(s.Trim(), out int v))
                return v;
            return DBNull.Value;
        }
    }
}
