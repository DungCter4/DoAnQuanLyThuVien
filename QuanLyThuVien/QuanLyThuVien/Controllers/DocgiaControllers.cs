using QuanLyThuVien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyThuVien.Controllers
{
    public class DocgiaControllers
    {
        private const string TABLE = "DOCGIA";

        // Hiển thị theo tên
        public DataTable HienThi(string hoten)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["HOTEN"].ToString().Contains(hoten));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Tìm kiếm theo tên
        public DataTable TimKiem(string HOTEN)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["HOTEN"].ToString().Contains(HOTEN));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Thêm độc giả
        public void Them(string MADOCGIA, string HOTEN, string GIOITINH, string DIACHI, string DOITUONGDOCGIA, string GHICHU)
        {
            DB_Connect.Insert(TABLE, new Dictionary<string, object>()
            {
                { "MADOCGIA", MADOCGIA },
                { "HOTEN", HOTEN },
                { "GIOITINH", GIOITINH },
                { "DIACHI", DIACHI },
                { "DOITUONGDOCGIA", DOITUONGDOCGIA },
                { "GHICHU", GHICHU }
            });
        }

        // Sửa thông tin độc giả
        public void Sua(string MADOCGIA, string MADOCGIA2, string HOTEN, string GIOITINH, string DIACHI, string DOITUONGDOCGIA, string GHICHU)
        {
            DB_Connect.Update(TABLE, "MADOCGIA", MADOCGIA2, new Dictionary<string, object>()
            {
                { "MADOCGIA", MADOCGIA },
                { "HOTEN", HOTEN },
                { "GIOITINH", GIOITINH },
                { "DIACHI", DIACHI },
                { "DOITUONGDOCGIA", DOITUONGDOCGIA },
                { "GHICHU", GHICHU }
            });
        }

        // Xóa độc giả
        public void Xoa(string MADOCGIA)
        {
            DB_Connect.Delete(TABLE, "MADOCGIA", MADOCGIA);
        }

        // Kiểm tra dữ liệu tồn tại
        public int KiemTraDuLieuTonTai(string MADOCGIA)
        {
            var dt = DB_Connect.Load(TABLE);
            bool exists = dt.AsEnumerable()
                .Any(r => r["MADOCGIA"].ToString() == MADOCGIA);

            return exists ? 0 : 1;
        }
    }
}
