using QuanLyThuVien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVien.Controllers
{
    public class ChiTietSachControllers
    {
        private const string TABLE = "CHITIETSACH";

        public DataTable HienThiDanhMuc(string MaSach)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["MaSach"].ToString().Contains(MaSach));

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }
        public DataTable HienThiChungTu(string MaSach)
        {
            var dt = DB_Connect.Load(TABLE);
            var result = dt.AsEnumerable()
                .Where(r => r["MaSach"].ToString().Contains(MaSach) && r["TinhTrangMuon"].ToString().Trim() == "Trống");

            return result.Any() ? result.CopyToDataTable() : new DataTable();
        }

        // Thêm mới
        public void Them(string MaCuon, string MaSach, string KeSach, string TinhTrangSach)
        {
            DB_Connect.Insert(TABLE, new Dictionary<string, object>()
            {
                { "MaCuon", MaCuon },
                { "MaSach", MaSach },
                { "KeSach", KeSach },
                { "TinhTrangSach", TinhTrangSach },
                { "TinhTrangMuon", "Trống" }
            });
        }

        // Sửa
        public void Sua(string MaCuon,string KeSach, string TinhTrangSach)
        {
            DB_Connect.Update(TABLE, "MaCuon", MaCuon, new Dictionary<string, object>()
            {
                { "KeSach", KeSach },
                { "TinhTrangSach", TinhTrangSach }
            });
        }
        public void SuaTrangThai(string MaCuon, string TinhTrangMuon)
        {
            DB_Connect.Update(TABLE, "MaCuon", MaCuon, new Dictionary<string, object>()
            {
                { "TinhTrangMuon", TinhTrangMuon }
            });
        }
        public void SuaTrangThaiSachKhiTra(string SOPHIEU, string MACUON, string TINHTRANGSACHKHIMUON,decimal SOTIENPHAT)
        {
            DB_Connect.Update(TABLE, "MaCuon", MACUON, new Dictionary<string, object>()
            {
                { "TinhTrangMuon", "Trống" },
                { "TinhTrangSach", TINHTRANGSACHKHIMUON }
            });

            DB_Connect.Update(
            "CHITIETPHIEU",

            new Dictionary<string, object>()
            {
                { "SOPHIEU", SOPHIEU },
                { "MACUON",  MACUON }
            },

            new Dictionary<string, object>()
            {
                { "TINHTRANGSACHKHIMUON", TINHTRANGSACHKHIMUON },
                { "SOTIENPHAT", SOTIENPHAT }
            }
        );

        }
        // Xóa
        public void Xoa(string MaCuon)
        {
            DB_Connect.Delete(TABLE, "MaCuon", MaCuon);
        }

        // Kiểm tra tồn tại
        public int KiemTraDuLieuTonTai(string MaCuon)
        {
            var dt = DB_Connect.Load(TABLE);
            bool exists = dt.AsEnumerable()
                .Any(r => r["MaCuon"].ToString() == MaCuon);

            return exists ? 0 : 1;
        }
        public int KiemTraTonTaiTrongPhieuNhapTra(string MaCuon)
        {
            var dt = DB_Connect.Load("CHITIETPHIEU");
            bool exists = dt.AsEnumerable()
                .Any(r => r["MaCuon"].ToString() == MaCuon);

            return exists ? 0 : 1;
        }
    }
}
