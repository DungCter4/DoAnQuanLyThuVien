using QuanLyThuVien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyThuVien.Controllers
{
    public class TaiKhoanNhanVienControllers
    {
        private const string TABLE = "TAIKHOAN_NHANVIEN";

        // Đăng nhập
        public DataTable DangNhap(string MaTK_NV, string MatKhau)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["MANHANVIEN"].ToString() == MaTK_NV
                         && r["MATKHAU"].ToString() == MatKhau);

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }
        
        // Thông tin cá nhân
        public DataTable ThongTinCaNhan(string MaTK_NV)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["MANHANVIEN"].ToString() == MaTK_NV);

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Tìm theo họ tên
        public DataTable HienThi(string HOTEN)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["HOTEN"].ToString().Contains(HOTEN));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Tìm kiếm
        public DataTable TimKiem(string TenTK_NV)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["HOTEN"].ToString().Contains(TenTK_NV));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Thêm nhân viên
        public void Them(string MANHANVIEN, string HOTEN, string MATKHAU, string NAMSINH, string GIOITINH, string SDT, string GHICHU)
        {
            DB_Connect.Insert(TABLE, new Dictionary<string, object>()
            {
                { "MANHANVIEN", MANHANVIEN },
                { "HOTEN", HOTEN },
                { "MATKHAU", MATKHAU },
                { "NAMSINH", NAMSINH },
                { "GIOITINH", GIOITINH },
                { "SDT", SDT },
                { "GHICHU", GHICHU },
                { "QUYEN", "NHANVIEN" }
            });
        }

        // Sửa thông tin nhân viên
        public void Sua(string MANHANVIEN, string MANHANVIEN2, string HOTEN, string MATKHAU, string NAMSINH, string GIOITINH, string SDT, string GHICHU)
        {
            DB_Connect.Update(TABLE, "MANHANVIEN", MANHANVIEN2,
                new Dictionary<string, object>()
                {
                    { "MANHANVIEN", MANHANVIEN },
                    { "HOTEN", HOTEN },
                    { "MATKHAU", MATKHAU },
                    { "NAMSINH", NAMSINH },
                    { "GIOITINH", GIOITINH },
                    { "SDT", SDT },
                    { "GHICHU", GHICHU }
                });
        }

        // Xóa nhân viên
        public void Xoa(string MaTK_NV)
        {
            DB_Connect.Delete(TABLE, "MANHANVIEN", MaTK_NV);
        }

        // Kiểm tra mã nhân viên tồn tại
        public int KiemTraDuLieuTonTai(string MaTK_NV)
        {
            var dt = DB_Connect.Load(TABLE);
            bool exists = dt.AsEnumerable()
                .Any(r => r["MANHANVIEN"].ToString() == MaTK_NV);

            return exists ? 0 : 1;
        }

        // Đổi mật khẩu
        public void DoiMatKhau(string MaTK_NV, string MatKhau)
        {
            DB_Connect.Update(TABLE, "MANHANVIEN", MaTK_NV,
                new Dictionary<string, object>()
                {
                    { "MATKHAU", MatKhau }
                });
        }

        // Lấy mật khẩu
        public DataTable MatKhau(string MaTK_NV)
        {
            var dt = DB_Connect.Load(TABLE);

            var result = dt.AsEnumerable()
                .Where(r => r["MANHANVIEN"].ToString() == MaTK_NV)
                .Select(r => new
                {
                    MATKHAU = r["MATKHAU"]
                });

            if (!result.Any())
                return new DataTable();

            // Convert Anonymus → DataTable
            DataTable t = new DataTable();
            t.Columns.Add("MATKHAU");

            foreach (var item in result)
                t.Rows.Add(item.MATKHAU);

            return t;
        }
    }
}
