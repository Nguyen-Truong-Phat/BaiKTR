using System.Collections.Generic;
using DAL; // Reference DAL

namespace BUS
{
    public class BUS_XetNghiem
    {
        DAL_XetNghiem dal = new DAL_XetNghiem();

        public List<NHANVIEN> GetAllNhanVien() => dal.GetAllNhanVien();

        public List<CONGTY> GetAllCongTy() => dal.GetAllCongTy();

        public NHANVIEN TimNhanVien(string id) => dal.GetNhanVienByID(id);

        // Logic kiểm tra ID giữ nguyên [cite: 148-150]
        public string KiemTraID(string id)
        {
            if (id.Length != 9 && id.Length != 12)
                return "Vui lòng nhập CCCD hoặc CMND (9 hoặc 12 số)";

            long n;
            if (!long.TryParse(id, out n))
                return "ID chỉ là các kí tự số";

            return "OK";
        }

        public bool ThemNhanVien(NHANVIEN nv) => dal.ThemNhanVien(nv);

        public bool CapNhatNhanVien(NHANVIEN nv) => dal.CapNhatNhanVien(nv);

        public List<NHANVIEN> GetDSDuongTinh() => dal.GetDuongTinh();

        public List<string> GetCongTyDuYC() => dal.GetCongTyDuYC();

        public List<NHANVIEN> LayDSDuongTinh()
        {
            return dal.GetNhanVienDuongTinh();
        }

        public List<string> LayDSCongTyDuYC()
        {
            return dal.GetCongTyDuYeuCau();
        }
        public List<NHANVIEN> LayNhanVienTheoCongTy(string maCty)
        {
            return dal.GetNhanVienByMaCty(maCty);
        }
    }
}