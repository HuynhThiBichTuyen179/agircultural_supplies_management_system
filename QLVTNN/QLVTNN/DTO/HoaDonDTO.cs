using System;
using System.Collections.Generic;

namespace QLVTNN.DTO
{
    // Thông tin hóa đơn gồm phần đầu và danh sách chi tiết
    public class HoaDonDTO
    {
        // Mã hóa đơn
        public string MaHD { get; set; }
        // Ngày lập hóa đơn
        public DateTime NgayLap { get; set; }
        // Danh sách dòng chi tiết của hóa đơn
        public List<ChiTietHoaDonDTO> ChiTietHoaDons { get; set; }

        // Khởi tạo hóa đơn rỗng và mặc định ngày lập là hiện tại
        public HoaDonDTO()
        {
            ChiTietHoaDons = new List<ChiTietHoaDonDTO>();
            NgayLap = DateTime.Now;
        }
    }
}
