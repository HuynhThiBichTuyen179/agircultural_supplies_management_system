namespace QLVTNN.DTO
{
    // Thông tin tài khoản phục vụ đăng nhập và phân quyền
    public class AccountDTO
    {
        // Tên đăng nhập
        public string TenTK { get; set; }
        // Mật khẩu đã lưu
        public string MatKhau { get; set; }
        // Quyền sử dụng hệ thống, ví dụ Admin hoặc User
        public string Quyen { get; set; }
        // Mã nhân viên gắn với tài khoản
        public string MaNV { get; set; }
        // Tên nhân viên để hiển thị
        public string TenNV { get; set; }
    }
}
