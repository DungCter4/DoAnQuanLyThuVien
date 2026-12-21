using QuanLyThuVien.Controllers;
using QuanLyThuVien.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien
{
    public partial class frmQuanLyTaiKhoanNhanVien : Form
    {
        TaiKhoanNhanVienControllers db = new TaiKhoanNhanVienControllers();
        DataTable dt;
        public static Boolean save;
        public static string MANHANVIEN;
        public static string HOTEN;
        public static DateTime NAMSINH;
        public static string GIOITINH;
        public static string SDT;
        public static string GHICHU;
        public static string MATKHAU;
        public static string QUYEN_DANGNHAP;

        public frmQuanLyTaiKhoanNhanVien()
        {
            InitializeComponent();
        }

        private void frmQuanLyTaiKhoanNhanVien_Load(object sender, EventArgs e)
        {
            HienThiTaiKhoan();
            
            if (QUYEN_DANGNHAP != "ADMIN")
            {
                btnXoa.Enabled = false; 
                btnThem.Enabled = false;
                btnSua.Enabled = false;
            }
        }
        private void HienThiTaiKhoan()
        {
            dt = db.HienThi(txtTenTK_NV.Text);
            dtGVTK.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                dtGVTK.Columns[0].HeaderText = "Mã nhân viên";
                dtGVTK.Columns[1].HeaderText = "Họ tên";
                dtGVTK.Columns[2].HeaderText = "Mật khẩu";
                dtGVTK.Columns[2].Visible = false;
                dtGVTK.Columns[3].HeaderText = "Năm sinh";
                dtGVTK.Columns[4].HeaderText = "Giới tính";
                dtGVTK.Columns[5].HeaderText = "SĐT";
                dtGVTK.Columns[6].HeaderText = "Ghi chú";
                dtGVTK.Columns[7].HeaderText = "Quyền";
                CustomDataGridView(dtGVTK);
            }
        }
        public static void CustomDataGridView(DataGridView dgvMain)
        {
            dgvMain.AllowUserToAddRows = false;
            dgvMain.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvMain.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgvMain.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvMain.ColumnHeadersHeight = 30;
            dgvMain.ReadOnly = true;
            dgvMain.ColumnHeadersDefaultCellStyle.BackColor = Color.Blue;
            dgvMain.EnableHeadersVisualStyles = false;
            dgvMain.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMain.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 9, FontStyle.Bold);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            save = true;
            frmThongTinTaiKhoanNhanVien frm = new frmThongTinTaiKhoanNhanVien();
            frm.Text = "Thêm mới tài khoản - nhân viên";
            frm.ShowDialog();
            HienThiTaiKhoan();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dtGVTK.Rows.Count == 0)
            {
                return;
            }
            DataGridViewRow row = this.dtGVTK.Rows[dtGVTK.CurrentCell.RowIndex];
            save = false;
            frmThongTinTaiKhoanNhanVien frm = new frmThongTinTaiKhoanNhanVien();
            MANHANVIEN = row.Cells[0].Value.ToString();
            DataTable dt2 = db.MatKhau(row.Cells[0].Value.ToString());
            MATKHAU = dt2.Rows[0]["MatKhau"].ToString();
            HOTEN = row.Cells["HOTEN"].Value.ToString();
            NAMSINH = DateTime.Parse(row.Cells["NAMSINH"].Value.ToString());
            GIOITINH = row.Cells["GIOITINH"].Value.ToString();
            SDT = row.Cells["SDT"].Value.ToString();
            GHICHU = row.Cells["GHICHU"].Value.ToString();
            frm.Text = "Sửa thông tin tài khoản - nhân viên";
            frm.ShowDialog();
            HienThiTaiKhoan();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtGVTK.Rows.Count == 0)
            {
                return;
            }
            DialogResult dr = MessageBox.Show("Có chắc chắn xóa nhân viên này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                db.Xoa(dtGVTK.Rows[dtGVTK.CurrentCell.RowIndex].Cells[0].Value.ToString());
                MessageBox.Show("Xóa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                HienThiTaiKhoan();
            }
            else
                return;
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            HienThiTaiKhoan();
        }
    }
}
