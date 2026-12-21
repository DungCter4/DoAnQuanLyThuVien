using QuanLyThuVien.Controllers;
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
    public partial class frmDangNhap : Form
    {
        TaiKhoanNhanVienControllers db = new TaiKhoanNhanVienControllers();
        public static string username;
        public static string password;
        public frmDangNhap()
        {
            InitializeComponent();
        }

        private void btn_dangnhap_Click(object sender, EventArgs e)
        {
            if (txtMADANGNHAP.Text == "")
            {
                MessageBox.Show("Mã đăng nhập không được trống");
                txtMADANGNHAP.Focus();
                return;
            }

            if (txtMATKHAU.Text == "")
            {
                MessageBox.Show("Mật khẩu không được trống");
                txtMATKHAU.Focus();
                return;
            }

            DataTable dt = db.DangNhap(
                txtMADANGNHAP.Text.Trim(),
                txtMATKHAU.Text.Trim());

            //  ĐIỀU KIỆN ĐÚNG
            if (dt != null && dt.Rows.Count > 0)
            {
                //  GÁN QUYỀN ĐĂNG NHẬP 
                frmQuanLyTaiKhoanNhanVien.QUYEN_DANGNHAP =
                    dt.Rows[0]["QUYEN"].ToString().Trim();

                // (không bắt buộc nhưng nên có)
                username = txtMADANGNHAP.Text.Trim();
                password = txtMATKHAU.Text.Trim();

                this.Hide();

                frmMain frm = new frmMain();
                frm.ShowDialog();

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Không đúng tên người dùng hoặc mật khẩu",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtMADANGNHAP.Focus();
            }
        }


        private void frmDangNhap_Load(object sender, EventArgs e)
        {
            
        }

        private void chkHienThi_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
