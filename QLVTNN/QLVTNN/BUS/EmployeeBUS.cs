using System.Collections.Generic;
using System.Data;
using QLVTNN.DAL;
using QLVTNN.DTO;
using QLVTNN.Data.Entities;


namespace QLVTNN.BUS
{
    // Xử lý nghiệp vụ liên quan đến nhân viên
    public static class EmployeeBUS
    {
        // Lấy bảng nhân viên để bind vào ComboBox, DataGrid hoặc các control hiển thị danh sách
        public static DataTable GetBindingTable()
        {
            return EmployeeDAL.SelectList();
        }

        // Chuyển dữ liệu nhân viên từ DataTable sang List<NhanVien> để dùng theo kiểu object
        public static List<NhanVien> GetList()
        {
            DataTable dt = EmployeeDAL.SelectList();
            var list = new List<NhanVien>();
            foreach (DataRow r in dt.Rows)
                list.Add(new NhanVien
                {
                    MaNV = r["MaNV"]?.ToString(),
                    TenNV = r["TenNV"]?.ToString(),
                    DienThoai = r["DienThoai"]?.ToString(),
                    DiaChi = r["DiaChi"]?.ToString()
                });
            return list;
        }

        // Lấy danh sách tài khoản gắn với một nhân viên theo mã nhân viên
        // maNV: mã nhân viên cần tra cứu
        public static DataTable GetTaiKhoanByMaNV(string maNV)
        {
            return EmployeeDAL.GetTaiKhoanByMaNV(maNV);
        }

        // Xóa nhân viên và dọn luôn dữ liệu tài khoản liên quan để tránh dữ liệu mồ côi
        // maNV: mã nhân viên cần xóa
        public static void DeleteNhanVienAndTaiKhoan(string maNV)
        {
            EmployeeDAL.DeleteNhanVienAndTaiKhoan(maNV);
        }

        // Thêm mới hoặc cập nhật nhân viên, đồng thời kiểm tra trùng mã khi đang thêm
        // maNV: mã nhân viên
        // tenNV: tên nhân viên
        // dienThoai: số điện thoại liên hệ
        // diaChi: địa chỉ
        // isAdding: true nếu đang thêm mới, false nếu đang sửa
        // errorMessage: thông báo lỗi khi không lưu được
        // Trả về true nếu lưu thành công, ngược lại trả về false
        public static bool TrySave(string maNV, string tenNV, string dienThoai, string diaChi, bool isAdding, out string errorMessage)
        {
            errorMessage = null;
            if (isAdding && EmployeeDAL.ExistsMaNV(maNV))
            {
                errorMessage = "Mã nhân viên này đã tồn tại!";
                return false;
            }

            if (isAdding)
                EmployeeDAL.Insert(maNV, tenNV, dienThoai, diaChi);
            else
                EmployeeDAL.Update(maNV, tenNV, dienThoai, diaChi);
            return true;
        }
    }
}
