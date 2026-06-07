using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    public class CongNoKhachHangBLL
    {
        private readonly CongNoKhachHangDAL _dal = new CongNoKhachHangDAL();

        public DataTable GetDanhSachKhachHang()
        {
            try
            {
                return _dal.GetDanhSachKhachHang();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataRow GetThongTinKhachHang(string maKH)
        {
            try
            {
                return _dal.GetThongTinKhachHang(maKH);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable GetDanhSachNhanVien()
        {
            try
            {
                return _dal.GetDanhSachNhanVien();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable GetHoaDonConNo(string maKH)
        {
            if (string.IsNullOrWhiteSpace(maKH)) throw new Exception("Vui lòng chọn khách hàng");
            try
            {
                return _dal.GetHoaDonConNoTheoKH(maKH);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public DataTable GetTatCaHoaDonConNo()
        {
            try
            {
                return _dal.GetTatCaHoaDonConNo();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public decimal GetTongConNo(string maKH)
        {
            try
            {
                return _dal.GetTongConNoKhachHang(maKH);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

        public Tuple<bool, string> LapPhieuThuNo(PhieuThuNoDTO dto)
        {
            try
            {
                if (dto == null || string.IsNullOrWhiteSpace(dto.MaKH) || string.IsNullOrWhiteSpace(dto.MaNV) || string.IsNullOrWhiteSpace(dto.MaHD))
                    return Tuple.Create(false, "Vui lòng chọn đầy đủ thông tin");

                if (dto.SoTienThu <= 0)
                    return Tuple.Create(false, "Số tiền thu phải lớn hơn 0");

                decimal conNo = _dal.GetHoaDonConNoTheoKH(dto.MaKH).AsEnumerable().
                    Where(r => string.Equals(Convert.ToString(r["MaHD"]), dto.MaHD, StringComparison.OrdinalIgnoreCase))
                    .Select(r => r["ConNo"] == DBNull.Value ? 0m : Convert.ToDecimal(r["ConNo"]))
                    .FirstOrDefault();

                if (dto.SoTienThu > conNo)
                    return Tuple.Create(false, "Số tiền thu vượt quá công nợ");

                dto.MaPhieuThu = _dal.SinhMaPhieuThu();

                using (SqlConnection conn = new SqlConnection(DbHelper.ConnectionString))
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            bool insertOk = _dal.ThemPhieuThuNo(dto, trans);
                            bool updateOk = _dal.CapNhatTienKhachTra(dto.MaHD, dto.SoTienThu, trans);

                            if (!insertOk || !updateOk)
                            {
                                trans.Rollback();
                                return Tuple.Create(false, "Không thể lập phiếu thu");
                            }

                            trans.Commit();
                            return Tuple.Create(true, "Lập phiếu thu thành công");
                        }
                        catch (Exception ex)
                        {
                            try { trans.Rollback(); } catch { }
                            return Tuple.Create(false, ex.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return Tuple.Create(false, ex.Message);
            }
        }

        public Tuple<bool, string> XoaPhieuThu(string maPhieuThu, string maHD, decimal soTienThu)
        {
            if (string.IsNullOrWhiteSpace(maPhieuThu))
                return Tuple.Create(false, "Vui lòng chọn phiếu thu cần xóa");

            try
            {
                bool ok = _dal.XoaPhieuThuNo(maPhieuThu, maHD, soTienThu);
                return ok ? Tuple.Create(true, "Xóa phiếu thu thành công") : Tuple.Create(false, "Không thể xóa phiếu thu");
            }
            catch (Exception ex)
            {
                return Tuple.Create(false, ex.Message);
            }
        }

        public DataTable GetLichSuPhieuThu(string maKH)
        {
            try
            {
                return _dal.GetLichSuPhieuThuTheoKH(maKH);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }

    }
}
