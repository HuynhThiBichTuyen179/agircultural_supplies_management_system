using System.Collections.Generic;
using System.Data;
using QLVTNN.DAL;
using QLVTNN.DTO;
using QLVTNN.Data.Entities;

namespace QLVTNN.BUS
{
    // Xử lý nghiệp vụ liên quan đến khách hàng
    public static class CustomerBUS
    {
        // Lấy bảng khách hàng để bind vào ComboBox hoặc DataGrid
        // keyword: từ khóa lọc theo tên khách hàng, nếu có
        public static DataTable GetBindingTable(string keyword = null)
        {
            return CustomerDAL.SelectList(keyword);
        }

        // Chuyển dữ liệu khách hàng từ DataTable sang List<KhachHang>
        // keyword: từ khóa lọc theo tên khách hàng, nếu có
        public static List<KhachHang> GetList(string keyword = null)
        {
            DataTable dt = CustomerDAL.SelectList(keyword);
            var list = new List<KhachHang>();
            foreach (DataRow r in dt.Rows)
                list.Add(new KhachHang
                {
                    MaKH = r["MaKH"]?.ToString(),
                    TenKH = r["TenKH"]?.ToString(),
                    DienThoai = r["DienThoai"]?.ToString(),
                    DiaChi = r["DiaChi"]?.ToString()
                });
            return list;
        }

        // Thêm mới hoặc cập nhật khách hàng, đồng thời kiểm tra trùng mã khi đang thêm
        // dto: đối tượng khách hàng cần lưu
        // isAdding: true nếu là thêm mới, false nếu là sửa
        // errorMessage: nhận thông báo lỗi khi không lưu được
        public static bool TrySave(KhachHang dto, bool isAdding, out string errorMessage)
        {
            errorMessage = null;
            if (isAdding && CustomerDAL.ExistsMaKH(dto.MaKH))
            {
                errorMessage = "Mã khách hàng đã tồn tại!";
                return false;
            }

            if (isAdding)
                CustomerDAL.Insert(dto);
            else
                CustomerDAL.Update(dto);
            return true;
        }

        // Xóa khách hàng sau khi kiểm tra không còn hóa đơn hay phiếu thu nợ liên quan
        // maKH: mã khách hàng cần xóa
        // errorMessage: nhận thông báo lý do nếu không xóa được
        public static bool TryDelete(string maKH, out string errorMessage)
        {
            errorMessage = null;
            if (CustomerDAL.HasRelatedHoaDon(maKH))
            {
                errorMessage = "Không thể xóa khách hàng này vì đã có Hóa đơn liên quan!";
                return false;
            }
            if (CustomerDAL.HasRelatedPhieuThuNo(maKH))
            {
                errorMessage = "Không thể xóa khách hàng này vì đã có Phiếu thu nợ liên quan!";
                return false;
            }

            CustomerDAL.Delete(maKH);
            return true;
        }
    }
}
