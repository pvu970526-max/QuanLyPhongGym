namespace quanlyphonggym
{
    partial class FrmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private DataGridView dgvNhanVien;
        private ComboBox cboVaiTro;
        private TextBox txtMaNV;
        private TextBox txtHoTen;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Label lblMaNV;
        private Label lblHoTen;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private Label lblVaiTro;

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
            components = new System.ComponentModel.Container();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            dgvNhanVien = new DataGridView();
            cboVaiTro = new ComboBox();
            txtMaNV = new TextBox();
            txtHoTen = new TextBox();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            lblMaNV = new Label();
            lblHoTen = new Label();
            lblTenDangNhap = new Label();
            lblMatKhau = new Label();
            lblVaiTro = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            // 
            // Labels and input controls
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.Location = new Point(20, 20);
            lblMaNV.Text = "Mã NV";
            txtMaNV.Location = new Point(140, 16);
            txtMaNV.Size = new Size(220, 27);
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(20, 58);
            lblHoTen.Text = "Họ tên";
            txtHoTen.Location = new Point(140, 54);
            txtHoTen.Size = new Size(220, 27);
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(20, 96);
            lblTenDangNhap.Text = "Tên đăng nhập";
            txtTenDangNhap.Location = new Point(140, 92);
            txtTenDangNhap.Size = new Size(220, 27);
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(20, 134);
            lblMatKhau.Text = "Mật khẩu";
            txtMatKhau.Location = new Point(140, 130);
            txtMatKhau.Size = new Size(220, 27);
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(20, 172);
            lblVaiTro.Text = "Vai trò";
            cboVaiTro.Location = new Point(140, 168);
            cboVaiTro.Size = new Size(220, 28);
            // 
            // Buttons
            // 
            btnThem.Location = new Point(400, 16);
            btnThem.Size = new Size(100, 35);
            btnThem.Text = "Thêm";
            btnSua.Location = new Point(510, 16);
            btnSua.Size = new Size(100, 35);
            btnSua.Text = "Sửa";
            btnXoa.Location = new Point(620, 16);
            btnXoa.Size = new Size(100, 35);
            btnXoa.Text = "Xóa";
            btnLamMoi.Location = new Point(400, 58);
            btnLamMoi.Size = new Size(100, 35);
            btnLamMoi.Text = "Làm mới";
            // 
            // dgvNhanVien
            // 
            dgvNhanVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhanVien.Location = new Point(20, 220);
            dgvNhanVien.Size = new Size(700, 210);
            dgvNhanVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // FrmNhanVien
            // 
            Controls.AddRange(new Control[] { lblMaNV, txtMaNV, lblHoTen, txtHoTen,
                lblTenDangNhap, txtTenDangNhap, lblMatKhau, txtMatKhau, lblVaiTro,
                cboVaiTro, btnThem, btnSua, btnXoa, btnLamMoi, dgvNhanVien });
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "FrmNhanVien";
            Text = "FrmNhanVien";
            Load += FrmNhanVien_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}