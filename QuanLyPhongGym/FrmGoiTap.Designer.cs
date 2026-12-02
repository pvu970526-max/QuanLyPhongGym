namespace QuanLyPhongGym
{
    partial class FrmGoiTap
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
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnTim = new Button();
            txtTimKiem = new TextBox();
            label8 = new Label();
            dgvGoiTap = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtMaGoi = new TextBox();
            txtTenGoi = new TextBox();
            txtMoTa = new TextBox();
            nudSoNgay = new NumericUpDown();
            nudGiaTien = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvGoiTap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNgay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaTien).BeginInit();
            SuspendLayout();
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(516, 56);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 21;
            btnLamMoi.Text = "Làm Mới ";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(654, 56);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 20;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(516, 129);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 19;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(654, 129);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 18;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(332, 35);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(55, 29);
            btnTim.TabIndex = 23;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(121, 36);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(205, 27);
            txtTimKiem.TabIndex = 22;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(12, 39);
            label8.Name = "label8";
            label8.Size = new Size(76, 20);
            label8.TabIndex = 24;
            label8.Text = "Tìm Kiếm ";
            // 
            // dgvGoiTap
            // 
            dgvGoiTap.AllowUserToAddRows = false;
            dgvGoiTap.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvGoiTap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGoiTap.BackgroundColor = Color.White;
            dgvGoiTap.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGoiTap.Location = new Point(2, 273);
            dgvGoiTap.MultiSelect = false;
            dgvGoiTap.Name = "dgvGoiTap";
            dgvGoiTap.ReadOnly = true;
            dgvGoiTap.RowHeadersWidth = 51;
            dgvGoiTap.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGoiTap.Size = new Size(879, 376);
            dgvGoiTap.TabIndex = 25;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 83);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 26;
            label1.Text = "Mã Gói";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 120);
            label2.Name = "label2";
            label2.Size = new Size(59, 20);
            label2.TabIndex = 27;
            label2.Text = "Tên Gói";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 159);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 28;
            label3.Text = "Số Ngày";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 200);
            label4.Name = "label4";
            label4.Size = new Size(104, 20);
            label4.TabIndex = 29;
            label4.Text = "Giá Tiền(VNĐ)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 239);
            label5.Name = "label5";
            label5.Size = new Size(51, 20);
            label5.TabIndex = 30;
            label5.Text = "Mô Tả";
            // 
            // txtMaGoi
            // 
            txtMaGoi.Location = new Point(121, 80);
            txtMaGoi.Name = "txtMaGoi";
            txtMaGoi.ReadOnly = true;
            txtMaGoi.Size = new Size(205, 27);
            txtMaGoi.TabIndex = 31;
            // 
            // txtTenGoi
            // 
            txtTenGoi.Location = new Point(121, 117);
            txtTenGoi.Name = "txtTenGoi";
            txtTenGoi.Size = new Size(205, 27);
            txtTenGoi.TabIndex = 32;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(121, 236);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(205, 27);
            txtMoTa.TabIndex = 33;
            // 
            // nudSoNgay
            // 
            nudSoNgay.Location = new Point(121, 152);
            nudSoNgay.Name = "nudSoNgay";
            nudSoNgay.Size = new Size(205, 27);
            nudSoNgay.TabIndex = 34;
            // 
            // nudGiaTien
            // 
            nudGiaTien.Location = new Point(121, 198);
            nudGiaTien.Name = "nudGiaTien";
            nudGiaTien.Size = new Size(205, 27);
            nudGiaTien.TabIndex = 35;
            // 
            // FrmGoiTap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 653);
            Controls.Add(nudGiaTien);
            Controls.Add(nudSoNgay);
            Controls.Add(txtMoTa);
            Controls.Add(txtTenGoi);
            Controls.Add(txtMaGoi);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvGoiTap);
            Controls.Add(label8);
            Controls.Add(btnTim);
            Controls.Add(txtTimKiem);
            Controls.Add(btnLamMoi);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Name = "FrmGoiTap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Gói Tập ";
            Load += FrmGoiTap_Load;
            ((System.ComponentModel.ISupportInitialize)dgvGoiTap).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSoNgay).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudGiaTien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Button btnTim;
        private TextBox txtTimKiem;
        private Label label8;
        private DataGridView dgvGoiTap;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtMaGoi;
        private TextBox txtTenGoi;
        private TextBox txtMoTa;
        private NumericUpDown nudSoNgay;
        private NumericUpDown nudGiaTien;
    }
}