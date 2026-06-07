using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    // Xử lý nghiệp vụ đăng nhập và xác thực tài khoản
    public static class AuthBUS
    {
        // Kiểm tra thông tin đăng nhập và trả về kết quả xác thực
        // username: tên đăng nhập người dùng nhập vào
        // password: mật khẩu người dùng nhập vào
        // Trả về DTO chứa trạng thái đăng nhập và thông tin đi kèm
        public static LoginResultDTO Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return new LoginResultDTO { Success = false };

            return AuthDAL.Authenticate(username.Trim(), password.Trim());
        }
    }
}
