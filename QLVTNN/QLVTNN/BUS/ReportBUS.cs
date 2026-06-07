using System.Data;
using QLVTNN.DAL;

namespace QLVTNN.BUS
{
    ///  Tầng nghiệp vụ báo cáo/thống kê. 
    public static class ReportBUS
    {
        public static DataTable GetHoaDonOrdered() => ReportDAL.GetHoaDonOrdered();

        public static DataTable GetChiTietHistoryWithSanPham() => ReportDAL.GetChiTietHistoryWithSanPham();

        public static DataTable GetChiTietWithNgayLap() => ReportDAL.GetChiTietWithNgayLap();

        public static DataTable GetPhieuNhapAll() => ReportDAL.GetPhieuNhapAll();

        public static DataTable GetSanPhamAll() => ReportDAL.GetSanPhamAll();

        public static DataTable GetCongNoTable() => ReportDAL.GetCongNoTable();
    }
}
