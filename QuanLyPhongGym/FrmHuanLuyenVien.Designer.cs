namespace QuanLyPhongGym
{
    partial class FrmHuanLuyenVien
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
            txtMaHLV = new TextBox();
            txtHoTen = new TextBox();
            txtSDT = new TextBox();
            txtChuyenMon = new TextBox();
            cboTrangThai = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvHLV = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvHLV).BeginInit();
            SuspendLayout();
            // 
            // txtMaHLV
            // 
            txtMaHLV.Location = new Point(98, 77);
            txtMaHLV.Name = "txtMaHLV";
            txtMaHLV.Size = new Size(125, 27);
            txtMaHLV.TabIndex = 0;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(98, 131);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(125, 27);
            txtHoTen.TabIndex = 1;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(513, 80);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(125, 27);
            txtSDT.TabIndex = 2;
            // 
            // txtChuyenMon
            // 
            txtChuyenMon.Location = new Point(513, 26);
            txtChuyenMon.Name = "txtChuyenMon";
            txtChuyenMon.Size = new Size(125, 27);
            txtChuyenMon.TabIndex = 3;
            // 
            // cboTrangThai
            // 
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(513, 134);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(274, 28);
            cboTrangThai.TabIndex = 5;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(98, 200);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(240, 200);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(367, 200);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(513, 200);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(98, 27);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(125, 27);
            txtTimKiem.TabIndex = 10;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(260, 26);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(94, 29);
            btnTimKiem.TabIndex = 11;
            btnTimKiem.Text = "Tìm ";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // dgvHLV
            // 
            dgvHLV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHLV.Location = new Point(113, 261);
            dgvHLV.Name = "dgvHLV";
            dgvHLV.RowHeadersWidth = 51;
            dgvHLV.Size = new Size(574, 188);
            dgvHLV.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 80);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 13;
            label1.Text = "Mã HLV:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 134);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 14;
            label2.Text = "Họ và tên:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(436, 87);
            label3.Name = "label3";
            label3.Size = new Size(38, 20);
            label3.TabIndex = 15;
            label3.Text = "SDT:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(411, 26);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 16;
            label4.Text = "Chuyên môn:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(411, 142);
            label6.Name = "label6";
            label6.Size = new Size(78, 20);
            label6.TabIndex = 18;
            label6.Text = "Trạng thái:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 30);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 20;
            label7.Text = "Tìm kiếm:";
            // 
            // FrmHuanLuyenVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvHLV);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(cboTrangThai);
            Controls.Add(txtChuyenMon);
            Controls.Add(txtSDT);
            Controls.Add(txtHoTen);
            Controls.Add(txtMaHLV);
            Name = "FrmHuanLuyenVien";
            Text = "FrmHuanLuyenVien";
            Load += FrmHuanLuyenVien_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHLV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMaHLV;
        private TextBox txtHoTen;
        private TextBox txtSDT;
        private TextBox txtChuyenMon;
        private ComboBox cboTrangThai;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvHLV;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private Label label7;
    }
}