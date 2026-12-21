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
    public partial class frmTraSach : Form
    {
        MuonSachControllers db = new MuonSachControllers();
        ChiTietSachControllers dbcts = new ChiTietSachControllers();
        DataTable dt;
        DataTable dt2;
        public frmTraSach()
        {
            InitializeComponent();
        }

        private void frmTraSach_Load(object sender, EventArgs e)
        {
            dtGVPHIEUMUONTRA.CellFormatting += dtGVPHIEUMUONTRA_CellFormatting;

            HienThiPHIEUMUONTRA();
            if (dtGVPHIEUMUONTRA.Rows.Count > 0)
            {
                var row = this.dtGVPHIEUMUONTRA.Rows[0];
                HienThiCHITIETPHIEU(row.Cells["SOPHIEU"].Value.ToString());
            }
            else
            {
                HienThiCHITIETPHIEU("");
            }
        }

        private void dtGVPHIEUMUONTRA_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dtGVPHIEUMUONTRA.Columns[e.ColumnIndex].Name == "NGAYHENTRA")
            {
                DateTime ngayHenTra;

                if (DateTime.TryParse(dtGVPHIEUMUONTRA.Rows[e.RowIndex]
                        .Cells["NGAYHENTRA"].Value.ToString(), out ngayHenTra))
                {
                    string tinhtrang = dtGVPHIEUMUONTRA.Rows[e.RowIndex]
                        .Cells["TINHTRANGKETTHUC"].Value.ToString();

                    // Nếu quá hạn và chưa trả sách
                    if (ngayHenTra < DateTime.Now && tinhtrang == "0")
                    {
                        dtGVPHIEUMUONTRA.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Red;
                        dtGVPHIEUMUONTRA.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                    }
                }
            }
        }


        private void HienThiPHIEUMUONTRA()
        {
            dt = db.HienThiPHIEUMUONTRA(
                dtNGAYLAPFrom.Value.ToString("dd/MM/yyyy"),
                dtNGAYLAPTo.Value.ToString("dd/MM/yyyy"),
                "1"
            );

            // Thêm cột hiển thị trạng thái dạng chữ
            if (!dt.Columns.Contains("TINHTRANG"))
                dt.Columns.Add("TINHTRANG", typeof(string));

            foreach (DataRow row in dt.Rows)
            {
                row["TINHTRANG"] = row["TINHTRANGKETTHUC"].ToString() == "0"
                    ? "Chưa trả"
                    : "Đã trả";
            }

            dtGVPHIEUMUONTRA.DataSource = dt;

            // Đổi tiêu đề cột
            dtGVPHIEUMUONTRA.Columns[0].HeaderText = "Số phiếu";
            dtGVPHIEUMUONTRA.Columns[1].HeaderText = "Ngày lập";
            dtGVPHIEUMUONTRA.Columns[2].HeaderText = "Mã độc giả";
            dtGVPHIEUMUONTRA.Columns[3].HeaderText = "Tên độc giả";
            dtGVPHIEUMUONTRA.Columns[4].HeaderText = "Mã nhân viên";
            dtGVPHIEUMUONTRA.Columns[5].HeaderText = "Tên nhân viên";
            dtGVPHIEUMUONTRA.Columns[6].HeaderText = "Ngày hẹn trả";

            dtGVPHIEUMUONTRA.Columns["TINHTRANG"].HeaderText = "Tình trạng kết thúc";
            dtGVPHIEUMUONTRA.Columns[8].HeaderText = "Ghi chú";

           
            // Sắp xếp lại thứ tự: đưa TINHTRANG lên trước Ghi chú
            dtGVPHIEUMUONTRA.Columns["TINHTRANG"].DisplayIndex = 8;

            // Ẩn cột gốc (0 = chưa trả, 1 = đã trả)
            dtGVPHIEUMUONTRA.Columns["TINHTRANGKETTHUC"].Visible = false;

            frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVPHIEUMUONTRA);
        }

        private void HienThiCHITIETPHIEU(string value)
        {
            dt2 = db.HienThiCHITIETPHIEU(value);
            dtGVCHITIETPHIEU.DataSource = dt2;
            dtGVCHITIETPHIEU.Columns[0].HeaderText = "Số phiếu";
            dtGVCHITIETPHIEU.Columns[1].HeaderText = "Mã cuốn";
            dtGVCHITIETPHIEU.Columns[2].HeaderText = "Mã sách";
            dtGVCHITIETPHIEU.Columns[3].HeaderText = "Tên sách";
            dtGVCHITIETPHIEU.Columns[4].HeaderText = "Số lượng";
            dtGVCHITIETPHIEU.Columns[5].HeaderText = "Ghi chú";
            dtGVCHITIETPHIEU.Columns[6].HeaderText = "Tình trạng sách";
            dtGVCHITIETPHIEU.Columns[7].HeaderText = "Số tiền phạt";
            frmQuanLyTaiKhoanNhanVien.CustomDataGridView(dtGVCHITIETPHIEU);
        }

        private void dtGVPHIEUMUONTRA_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dtGVPHIEUMUONTRA.Rows[e.RowIndex];
                HienThiCHITIETPHIEU(row.Cells[0].Value.ToString());
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            HienThiPHIEUMUONTRA();
            if (dtGVPHIEUMUONTRA.Rows.Count > 0)
            {
                var row2 = this.dtGVPHIEUMUONTRA.Rows[0];
                HienThiCHITIETPHIEU(row2.Cells["SOPHIEU"].Value.ToString());
            }
            else
            {
                HienThiCHITIETPHIEU("");
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {    
            if (dtGVPHIEUMUONTRA.RowCount == 0)
            {
                MessageBox.Show("Không có thông tin mượn sách.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if(string.IsNullOrEmpty(txtTinhTrangSach.Text))
            {
                MessageBox.Show("Chưa nhập tình trạng sách khi trả");
                return;
            }    
            DialogResult dr = MessageBox.Show("Có chắc chắn trả sách không ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                if(string.IsNullOrEmpty(txtSoTienPhat.Text))
                {
                    txtSoTienPhat.Text = "0";
                }    
                DataGridViewRow row = this.dtGVPHIEUMUONTRA.Rows[dtGVPHIEUMUONTRA.CurrentCell.RowIndex];
                DataGridViewRow rowCT = this.dtGVCHITIETPHIEU.Rows[dtGVCHITIETPHIEU.CurrentCell.RowIndex];
                dbcts.SuaTrangThaiSachKhiTra(row.Cells[0].Value.ToString(), rowCT.Cells[1].Value.ToString(),txtTinhTrangSach.Text,decimal.Parse(txtSoTienPhat.Text));
                HienThiCHITIETPHIEU(row.Cells["SOPHIEU"].Value.ToString());
                int key = 0;
                for (int i = 0; i < dtGVCHITIETPHIEU.Rows.Count; i++)
                {
                    string value = dtGVCHITIETPHIEU.Rows[i].Cells[6].Value.ToString();
                    if(!string.IsNullOrEmpty(value))
                    {
                        key = key + 1;
                    }    
                }

                if (dtGVCHITIETPHIEU.Rows.Count == key)
                {
                    db.TraSach(row.Cells[0].Value.ToString());
                }    
                MessageBox.Show("Trả sách thành công ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1);
            }
            else
                return;
            
            HienThiPHIEUMUONTRA();
            if (dtGVPHIEUMUONTRA.Rows.Count > 0)
            {
                var row2 = this.dtGVPHIEUMUONTRA.Rows[0];
                HienThiCHITIETPHIEU(row2.Cells["SOPHIEU"].Value.ToString());
            }
            else
            {
                HienThiCHITIETPHIEU("");
            }
        }

        private void txtSoTienPhat_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}
