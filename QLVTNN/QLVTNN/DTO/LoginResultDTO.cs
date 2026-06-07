namespace QLVTNN.DTO
{

    /// LoginResultDTO - DTO kết quả đăng nhập
    public class LoginResultDTO
    {
        
        public bool Success { get; set; }
        
        public string MaNV { get; set; }
        
        public string Quyen { get; set; }
        
        public string TenNV { get; set; }
    }
}
