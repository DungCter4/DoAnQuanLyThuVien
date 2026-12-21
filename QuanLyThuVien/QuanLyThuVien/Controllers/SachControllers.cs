using QuanLyThuVien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyThuVien.Controllers
{
    public class SachControllers
    {
        private const string TABLE = "SACH";

        // Hiển thị sách theo tên
        public DataTable HienThi(string tensach)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["TENSACH"].ToString().Contains(tensach));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Tìm kiếm theo tên sách
        public DataTable TimKiem(string TENSACH)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["TENSACH"].ToString().Contains(TENSACH));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Tìm kiếm tên sách theo MASACH
        public DataTable TimKiem2(string MASACH)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["MASACH"].ToString().Contains(MASACH));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Thêm sách mới
        public void Them(string MASACH, string TENSACH, string TENTACGIA, string NHAXB, string CHUDE, decimal SOLUONG, decimal DONGIA, decimal NAMXB, string GHICHU)
        {
            DB_Connect.Insert(TABLE, new Dictionary<string, object>()
            {
                { "MASACH", MASACH },
                { "TENSACH", TENSACH },
                { "TENTACGIA", TENTACGIA },
                { "NHAXB", NHAXB },
                { "CHUDE", CHUDE },
                { "SOLUONG", SOLUONG },
                { "DONGIA", DONGIA },
                { "NAMXB", NAMXB },
                { "GHICHU", GHICHU }
            });
        }

        // Sửa sách
        public void Sua(string MASACH, string MASACH2, string TENSACH, string TENTACGIA, string NHAXB, string CHUDE, decimal SOLUONG, decimal DONGIA, decimal NAMXB, string GHICHU)
        {
            DB_Connect.Update(TABLE, "MASACH", MASACH2, new Dictionary<string, object>()
            {
                { "MASACH", MASACH },
                { "TENSACH", TENSACH },
                { "TENTACGIA", TENTACGIA },
                { "NHAXB", NHAXB },
                { "CHUDE", CHUDE },
                { "SOLUONG", SOLUONG },
                { "DONGIA", DONGIA },
                { "NAMXB", NAMXB },
                { "GHICHU", GHICHU }
            });
        }
        public void SuaSoLuong(string MASACH,  decimal SOLUONG)
        {
            DB_Connect.Update(TABLE, "MASACH", MASACH, new Dictionary<string, object>()
            {
                { "SOLUONG", SOLUONG }
            });
        }
        // Xóa sách
        public void Xoa(string MASACH)
        {
            DB_Connect.Delete(TABLE, "MASACH", MASACH);
        }

        // Kiểm tra sách tồn tại
        public int KiemTraDuLieuTonTai(string MASACH)
        {
            var dt = DB_Connect.Load(TABLE);
            bool exists = dt.AsEnumerable()
                .Any(r => r["MASACH"].ToString() == MASACH);

            return exists ? 0 : 1;
        }
    }
}
