using System;

namespace QLVTNN
{
    // Lưu thông tin người dùng hiện tại sau khi đăng nhập thành công
    public static class Session
    {
        // Tên đăng nhập đang dùng
        public static string Username { get; set; } = "";
        // Mã nhân viên gắn với tài khoản hiện tại
        public static string MaNV { get; set; } = "";
        // Tên nhân viên đang đăng nhập
        public static string TenNV { get; set; } = "";
        // Quyền hiện tại, ví dụ Admin hoặc Nhân viên
        public static string Quyen { get; set; } = "";

        // Chuỗi quyền dùng thống nhất trong toàn project
        public const string QUYEN_ADMIN = "Admin";
        public const string QUYEN_NV = "Nhân viên";

        // Kiểm tra nhanh người dùng hiện tại có phải admin hay không
        public static bool IsAdmin
            => string.Equals(Quyen, QUYEN_ADMIN, StringComparison.OrdinalIgnoreCase);

        // Xóa toàn bộ thông tin phiên đăng nhập
        public static void Clear()
        {
            Username = "";
            MaNV = "";
            TenNV = "";
            Quyen = "";
        }
    }
}
