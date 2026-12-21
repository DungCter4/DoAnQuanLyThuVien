using QuanLyThuVien.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace QuanLyThuVien.Controllers
{
    public class MuonSachControllers
    {
        private const string PHIEUMUONTRA = "PHIEUMUONTRA";
        private const string CHITIETPHIEU = "CHITIETPHIEU";
        // Đếm số lượng sách độc giả đang mượn mà chưa trả
        public int DemSachDangMuon(string MADOCGIA)
        {
            var dtPMT = DB_Connect.Load(PHIEUMUONTRA);
            var dtCT = DB_Connect.Load(CHITIETPHIEU);

            // Lấy danh sách phiếu mượn của độc giả còn đang mượn (TINHTRANGKETTHUC = 0)
            var phieuDangMuon = dtPMT.AsEnumerable()
                .Where(r => r["MADOCGIA"].ToString() == MADOCGIA
                            && r["TINHTRANGKETTHUC"].ToString() == "0")
                .Select(r => r["SOPHIEU"].ToString())
                .ToList();

            if (!phieuDangMuon.Any())
                return 0;

            // Lấy tổng số lượng sách từ các phiếu trên
            var tong = dtCT.AsEnumerable()
                .Where(r => phieuDangMuon.Contains(r["SOPHIEU"].ToString()))
                .Sum(r => Convert.ToInt32(r["SOLUONG"]));

            return tong;
        }
        // Đếm sách đang mượn của độc giả nhưng loại trừ một số phiếu
        public int DemSachDangMuon_LoaiTru(string MADOCGIA, string SOPHIEU_LoaiTru)
        {
            var dtPMT = DB_Connect.Load(PHIEUMUONTRA);
            var dtCT = DB_Connect.Load(CHITIETPHIEU);

            // Lấy danh sách phiếu mượn đang mở của độc giả, ngoại trừ phiếu cần loại trừ
            var phieuDangMuon = dtPMT.AsEnumerable()
                .Where(r => r["MADOCGIA"].ToString() == MADOCGIA
                            && r["TINHTRANGKETTHUC"].ToString() == "0"
                            && r["SOPHIEU"].ToString() != SOPHIEU_LoaiTru)
                .Select(r => r["SOPHIEU"].ToString())
                .ToList();

            if (!phieuDangMuon.Any())
                return 0;

            // Tổng số lượng sách từ các phiếu còn lại
            var tong = dtCT.AsEnumerable()
                .Where(r => phieuDangMuon.Contains(r["SOPHIEU"].ToString()))
                .Sum(r => Convert.ToInt32(r["SOLUONG"]));

            return tong;
        }

        // Hiển thị phiếu mượn theo ngày và trạng thái
        public DataTable HienThiPHIEUMUONTRA(string NGAYLAPFrom,string NGAYLAPTO, string status)
        {
            var dtPMT = DB_Connect.Load(PHIEUMUONTRA);
            var dtNV = DB_Connect.Load("TAIKHOAN_NHANVIEN");
            var dtDG = DB_Connect.Load("DOCGIA");

            var dtResult = new DataTable();
            dtResult.Columns.Add("SOPHIEU");
            dtResult.Columns.Add("NGAYLAP");
            dtResult.Columns.Add("MADOCGIA");
            dtResult.Columns.Add("HOTEN_DOCGIA");
            dtResult.Columns.Add("MANHANVIEN");
            dtResult.Columns.Add("HOTEN_NHANVIEN");
            dtResult.Columns.Add("NGAYHENTRA");
            dtResult.Columns.Add("TINHTRANGKETTHUC");
            dtResult.Columns.Add("GHICHU");

            var query = from a in dtPMT.AsEnumerable()
                        join b in dtNV.AsEnumerable() on a["MANHANVIEN"] equals b["MANHANVIEN"]
                        join c in dtDG.AsEnumerable() on a["MADOCGIA"] equals c["MADOCGIA"]
                        where DateTime.Parse(a["NGAYLAP"].ToString()) >= DateTime.Parse(NGAYLAPFrom) && DateTime.Parse(a["NGAYLAP"].ToString()) <= DateTime.Parse(NGAYLAPTO)
                        select new
                        {
                            SOPHIEU = a["SOPHIEU"],
                            NGAYLAP = a["NGAYLAP"],
                            MADOCGIA = a["MADOCGIA"],
                            HOTEN_DOCGIA = c["HOTEN"],
                            MANHANVIEN = a["MANHANVIEN"],
                            HOTEN_NHANVIEN = b["HOTEN"],
                            NGAYHENTRA = a["NGAYHENTRA"],
                            TINHTRANGKETTHUC = a["TINHTRANGKETTHUC"],
                            GHICHU = a["GHICHU"]
                        };

            if (status == "1")
                query = query.Where(r => r.TINHTRANGKETTHUC.ToString() == "0");

            foreach (var r in query)
            {
                dtResult.Rows.Add(r.SOPHIEU, r.NGAYLAP, r.MADOCGIA, r.HOTEN_DOCGIA, r.MANHANVIEN, r.HOTEN_NHANVIEN, r.NGAYHENTRA, r.TINHTRANGKETTHUC, r.GHICHU);
            }

            return dtResult;
        }


        // Hiển thị chi tiết phiếu
        public DataTable HienThiCHITIETPHIEU(string SOPHIEU)
        {
            var dtCT = DB_Connect.Load(CHITIETPHIEU);
            var dtSach = DB_Connect.Load("SACH");

            var dtResult = new DataTable();
            dtResult.Columns.Add("SOPHIEU");
            dtResult.Columns.Add("MACUON");
            dtResult.Columns.Add("MASACH");
            dtResult.Columns.Add("TENSACH");
            dtResult.Columns.Add("SOLUONG");
            dtResult.Columns.Add("GHICHU");
            dtResult.Columns.Add("TINHTRANGSACHKHIMUON");
            dtResult.Columns.Add("SOTIENPHAT");

            var query = from a in dtCT.AsEnumerable()
                        join b in dtSach.AsEnumerable() on a["MASACH"] equals b["MASACH"]
                        where a["SOPHIEU"].ToString() == SOPHIEU
                        select new
                        {
                            SOPHIEU = a["SOPHIEU"],
                            MACUON = a["MACUON"],
                            MASACH = a["MASACH"],
                            TENSACH = b["TENSACH"],
                            SOLUONG = a["SOLUONG"],
                            GHICHU = b["GHICHU"],
                            TINHTRANGSACHKHIMUON = a["TINHTRANGSACHKHIMUON"],
                            SOTIENPHAT = a["SOTIENPHAT"],
                        };

            foreach (var r in query)
            {
                dtResult.Rows.Add(r.SOPHIEU,r.MACUON, r.MASACH, r.TENSACH, r.SOLUONG, r.GHICHU,r.TINHTRANGSACHKHIMUON,r.SOTIENPHAT);
            }

            return dtResult;
        }

        // Thêm phiếu mượn
        public void ThemPHIEUMUONTRA(string SOPHIEU, string NGAYLAP, string MADOCGIA, string MANHANVIEN, string NGAYHENTRA, string TINHTRANGKETTHUC, string GHICHU)
        {
            DB_Connect.Insert(PHIEUMUONTRA, new Dictionary<string, object>()
            {
                { "SOPHIEU", SOPHIEU },
                { "NGAYLAP", NGAYLAP },
                { "MADOCGIA", MADOCGIA },
                { "MANHANVIEN", MANHANVIEN },
                { "NGAYHENTRA", NGAYHENTRA },
                { "TINHTRANGKETTHUC", "0" },
                { "GHICHU", GHICHU }
            });
        }

        // Trả sách
        public void TraSach(string SOPHIEU)
        {
            DB_Connect.Update(PHIEUMUONTRA, "SOPHIEU", SOPHIEU, new Dictionary<string, object>()
            {
                { "TINHTRANGKETTHUC", "1" }
            });
        }

        // Thêm chi tiết phiếu
        public void ThemCHITIETPHIEU(string SOPHIEU, string MASACH, decimal SOLUONG, string GHICHU,string MACUON,string TINHTRANGSACHKHIMUON,decimal SOTIENPHAT = 0)
        {
            // Thêm chi tiết mới
            DB_Connect.Insert(CHITIETPHIEU, new Dictionary<string, object>()
            {
                { "SOPHIEU", SOPHIEU },
                { "MASACH", MASACH },
                { "SOLUONG", SOLUONG },
                { "GHICHU", GHICHU },
                { "MACUON", MACUON },
                { "TINHTRANGSACHKHIMUON", TINHTRANGSACHKHIMUON },
                { "SOTIENPHAT", SOTIENPHAT }
            });
        }

        // Sửa phiếu mượn
        public void SuaPHIEUMUONTRA(string SOPHIEU, string NGAYLAP, string MADOCGIA, string MANHANVIEN, string NGAYHENTRA, string TINHTRANGKETTHUC, string GHICHU)
        {
            DB_Connect.Update(PHIEUMUONTRA, "SOPHIEU", SOPHIEU, new Dictionary<string, object>()
            {
                { "NGAYLAP", NGAYLAP },
                { "MADOCGIA", MADOCGIA },
                { "MANHANVIEN", MANHANVIEN },
                { "NGAYHENTRA", NGAYHENTRA },
                { "GHICHU", GHICHU }
            });
        }

        // Xóa phiếu mượn và chi tiết
        public void Xoa(string SOPHIEU)
        {
            DB_Connect.Delete(CHITIETPHIEU, "SOPHIEU", SOPHIEU);
            DB_Connect.Delete(PHIEUMUONTRA, "SOPHIEU", SOPHIEU);
        }

        // Kiểm tra phiếu đã kết thúc hay chưa
        public int KiemTraDuLieuTonTai(string SOPHIEU)
        {
            var dt = DB_Connect.Load(PHIEUMUONTRA);
            bool exists = dt.AsEnumerable()
                .Any(r => r["SOPHIEU"].ToString() == SOPHIEU && r["TINHTRANGKETTHUC"].ToString() == "1");

            return exists ? 0 : 1;
        }
    }
}
