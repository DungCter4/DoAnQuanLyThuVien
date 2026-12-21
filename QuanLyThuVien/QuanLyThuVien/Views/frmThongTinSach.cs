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

namespace QuanLyThuVien.Views
{
    public partial class frmThongTinSach : Form
    {
        SachControllers db = new SachControllers();
        ChiTietSachControllers dbct = new ChiTietSachControllers();
        public frmThongTinSach()
        {
            InitializeComponent();
        }
        private void HienThiChiTietSach()
        {
            DataTable dt = new DataTable();
            dt = dbct.HienThiDanhMuc(txtMASACH.Text);
            dtGVCTSach.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                // Đặt HeaderText bằng tên cột
                dtGVCTSach.Columns["MaCuon"].HeaderText = "Mã cuốn";
                dtGVCTSach.Columns["MaSach"].HeaderText = "Mã sách";
                dtGVCTSach.Columns["KeSach"].HeaderText = "Kệ sách";
                dtGVCTSach.Columns["TinhTrangSach"].HeaderText = "Tình trạng sách";
                dtGVCTSach.Columns["TinhTrangMuon"].HeaderText = "Tình trạng mượn";
            }

            frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVCTSach);
            if (dtGVCTSach.Rows.Count == 0)
            {
                txtMaCuon.Text = "";
                txtKeSach.Text = "";
                txtTinhTrangSach.Text = "";
                txtTinhTrangMuon.Text = "";
            }
            else
            {
                var row = this.dtGVCTSach.Rows[0];
                txtMaCuon.Text = row.Cells[0].Value.ToString();
                txtKeSach.Text = row.Cells[2].Value.ToString();
                txtTinhTrangSach.Text = row.Cells[3].Value.ToString();
                txtTinhTrangMuon.Text = row.Cells[4].Value.ToString();
            }
        }

        private void frmThongTinSach_Load(object sender, EventArgs e)
        {
            if (frmQuanLySach.save == false)
            {
                txtMASACH.ReadOnly = true;
                txtMASACH.Text = frmQuanLySach.MASACH;
                txtTENSACH.Text = frmQuanLySach.TENSACH;
                txtTENTACGIA.Text = frmQuanLySach.TENTACGIA;
                txtNHAXB.Text = frmQuanLySach.NHAXB;
                txtCHUDE.Text = frmQuanLySach.CHUDE;
                nmSOLUONG.Value = frmQuanLySach.SOLUONG;
                nmDONGIA.Value = frmQuanLySach.DONGIA;
                nmNAMXB.Value = frmQuanLySach.NAMXB;
                txtGHICHU.Text = frmQuanLySach.GHICHU;
                nmSOLUONG.Enabled = false;
                HienThiChiTietSach();
            }
            else
            {
                btnSua.Enabled = false;
                btnXoa.Enabled = false;
                btnThem.Enabled = false;
            }    
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (txtMASACH.Text == "")
            {
                MessageBox.Show("Mã sách không được trống", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMASACH.Focus();
                return;
            }
            if (txtTENSACH.Text == "")
            {
                MessageBox.Show("Tên sách không được trống", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtTENSACH.Focus();
                return;
            }

            
            if (frmQuanLySach.save == true)
            {
                if (db.KiemTraDuLieuTonTai(txtMASACH.Text) == 0)
                {
                    MessageBox.Show("Thêm thất bại, Sách này đã tồn tại trong cơ sở dữ liệu", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                db.Them(txtMASACH.Text.Trim(), txtTENSACH.Text.Trim(), txtTENTACGIA.Text.Trim(), txtNHAXB.Text.Trim(), txtCHUDE.Text.Trim(), nmSOLUONG.Value,nmDONGIA.Value,nmNAMXB.Value, txtGHICHU.Text.Trim());
                MessageBox.Show("Thêm thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.Close();
            }
            if (frmQuanLySach.save == false)
            {
                if (db.KiemTraDuLieuTonTai(txtMASACH.Text) == 0 && txtMASACH.Text != frmQuanLySach.MASACH)
                {
                    MessageBox.Show("Sửa thất bại, Sách này đã tồn tại trong cơ sở dữ liệu", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                db.Sua(txtMASACH.Text.Trim(),frmQuanLySach.MASACH, txtTENSACH.Text.Trim(), txtTENTACGIA.Text.Trim(), txtNHAXB.Text.Trim(), txtCHUDE.Text.Trim(), nmSOLUONG.Value, nmDONGIA.Value, nmNAMXB.Value, txtGHICHU.Text.Trim());
                MessageBox.Show("Sửa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.Close();
            }
        }

        private void frmThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dtGVCTSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dtGVCTSach.Rows[e.RowIndex];
                txtMaCuon.Text = row.Cells[0].Value.ToString();
                txtKeSach.Text = row.Cells[2].Value.ToString();
                txtTinhTrangSach.Text = row.Cells[3].Value.ToString();
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtMaCuon.Text))
            {
                MessageBox.Show("Chưa nhập mã cuốn");
                txtMaCuon.Focus();
                return;
            }    
            if(string.IsNullOrEmpty(txtKeSach.Text))
            {
                MessageBox.Show("Chưa nhập kệ sách");
                txtKeSach.Focus();
                return;
            }    
            if(string.IsNullOrEmpty(txtTinhTrangSach.Text))
            {
                MessageBox.Show("Chưa nhập tình trạng sách");
                txtTinhTrangSach.Focus();
                return;
            }
            if (dbct.KiemTraDuLieuTonTai(txtMaCuon.Text) == 0)
            {
                MessageBox.Show("Thêm thất bại, Mã cuốn này đã tồn tại trong cơ sở dữ liệu", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            dbct.Them(txtMaCuon.Text.Trim(), txtMASACH.Text.Trim(), txtKeSach.Text.Trim(), txtTinhTrangSach.Text.Trim());
            db.SuaSoLuong(txtMASACH.Text, nmSOLUONG.Value + 1);
            nmSOLUONG.Value = nmSOLUONG.Value + 1;
            MessageBox.Show("Thêm thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            HienThiChiTietSach();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if(dtGVCTSach.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để sửa");
                return;
            }    
            if (string.IsNullOrEmpty(txtMaCuon.Text))
            {
                MessageBox.Show("Chưa nhập mã cuốn");
                txtMaCuon.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtKeSach.Text))
            {
                MessageBox.Show("Chưa nhập kệ sách");
                txtKeSach.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtTinhTrangSach.Text))
            {
                MessageBox.Show("Chưa nhập tình trạng sách");
                txtTinhTrangSach.Focus();
                return;
            }
            if (dbct.KiemTraDuLieuTonTai(txtMaCuon.Text) == 0 && txtMaCuon.Text != dtGVCTSach.Rows[dtGVCTSach.CurrentCell.RowIndex].Cells[0].Value.ToString())
            {
                MessageBox.Show("Sửa thất bại, Cuốn này đã tồn tại trong cơ sở dữ liệu", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            dbct.Sua(dtGVCTSach.Rows[dtGVCTSach.CurrentCell.RowIndex].Cells[0].Value.ToString(), txtKeSach.Text.Trim(), txtTinhTrangSach.Text.Trim());
            MessageBox.Show("Sửa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            HienThiChiTietSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dtGVCTSach.Rows.Count == 0)
            {
                MessageBox.Show("Không có chi tiết sách để xóa");
                return;
            }
            DialogResult dr = MessageBox.Show("Có chắc chắn xóa cuốn sách này không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if(dbct.KiemTraTonTaiTrongPhieuNhapTra(dtGVCTSach.Rows[dtGVCTSach.CurrentCell.RowIndex].Cells[0].Value.ToString()) == 0)
                {
                    MessageBox.Show("Dữ liệu đã phát sinh, không xóa được");
                    return;
                }    
                dbct.Xoa(dtGVCTSach.Rows[dtGVCTSach.CurrentCell.RowIndex].Cells[0].Value.ToString());
                db.SuaSoLuong(txtMASACH.Text, nmSOLUONG.Value - 1);
                nmSOLUONG.Value = nmSOLUONG.Value - 1;
                MessageBox.Show("Xóa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                HienThiChiTietSach();
            }
            else
                return;
        }
    }
}
