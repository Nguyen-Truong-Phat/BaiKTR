using System;
using System.Collections.Generic;
using System.Linq; // Quan trọng để dùng LINQ

namespace DAL
{
    public class DAL_XetNghiem
    {
        // Khởi tạo Context để quản lý dữ liệu
        // Nếu tên Context của bạn khác (ví dụ: QLXetNghiemContext), hãy đổi lại dòng dưới
        Model1 db = new Model1();

        // 1. Lấy danh sách nhân viên
        public List<NHANVIEN> GetAllNhanVien()
        {
            // Tương đương SELECT * FROM NHANVIEN
            return db.NHANVIENs.ToList();
        }

        // 2. Lấy danh sách công ty
        public List<CONGTY> GetAllCongTy()
        {
            return db.CONGTies.ToList();
        }

        // 3. Tìm nhân viên theo ID
        public NHANVIEN GetNhanVienByID(string id)
        {
            // Tương đương SELECT ... WHERE ID = id
            return db.NHANVIENs.FirstOrDefault(nv => nv.ID == id);
        }

        // 4. Thêm nhân viên
        public bool ThemNhanVien(NHANVIEN nv)
        {
            try
            {
                db.NHANVIENs.Add(nv);
                db.SaveChanges(); // Lưu thay đổi xuống SQL
                return true;
            }
            catch
            {
                return false;
            }
        }

        // 5. Cập nhật nhân viên
        public bool CapNhatNhanVien(NHANVIEN nvMoi)
        {
            try
            {
                // Bước 1: Tìm nhân viên cũ trong DB
                var nvCu = db.NHANVIENs.FirstOrDefault(x => x.ID == nvMoi.ID);

                if (nvCu != null)
                {
                    // Bước 2: Gán dữ liệu mới vào
                    nvCu.HoTen = nvMoi.HoTen;
                    nvCu.SoLanXN = nvMoi.SoLanXN;
                    nvCu.AmTinh = nvMoi.AmTinh;
                    nvCu.MaCty = nvMoi.MaCty;

                    // Bước 3: Lưu lại
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // 6. Lấy danh sách Dương tính (F1)
        public List<NHANVIEN> GetDuongTinh()
        {
            // Lấy những người có AmTinh = false
            return db.NHANVIENs.Where(nv => nv.AmTinh == false).ToList();
        }

        // 7. Lấy công ty đủ yêu cầu (F2)
        // Yêu cầu: Số nhân viên đã test (Count ID) >= SLNV của công ty
        public List<string> GetCongTyDuYC()
        {
            // Dùng LINQ Join và Group
            var query = from c in db.CONGTies
                        join n in db.NHANVIENs on c.MaCty equals n.MaCty
                        group n by new { c.MaCty, c.TenCty, c.SLNV } into g
                        where g.Count() >= g.Key.SLNV
                        select g.Key.TenCty;

            return query.ToList();
        }
        public List<NHANVIEN> GetNhanVienDuongTinh()
        {
            // False nghĩa là Dương tính theo đề bài
            return db.NHANVIENs.Where(nv => nv.AmTinh == false).ToList();
        }

        // 4.2 Lấy tên các công ty đã test đủ số lượng yêu cầu [cite: 247-250]
        public List<string> GetCongTyDuYeuCau()
        {
            // Logic: Join bảng CONGTY và NHANVIEN -> Group theo công ty -> Đếm số nhân viên -> So sánh với SLNV
            var query = from c in db.CONGTies
                        join n in db.NHANVIENs on c.MaCty equals n.MaCty into nhom
                        where nhom.Count() >= c.SLNV
                        select c.TenCty;

            return query.ToList();
        }
        public List<NHANVIEN> GetNhanVienByMaCty(string maCty)
        {
            return db.NHANVIENs.Where(x => x.MaCty == maCty).ToList();
        }
    }
}