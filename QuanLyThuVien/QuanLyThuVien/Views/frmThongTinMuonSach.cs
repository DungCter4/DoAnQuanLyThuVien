using QuanLyThuVien.Controllers;
using QuanLyThuVien.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThuVien.Views
{
    public partial class frmThongTinMuonSach : Form
    {
        MuonSachControllers db = new MuonSachControllers();
        DocgiaControllers dbdg = new DocgiaControllers();
        TaiKhoanNhanVienControllers dbtknv = new TaiKhoanNhanVienControllers();
        SachControllers dbs= new SachControllers();
        ChiTietSachControllers dbcts= new ChiTietSachControllers();
        DataTable dtct = new DataTable();
        public Boolean ischeck = true;
        public frmThongTinMuonSach()
        {
            InitializeComponent();
        }
        private List<string> LayDanhSachMaCuonTrongGrid()
        {
            List<string> list = new List<string>();

            foreach (DataGridViewRow row in dtGVCHITIETPHIEU.Rows)
            {
                if (row.Cells["MaCuon"].Value != null)
                {
                    list.Add(row.Cells["MaCuon"].Value.ToString());
                }
            }

            return list;
        }

        private void HienThiCHITIETPHIEU()
        {
            dtct = db.HienThiCHITIETPHIEU(txtSOPHIEU.Text.Trim());
            dtGVCHITIETPHIEU.DataSource = dtct;
            dtGVCHITIETPHIEU.Columns[0].HeaderText = "Số phiếu";
            dtGVCHITIETPHIEU.Columns[1].HeaderText = "Mã cuốn";
            dtGVCHITIETPHIEU.Columns[2].HeaderText = "Mã sách";
            dtGVCHITIETPHIEU.Columns[3].HeaderText = "Tên sách";
            dtGVCHITIETPHIEU.Columns[4].HeaderText = "Số lượng";
            dtGVCHITIETPHIEU.Columns[5].HeaderText = "Ghi chú";
            dtGVCHITIETPHIEU.Columns[6].HeaderText = "Tình trạng sách";
            dtGVCHITIETPHIEU.Columns[7].HeaderText = "Số tiền phạt";
            frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVCHITIETPHIEU);
            dtGVCHITIETPHIEU.Columns[6].Visible = false;
            dtGVCHITIETPHIEU.Columns[7].Visible = false;
        }
        private void frmThongTinMuonSach_Load(object sender, EventArgs e)
        {
            if(frmMuonSach.save == true)
            {
                HienThiDocGia();
                txtMANHANVIEN.Text = frmDangNhap.username;
                txtMANHANVIEN.ReadOnly = true;
                HienThiSach();
                HienThiCHITIETPHIEU();
                txtSOPHIEU.ReadOnly = true;
                GenCode();
            }
            else
            {
                txtSOPHIEU.Text = frmMuonSach.SOPHIEU;
                txtMANHANVIEN.ReadOnly = true;
                HienThiDocGia();
                HienThiSach();
                HienThiCHITIETPHIEU();
                txtSOPHIEU.Text = frmMuonSach.SOPHIEU;
                dtNGAYLAP.Value = frmMuonSach.NGAYLAP;
                cboMADOCGIA.SelectedValue = frmMuonSach.MADOCGIA;
                txtMANHANVIEN.Text = frmMuonSach.MANHANVIEN;
                dtNGAYHENTRA.Value = frmMuonSach.NGAYHENTRA;
                txtGHICHU.Text = frmMuonSach.GHICHU;
            }    
        }
        private void GenCode()
        {
            string sTemp = DateTime.Now.ToString("yyMMddhhmmss");
            string sBarcode = sTemp;
            int iSum = 0;
            int iDigit = 0;
            for (int i = sTemp.Length; i >= 1; i += -1)
            {
                iDigit = Convert.ToInt32(sTemp.Substring(i - 1, 1));
                if (i % 2 == 0)
                    iSum += iDigit * 3;
                else
                    iSum += iDigit * 1;
            }
            int iCheckSum = (10 - (iSum % 10)) % 10;
            sBarcode = "PMT_" + sBarcode + iCheckSum.ToString();
            txtSOPHIEU.Text = sBarcode;
        }

        private void HienThiDocGia()
        {
            DataTable dt = dbdg.HienThi("");
            cboMADOCGIA.DataSource = dt;
            cboMADOCGIA.DisplayMember = "HOTEN";
            cboMADOCGIA.ValueMember = "MADOCGIA";
        }
        
        private void HienThiSach()
        {
            DataTable dt = dbs.HienThi("");
            cboMASACH.DataSource = dt;
            cboMASACH.DisplayMember = "TENSACH";
            cboMASACH.ValueMember = "MASACH";
        }
        private void HienThiCuonSach()
        {
            string value = cboMASACH.SelectedValue?.ToString() ?? "";

            // Lấy các cuốn sách "Trống"
            DataTable dt = dbcts.HienThiChungTu(value);

            if (dt.Rows.Count > 0)
            {
                // Lấy danh sách mã cuốn đã có trong DataGridView
                var dsDaCo = LayDanhSachMaCuonTrongGrid();

                // Lọc bỏ những mã cuốn xuất hiện trong Grid
                var dtLoc = dt.AsEnumerable()
                               .Where(r => !dsDaCo.Contains(r["MACUON"].ToString()))
                               .CopyToDataTable(); 

                if (dtLoc.Rows.Count > 0)
                {
                    cboMaCuon.DataSource = dtLoc;
                }
                else
                {
                    cboMaCuon.DataSource = null; 
                }

                cboMaCuon.DisplayMember = "MACUON";
                cboMaCuon.ValueMember = "MACUON";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(dtGVCHITIETPHIEU.Rows.Count == 3)
            {
                MessageBox.Show("Mỗi độc giả chỉ được phép mượn 3 cuốn sách mỗi lần");
                return;
            }    
            if(cboMASACH.Text == "")
            {
                MessageBox.Show("Mã sách không được trống", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboMASACH.Focus();
                return;
            }
            if (cboMaCuon.Text == "")
            {
                MessageBox.Show("Cuốn sách không được trống", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboMaCuon.Focus();
                return;
            }

            if (ischeck == true)
            {
                DataTable TENSACH = new DataTable();
                TENSACH = dbs.TimKiem2(cboMASACH.SelectedValue.ToString());
                DataRow toInsert = dtct.NewRow();
                dtct.Rows.Add(new Object[]{
                txtSOPHIEU.Text.Trim(),
                cboMaCuon.Text.Trim(),
                cboMASACH.SelectedValue.ToString(),
                cboMASACH.Text.ToString(),
                1,
                txtGHICHU2.Text.Trim(),
           });
            }
            dtct.AcceptChanges();
            dtGVCHITIETPHIEU.DataSource = dtct;
            dtct.AcceptChanges();
            HienThiCuonSach();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (dtGVCHITIETPHIEU.Rows.Count == 0)
            {
                MessageBox.Show("Chưa nhập sách cần mượn", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DateTime date1 = new DateTime(dtNGAYLAP.Value.Year, dtNGAYLAP.Value.Month, dtNGAYLAP.Value.Day);
            DateTime date2 = new DateTime(dtNGAYHENTRA.Value.Year, dtNGAYHENTRA.Value.Month, dtNGAYHENTRA.Value.Day);

            bool khongQua7Ngay = Math.Abs((date2 - date1).TotalDays) <= 7;
            if (!khongQua7Ngay)
            {
                MessageBox.Show("Không được mượn sách quá 7 ngày", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (frmMuonSach.save == true)
            {
                if (db.DemSachDangMuon(cboMADOCGIA.SelectedValue.ToString()) + dtGVCHITIETPHIEU.Rows.Count > 3)
                {
                    MessageBox.Show("Độc giả không được phép mượn quá 3 cuốn sách", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                db.ThemPHIEUMUONTRA(txtSOPHIEU.Text.Trim(), dtNGAYLAP.Value.ToString("dd/MM/yyyy"), cboMADOCGIA.SelectedValue.ToString(),txtMANHANVIEN.Text.Trim(), dtNGAYHENTRA.Value.ToString("dd/MM/yyyy"),"0",txtGHICHU.Text.Trim());
                DB_Connect.Delete("CHITIETPHIEU", "SOPHIEU", txtSOPHIEU.Text.Trim());
                for (int i = 0; i < dtct.Rows.Count; i++)
                {
                    db.ThemCHITIETPHIEU(txtSOPHIEU.Text.Trim(), dtct.Rows[i]["MASACH"].ToString(), decimal.Parse(dtct.Rows[i]["SOLUONG"].ToString()), dtct.Rows[i]["GHICHU"].ToString(), dtct.Rows[i]["MACUON"].ToString(), "");
                    dbcts.SuaTrangThai(dtct.Rows[i]["MACUON"].ToString(),"Đang mượn");
                }

                MessageBox.Show("Thêm thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.Close();
            }
            if (frmMuonSach.save == false)
            {
                if(db.DemSachDangMuon_LoaiTru(cboMADOCGIA.SelectedValue.ToString(),txtSOPHIEU.Text) + dtGVCHITIETPHIEU.Rows.Count > 3)
                {
                    MessageBox.Show("Độc giả không được phép mượn quá 3 cuốn sách", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }    
                db.SuaPHIEUMUONTRA(txtSOPHIEU.Text.Trim(), dtNGAYLAP.Value.ToString("dd/MM/yyyy"), cboMADOCGIA.SelectedValue.ToString(), txtMANHANVIEN.Text.Trim(), dtNGAYHENTRA.Value.ToString("dd/MM/yyyy"), "0", txtGHICHU.Text.Trim());
                DB_Connect.Delete("CHITIETPHIEU", "SOPHIEU", txtSOPHIEU.Text.Trim());
                for (int i = 0; i < dtct.Rows.Count; i++)
                {
                    db.ThemCHITIETPHIEU(txtSOPHIEU.Text.Trim(), dtct.Rows[i]["MASACH"].ToString(), decimal.Parse(dtct.Rows[i]["SOLUONG"].ToString()), dtct.Rows[i]["GHICHU"].ToString(), dtct.Rows[i]["MACUON"].ToString(), "");
                    dbcts.SuaTrangThai(dtct.Rows[i]["MACUON"].ToString(), "Đang mượn");
                }
                MessageBox.Show("Sửa thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
                this.Close();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            dtGVCHITIETPHIEU.Rows.RemoveAt(dtGVCHITIETPHIEU.CurrentCell.RowIndex);
            dtGVCHITIETPHIEU.DataSource = dtct;
            dtct.AcceptChanges();
            HienThiCuonSach();
        }

        private void frmThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cboMASACH_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiCuonSach();
        }
    }
}
