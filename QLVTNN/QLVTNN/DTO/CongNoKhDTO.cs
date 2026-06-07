using System;

namespace QLVTNN.DTO
{
    // Thông tin tổng hợp công nợ khách hàng
    public class CongNoKhDTO
    {
        // Mã phiếu thu
        public string MaPT { get; set; }
        // Ngày thu tiền
        public DateTime NgayThu { get; set; }
        // Mã hóa đơn liên quan
        public string MaHD { get; set; }
        // Mã khách hàng
        public string MaKH { get; set; }
        // Tên khách hàng
        public string TenKH { get; set; }
        // Số điện thoại khách hàng
        public string DienThoai { get; set; }
        // Địa chỉ khách hàng
        public string DiaChi { get; set; }
        // Mã nhân viên xử lý
        public string MaNV { get; set; }
        // Tên nhân viên xử lý
        public string TenNV { get; set; }
        // Số tiền còn nợ
        public decimal TienNo { get; set; }
        // Số tiền đã thu
        public decimal TienThu { get; set; }
        // Số dư còn lại sau khi thu
        public decimal ConLai { get; set; }
        // Ghi chú kèm theo
        public string GhiChu { get; set; }
    }
}
