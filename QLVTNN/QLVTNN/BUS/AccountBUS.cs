using System.Collections.Generic;
using System.Data;
using QLVTNN.DAL;
using QLVTNN.DTO;

namespace QLVTNN.BUS
{
    public static class AccountBUS
    {
        public static DataTable GetBindingTable()
        {
            return AccountDAL.SelectListWithTenNV();
        }

        public static DataTable SearchBindingTable(string keyword)
        {
            return AccountDAL.SearchByTenNVOrTenTK(keyword ?? "");
        }

        public static List<AccountDTO> GetList()
        {
            DataTable dt = AccountDAL.SelectListWithTenNV();
            return MapAccounts(dt);
        }

        public static List<AccountDTO> Search(string keyword)
        {
            DataTable dt = AccountDAL.SearchByTenNVOrTenTK(keyword ?? "");
            return MapAccounts(dt);
        }

        private static List<AccountDTO> MapAccounts(DataTable dt)
        {
            var list = new List<AccountDTO>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new AccountDTO
                {
                    TenTK = r["TenTK"]?.ToString(),
                    MatKhau = r["MatKhau"]?.ToString(),
                    Quyen = r["Quyen"]?.ToString(),
                    MaNV = r["MaNV"]?.ToString(),
                    TenNV = r["TenNV"]?.ToString()
                });
            }
            return list;
        }

        public static bool TrySave(AccountDTO dto, bool isAdding, out string errorMessage)
        {
            errorMessage = null;
            if (!AccountDAL.NhanVienExists(dto.MaNV))
            {
                errorMessage = $"Mã nhân viên '{dto.MaNV}' không tồn tại trong hệ thống!\nBảng TàiKhoan yêu cầu khóa ngoại tới bảng NhanVien.\nVui lòng vào mục Quản lý nhân viên để thêm nhân viên '{dto.MaNV}' này trước khi tạo tài khoản cho họ.";
                return false;
            }

            if (isAdding && AccountDAL.TenTKExists(dto.TenTK))
            {
                errorMessage = "Tên tài khoản này đã tồn tại!";
                return false;
            }

            if (isAdding)
                AccountDAL.Insert(dto.TenTK, dto.MatKhau, dto.Quyen, dto.MaNV);
            else
                AccountDAL.Update(dto.TenTK, dto.MatKhau, dto.Quyen, dto.MaNV);
            return true;
        }

        public static void Delete(string tenTK)
        {
            AccountDAL.Delete(tenTK);
        }
    }
}
