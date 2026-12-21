using QuanLyThuVien.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien.Views
{
    public partial class frmQuanLySach : Form
    {
        SachControllers db = new SachControllers();
        ChiTietSachControllers dbcts = new ChiTietSachControllers();
        DataTable dt;
        public static Boolean save;
        public static string MASACH;
        public static string TENSACH;
        public static string TENTACGIA;
        public static string NHAXB;
        public static string CHUDE;
        public static int SOLUONG;
        public static int DONGIA;
        public static int NAMXB;
        public static string GHICHU;
        public frmQuanLySach()
        {
            InitializeComponent();
        }

        private void frmQuanLySach_Load(object sender, EventArgs e)
        {
            HienThiSach();
            if(dtGVSach.Rows.Count > 0)
            {
                DataGridViewRow row = this.dtGVSach.Rows[0];
                string MASACH = row.Cells["MASACH"].Value.ToString();
                HienThiChiTietSach(MASACH);
            }
            else
            {
                HienThiChiTietSach("");
            }
        }
        private void HienThiChiTietSach(string MaSach)
        {
            DataTable dt = new DataTable();
            dt = dbcts.HienThiDanhMuc(MaSach);
            dtGVCTSach.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                // Đặt HeaderText bằng tên cột
                dtGVCTSach.Columns["MaCuon"].HeaderText = "Mã cuốn";
                dtGVCTSach.Columns["MaSach"].HeaderText = "Mã sách";
                dtGVCTSach.Columns["KeSach"].HeaderText = "Kệ sách";
                dtGVCTSach.Columns["TinhTrangSach"].HeaderText = "Tình trạng sách";
                dtGVCTSach.Columns["TinhTrangMuon"].HeaderText = "Tình trạng mượn";

                frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVCTSach);
            }
        }
        private void HienThiSach()
        {
            dt = db.HienThi(txtTen.Text);
            dtGVSach.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                dtGVSach.Columns["MASACH"].HeaderText = "Mã sách";  
                dtGVSach.Columns["TENSACH"].HeaderText = "Tên sách"; 
                dtGVSach.Columns["TENTACGIA"].HeaderText = "Tên tác giả"; 
                dtGVSach.Columns["NHAXB"].HeaderText = "Nhà xuất bản";
                dtGVSach.Columns["CHUDE"].HeaderText = "Chủ đề"; 
                dtGVSach.Columns["SOLUONG"].HeaderText = "Số lượng"; 
                dtGVSach.Columns["DONGIA"].HeaderText = "Đơn giá"; 
                dtGVSach.Columns["NAMXB"].HeaderText = "Năm xuất bản"; 
                dtGVSach.Columns["GHICHU"].HeaderText = "Ghi chú"; 
                 
                frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVSach);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            save = true;
            frmThongTinSach frm = new frmThongTinSach();
            frm.Text = "Thêm mới sách";
            frm.ShowDialog();
            HienThiSach();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtGVSach.Rows.Count == 0)
            {
                return;
            }

            DataGridViewRow row = this.dtGVSach.Rows[dtGVSach.CurrentCell.RowIndex];

            save = false;
            frmThongTinSach frm = new frmThongTinSach();

            // Lấy dữ liệu theo tên cột
            MASACH = row.Cells["MASACH"].Value.ToString();
            TENSACH = row.Cells["TENSACH"].Value.ToString();
            TENTACGIA = row.Cells["TENTACGIA"].Value.ToString();
            NHAXB = row.Cells["NHAXB"].Value.ToString();
            CHUDE = row.Cells["CHUDE"].Value.ToString();
            SOLUONG = int.Parse(row.Cells["SOLUONG"].Value.ToString());
            DONGIA = int.Parse(row.Cells["DONGIA"].Value.ToString());
            NAMXB = int.Parse(row.Cells["NAMXB"].Value.ToString());
            GHICHU = row.Cells["GHICHU"].Value.ToString();

            frm.Text = "Sửa thông tin sách";
            frm.ShowDialog();

            // Hiển thị lại DataGridView
            HienThiSach();
        }


        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtGVSach.Rows.Count == 0)
            {
                return;
            }
            DialogResult dr = MessageBox.Show("Có chắc chắn xóa loại sách này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                db.Xoa(dtGVSach.Rows[dtGVSach.CurrentCell.RowIndex].Cells[0].Value.ToString());
                MessageBox.Show("Xóa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                HienThiSach();
            }
            else
                return;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTen.Text.Trim();

            // Nếu không nhập gì → hiện tất cả
            if (keyword == "")
            {
                HienThiSach();
                return;
            }

            // Kiểm tra người dùng nhập MÃ SÁCH (ví dụ: S01, S10...)
            bool isMaSach = Regex.IsMatch(keyword, @"^[A-Za-z]{1}\d+$");

            if (isMaSach)
            {
                // Tìm theo Mã sách
                dt = db.TimKiem2(keyword);
            }
            else
            {
                // Tìm theo TÊN sách: không phân biệt hoa thường + bắt đầu bằng ký tự nhập vào
                var dtAll = db.HienThi(""); // load tất cả sách
                dt = dtAll.AsEnumerable()
                    .Where(r => r["TENSACH"].ToString()
                        .StartsWith(keyword, StringComparison.OrdinalIgnoreCase))
                    .CopyToDataTable();
            }

            // Kiểm tra không có kết quả
            if (dt.Rows.Count == 0)
            {
                dtGVSach.DataSource = null;
                MessageBox.Show("Không tìm thấy sách phù hợp!", "Thông báo");
                return;
            }
           
            dtGVSach.DataSource = dt;

            // Đặt lại tên cột
            dtGVSach.Columns["MASACH"].HeaderText = "Mã sách";
            dtGVSach.Columns["TENSACH"].HeaderText = "Tên sách";
            dtGVSach.Columns["TENTACGIA"].HeaderText = "Tên tác giả";
            dtGVSach.Columns["NHAXB"].HeaderText = "Nhà xuất bản";
            dtGVSach.Columns["CHUDE"].HeaderText = "Chủ đề";
            dtGVSach.Columns["SOLUONG"].HeaderText = "Số lượng";
            dtGVSach.Columns["DONGIA"].HeaderText = "Đơn giá";
            dtGVSach.Columns["NAMXB"].HeaderText = "Năm xuất bản";
            dtGVSach.Columns["GHICHU"].HeaderText = "Ghi chú";

            frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVSach);
        }

        private void dtGVSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtGVSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dtGVSach.Rows[e.RowIndex];
                HienThiChiTietSach(row.Cells[0].Value.ToString());
            }
        }

        private void dtGVCTSach_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
