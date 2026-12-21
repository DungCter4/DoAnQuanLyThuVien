namespace QuanLyThuVien.Views
{
    partial class frmTraSach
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmTraSach));
            this.btnThem = new System.Windows.Forms.Button();
            this.btnTim = new System.Windows.Forms.Button();
            this.dtGVCHITIETPHIEU = new System.Windows.Forms.DataGridView();
            this.dtGVPHIEUMUONTRA = new System.Windows.Forms.DataGridView();
            this.dtNGAYLAPTo = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtNGAYLAPFrom = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.txtTinhTrangSach = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSoTienPhat = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dtGVCHITIETPHIEU)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGVPHIEUMUONTRA)).BeginInit();
            this.SuspendLayout();
            // 
            // btnThem
            // 
            this.btnThem.BackColor = System.Drawing.SystemColors.Control;
            this.btnThem.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThem.ForeColor = System.Drawing.Color.Black;
            this.btnThem.Location = new System.Drawing.Point(766, 326);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(217, 35);
            this.btnThem.TabIndex = 313;
            this.btnThem.Text = "Trả sách";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.SystemColors.Control;
            this.btnTim.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.ForeColor = System.Drawing.Color.Black;
            this.btnTim.Location = new System.Drawing.Point(718, 8);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(87, 35);
            this.btnTim.TabIndex = 311;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // dtGVCHITIETPHIEU
            // 
            this.dtGVCHITIETPHIEU.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtGVCHITIETPHIEU.BackgroundColor = System.Drawing.Color.White;
            this.dtGVCHITIETPHIEU.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGVCHITIETPHIEU.Location = new System.Drawing.Point(2, 367);
            this.dtGVCHITIETPHIEU.Name = "dtGVCHITIETPHIEU";
            this.dtGVCHITIETPHIEU.Size = new System.Drawing.Size(981, 192);
            this.dtGVCHITIETPHIEU.TabIndex = 309;
            // 
            // dtGVPHIEUMUONTRA
            // 
            this.dtGVPHIEUMUONTRA.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dtGVPHIEUMUONTRA.BackgroundColor = System.Drawing.Color.White;
            this.dtGVPHIEUMUONTRA.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtGVPHIEUMUONTRA.Location = new System.Drawing.Point(2, 56);
            this.dtGVPHIEUMUONTRA.Name = "dtGVPHIEUMUONTRA";
            this.dtGVPHIEUMUONTRA.Size = new System.Drawing.Size(981, 264);
            this.dtGVPHIEUMUONTRA.TabIndex = 308;
            this.dtGVPHIEUMUONTRA.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtGVPHIEUMUONTRA_CellClick);
            // 
            // dtNGAYLAPTo
            // 
            this.dtNGAYLAPTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNGAYLAPTo.Location = new System.Drawing.Point(519, 16);
            this.dtNGAYLAPTo.Name = "dtNGAYLAPTo";
            this.dtNGAYLAPTo.Size = new System.Drawing.Size(162, 20);
            this.dtNGAYLAPTo.TabIndex = 317;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(438, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 16);
            this.label1.TabIndex = 316;
            this.label1.Text = "Đến ngày";
            // 
            // dtNGAYLAPFrom
            // 
            this.dtNGAYLAPFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtNGAYLAPFrom.Location = new System.Drawing.Point(209, 16);
            this.dtNGAYLAPFrom.Name = "dtNGAYLAPFrom";
            this.dtNGAYLAPFrom.Size = new System.Drawing.Size(173, 20);
            this.dtNGAYLAPFrom.TabIndex = 315;
            this.dtNGAYLAPFrom.Value = new System.DateTime(2020, 1, 1, 0, 0, 0, 0);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(128, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 314;
            this.label3.Text = "Ngày lập";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.Location = new System.Drawing.Point(73, 337);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(136, 16);
            this.label12.TabIndex = 319;
            this.label12.Text = "Tình trạng sách khi trả";
            // 
            // txtTinhTrangSach
            // 
            this.txtTinhTrangSach.Location = new System.Drawing.Point(225, 335);
            this.txtTinhTrangSach.Name = "txtTinhTrangSach";
            this.txtTinhTrangSach.Size = new System.Drawing.Size(213, 20);
            this.txtTinhTrangSach.TabIndex = 318;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label2.Location = new System.Drawing.Point(465, 336);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 16);
            this.label2.TabIndex = 321;
            this.label2.Text = "Số tiền phạt";
            // 
            // txtSoTienPhat
            // 
            this.txtSoTienPhat.Location = new System.Drawing.Point(547, 334);
            this.txtSoTienPhat.Name = "txtSoTienPhat";
            this.txtSoTienPhat.Size = new System.Drawing.Size(213, 20);
            this.txtSoTienPhat.TabIndex = 320;
            this.txtSoTienPhat.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSoTienPhat_KeyPress);
            // 
            // frmTraSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(984, 567);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSoTienPhat);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.txtTinhTrangSach);
            this.Controls.Add(this.dtNGAYLAPTo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtNGAYLAPFrom);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.dtGVCHITIETPHIEU);
            this.Controls.Add(this.dtGVPHIEUMUONTRA);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmTraSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trả sách";
            this.Load += new System.EventHandler(this.frmTraSach_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtGVCHITIETPHIEU)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtGVPHIEUMUONTRA)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dtGVCHITIETPHIEU;
        private System.Windows.Forms.DataGridView dtGVPHIEUMUONTRA;
        private System.Windows.Forms.DateTimePicker dtNGAYLAPTo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtNGAYLAPFrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtTinhTrangSach;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSoTienPhat;
    }
}