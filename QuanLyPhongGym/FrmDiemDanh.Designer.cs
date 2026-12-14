namespace QuanLyPhongGym
{
    partial class FrmDiemDanh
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
            label1 = new Label();
            label2 = new Label();
            cboHoiVien = new ComboBox();
            btnCheckIn = new Button();
            btnCheckOut = new Button();
            btnLamMoi = new Button();
            dgvDiemDanh = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvDiemDanh).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(22, 21);
            label1.Name = "label1";
            label1.Size = new Size(249, 31);
            label1.TabIndex = 0;
            label1.Text = "ĐIỂM DANH HỘI VIÊN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(312, 32);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 1;
            label2.Text = "HỘI VIÊN";
            // 
            // cboHoiVien
            // 
            cboHoiVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHoiVien.FormattingEnabled = true;
            cboHoiVien.Location = new Point(409, 29);
            cboHoiVien.Name = "cboHoiVien";
            cboHoiVien.Size = new Size(302, 28);
            cboHoiVien.TabIndex = 2;
            // 
            // btnCheckIn
            // 
            btnCheckIn.Location = new Point(312, 107);
            btnCheckIn.Name = "btnCheckIn";
            btnCheckIn.Size = new Size(94, 29);
            btnCheckIn.TabIndex = 3;
            btnCheckIn.Text = "Check-in";
            btnCheckIn.UseVisualStyleBackColor = true;
            btnCheckIn.Click += btnCheckIn_Click_1;
            // 
            // btnCheckOut
            // 
            btnCheckOut.Location = new Point(446, 107);
            btnCheckOut.Name = "btnCheckOut";
            btnCheckOut.Size = new Size(94, 29);
            btnCheckOut.TabIndex = 4;
            btnCheckOut.Text = "Check-out";
            btnCheckOut.UseVisualStyleBackColor = true;
            btnCheckOut.Click += btnCheckOut_Click_1;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(599, 110);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 5;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            // 
            // dgvDiemDanh
            // 
            dgvDiemDanh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiemDanh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDiemDanh.Location = new Point(153, 197);
            dgvDiemDanh.Name = "dgvDiemDanh";
            dgvDiemDanh.RowHeadersWidth = 51;
            dgvDiemDanh.Size = new Size(558, 220);
            dgvDiemDanh.TabIndex = 6;
            // 
            // FrmDiemDanh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 453);
            Controls.Add(dgvDiemDanh);
            Controls.Add(btnLamMoi);
            Controls.Add(btnCheckOut);
            Controls.Add(btnCheckIn);
            Controls.Add(cboHoiVien);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmDiemDanh";
            Text = "FrmDiemDanh";
            Load += FrmDiemDanh_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDiemDanh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox cboHoiVien;
        private Button btnCheckIn;
        private Button btnCheckOut;
        private Button btnLamMoi;
        private DataGridView dgvDiemDanh;
    }
}