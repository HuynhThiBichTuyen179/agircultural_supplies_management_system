using System.Collections.Generic;
using System.Data;
using QLVTNN.DAL;
using QLVTNN.DTO;
using QLVTNN.Data.Entities;

namespace QLVTNN.BUS
{
    // Xử lý nghiệp vụ liên quan đến nhà cung cấp
    public static class SupplierBUS
    {
        // Lấy bảng nhà cung cấp để bind vào ComboBox hoặc DataGrid
        // keyword: từ khóa lọc theo tên nhà cung cấp, nếu có
        public static DataTable GetBindingTable(string keyword = null)
        {
            return SupplierDAL.SelectList(keyword);
        }

        // Chuyển dữ liệu nhà cung cấp từ DataTable sang List<NhaCungCap>
        // keyword: từ khóa lọc theo tên nhà cung cấp, nếu có
        public static List<NhaCungCap> GetList(string keyword = null)
        {
            DataTable dt = SupplierDAL.SelectList(keyword);
            var list = new List<NhaCungCap>();
            foreach (DataRow r in dt.Rows)
                list.Add(new NhaCungCap
                {
                    MaNCC = r["MaNCC"]?.ToString(),
                    TenNCC = r["TenNCC"]?.ToString(),
                    DienThoai = r["DienThoai"]?.ToString(),
                    DiaChi = r["DiaChi"]?.ToString()
                });
            return list;
        }

        // Thêm mới hoặc cập nhật nhà cung cấp, đồng thời kiểm tra trùng mã khi đang thêm
        // dto: đối tượng nhà cung cấp cần lưu
        // isAdding: true nếu là thêm mới, false nếu là sửa
        // errorMessage: nhận thông báo lỗi khi không lưu được
        public static bool TrySave(NhaCungCap dto, bool isAdding, out string errorMessage)
        {
            errorMessage = null;
            if (isAdding && SupplierDAL.ExistsMaNCC(dto.MaNCC))
            {
                errorMessage = "Mã nhà cung cấp đã tồn tại!";
                return false;
            }

            if (isAdding)
                SupplierDAL.Insert(dto);
            else
                SupplierDAL.Update(dto);
            return true;
        }

        // Xóa nhà cung cấp sau khi kiểm tra còn sản phẩm, phiếu nhập hoặc phiếu chi nợ liên quan
        // maNCC: mã nhà cung cấp cần xóa
        // errorMessage: nhận thông báo lý do nếu không xóa được
        public static bool TryDelete(string maNCC, out string errorMessage)
        {
            errorMessage = null;
            if (SupplierDAL.HasRelatedSanPham(maNCC))
            {
                errorMessage = "Không thể xóa nhà cung cấp này vì đã có Sản phẩm liên quan!";
                return false;
            }
            if (SupplierDAL.HasRelatedPhieuNhap(maNCC))
            {
                errorMessage = "Không thể xóa nhà cung cấp này vì đã có Phiếu nhập liên quan!";
                return false;
            }
            if (SupplierDAL.HasRelatedPhieuChiNo(maNCC))
            {
                errorMessage = "Không thể xóa nhà cung cấp này vì đã có Phiếu chi nợ liên quan!";
                return false;
            }

            SupplierDAL.Delete(maNCC);
            return true;
        }
    }
}
