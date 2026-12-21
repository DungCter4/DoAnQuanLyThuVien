namespace QuanLyThuVien.Views
{
    partial class frmMuonSach
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMuonSach));
            this.dtGVPHIEUMUONTRA = new System.Windows.Forms.DataGridView();
            this.dtGVCHITIETPHIEU = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.btnTim = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.btnSua = new System.Windows.Forms.Button();
            this.btnThem = new System.Windows.Forms.Button();
            this.dtNGAYLAPFrom = new System.Windows.Forms.DateTimePicker();
            this.dtNGAYLAPTo = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtGVPHIEUMUONTRA)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGVCHITIETPHIEU)).BeginInit();
            this.SuspendLayout();
            // 
            // dtGVPHIEUMUONTRA
            // 
            this.dtGVPHIEUMUONTRA.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtGVPHIEUMUONTRA.BackgroundColor = System.Drawing.Color.White;
            this.dtGVPHIEUMUONTRA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGVPHIEUMUONTRA.Location = new System.Drawing.Point(1, 76);
            this.dtGVPHIEUMUONTRA.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtGVPHIEUMUONTRA.Name = "dtGVPHIEUMUONTRA";
            this.dtGVPHIEUMUONTRA.Size = new System.Drawing.Size(1308, 378);
            this.dtGVPHIEUMUONTRA.TabIndex = 261;
            this.dtGVPHIEUMUONTRA.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGVPHIEUMUONTRA_CellClick);
            this.dtGVPHIEUMUONTRA.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGVPHIEUMUONTRA_CellContentClick);
            // 
            // dtGVCHITIETPHIEU
            // 
            this.dtGVCHITIETPHIEU.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtGVCHITIETPHIEU.BackgroundColor = System.Drawing.Color.White;
            this.dtGVCHITIETPHIEU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGVCHITIETPHIEU.Location = new System.Drawing.Point(1, 459);
            this.dtGVCHITIETPHIEU.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtGVCHITIETPHIEU.Name = "dtGVCHITIETPHIEU";
            this.dtGVCHITIETPHIEU.Size = new System.Drawing.Size(1308, 236);
            this.dtGVCHITIETPHIEU.TabIndex = 262;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(425, 27);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 294;
            this.label3.Text = "Ngày lập";
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.SystemColors.Control;
            this.btnTim.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.ForeColor = System.Drawing.Color.Black;
            this.btnTim.Location = new System.Drawing.Point(1193, 21);
            this.btnTim.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(116, 43);
            this.btnTim.TabIndex = 295;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.BackColor = System.Drawing.SystemColors.Control;
            this.btnXoa.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ForeColor = System.Drawing.Color.Black;
            this.btnXoa.Location = new System.Drawing.Point(269, 17);
            this.btnXoa.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(119, 43);
            this.btnXoa.TabIndex = 299;
            this.btnXoa.Text = "Xóa phiếu";
            this.btnXoa.UseVisualStyleBackColor = false;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // btnSua
            // 
            this.btnSua.BackColor = System.Drawing.SystemColors.Control;
            this.btnSua.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ForeColor = System.Drawing.Color.Black;
            this.btnSua.Location = new System.Drawing.Point(143, 17);
            this.btnSua.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(119, 43);
            this.btnSua.TabIndex = 298;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = false;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.SystemColors.Control;
            this.btnThem.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.Black;
            this.btnThem.Location = new System.Drawing.Point(16, 17);
            this.btnThem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(119, 43);
            this.btnThem.TabIndex = 297;
            this.btnThem.Text = "Tạo phiếu";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // dtNGAYLAPFrom
            // 
            this.dtNGAYLAPFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNGAYLAPFrom.Location = new System.Drawing.Point(533, 27);
            this.dtNGAYLAPFrom.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtNGAYLAPFrom.Name = "dtNGAYLAPFrom";
            this.dtNGAYLAPFrom.Size = new System.Drawing.Size(229, 22);
            this.dtNGAYLAPFrom.TabIndex = 307;
            this.dtNGAYLAPFrom.Value = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            // 
            // dtNGAYLAPTo
            // 
            this.dtNGAYLAPTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNGAYLAPTo.Location = new System.Drawing.Point(947, 27);
            this.dtNGAYLAPTo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtNGAYLAPTo.Name = "dtNGAYLAPTo";
            this.dtNGAYLAPTo.Size = new System.Drawing.Size(215, 22);
            this.dtNGAYLAPTo.TabIndex = 309;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(839, 27);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 308;
            this.label1.Text = "Đến ngày";
            // 
            // frmMuonSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1312, 698);
            this.Controls.Add(this.dtNGAYLAPTo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtNGAYLAPFrom);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtGVCHITIETPHIEU);
            this.Controls.Add(this.dtGVPHIEUMUONTRA);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmMuonSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phiếu mượn sách";
            this.Load += new System.EventHandler(this.frmMuonSach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtGVPHIEUMUONTRA)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGVCHITIETPHIEU)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtGVPHIEUMUONTRA;
        private System.Windows.Forms.DataGridView dtGVCHITIETPHIEU;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.DateTimePicker dtNGAYLAPFrom;
        private System.Windows.Forms.DateTimePicker dtNGAYLAPTo;
        private System.Windows.Forms.Label label1;
    }
}