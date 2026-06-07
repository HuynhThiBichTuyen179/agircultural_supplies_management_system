using System;

namespace QLVTNN.DTO
{
    // Thông tin tổng hợp công nợ nhà cung cấp
    public class CongNoNccDTO
    {
        // Mã phiếu nhập
        public string MaPN { get; set; }
        // Mã phiếu chi
        public string MaPC { get; set; }
        // Mã nhà cung cấp
        public string MaNCC { get; set; }
        // Tên nhà cung cấp
        public string TenNCC { get; set; }
        // Số điện thoại nhà cung cấp
        public string DienThoai { get; set; }
        // Địa chỉ nhà cung cấp
        public string DiaChi { get; set; }
        // Mã nhân viên xử lý
        public string MaNV { get; set; }
        // Tên nhân viên xử lý
        public string TenNV { get; set; }
        // Số tiền còn nợ
        public decimal TienNo { get; set; }
        // Số tiền đã chi
        public decimal TienChi { get; set; }
        // Số dư còn lại sau khi chi
        public decimal ConLai { get; set; }
        // Ngày chi nợ
        public DateTime NgayChi { get; set; }
        // Ghi chú kèm theo
        public string GhiChu { get; set; }
        // Chuỗi lịch sử chi để hiển thị chi tiết
        public string LichSuChi { get; set; }
    }
}
