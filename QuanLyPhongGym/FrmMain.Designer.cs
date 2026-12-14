#nullable disable
namespace QuanLyPhongGym
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblNguoiDung = new Label();
            btnHoiVien = new Button();
            btnGoiTap = new Button();
            btnDangKyMoi = new Button();
            btnGiaHanThe = new Button();
            btnHoaDon = new Button();
            btnNhanVien = new Button();
            btnHuanLuyenVien = new Button();
            btnDiemDanh = new Button();
            btnThongKe = new Button();
            btnThoat = new Button();
            SuspendLayout();
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblNguoiDung.Location = new Point(437, 9);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(94, 28);
            lblNguoiDung.TabIndex = 0;
            lblNguoiDung.Text = "Xin chào";
            // 
            // btnHoiVien
            // 
            btnHoiVien.Location = new Point(23, 174);
            btnHoiVien.Margin = new Padding(3, 4, 3, 4);
            btnHoiVien.Name = "btnHoiVien";
            btnHoiVien.Size = new Size(274, 67);
            btnHoiVien.TabIndex = 1;
            btnHoiVien.Text = "Quản lý hội viên";
            btnHoiVien.UseVisualStyleBackColor = true;
            // 
            // btnGoiTap
            // 
            btnGoiTap.Location = new Point(23, 283);
            btnGoiTap.Margin = new Padding(3, 4, 3, 4);
            btnGoiTap.Name = "btnGoiTap";
            btnGoiTap.Size = new Size(274, 67);
            btnGoiTap.TabIndex = 2;
            btnGoiTap.Text = "Quản lý gói tập";
            btnGoiTap.UseVisualStyleBackColor = true;
            // 
            // btnDangKyMoi
            // 
            btnDangKyMoi.Location = new Point(23, 64);
            btnDangKyMoi.Margin = new Padding(3, 4, 3, 4);
            btnDangKyMoi.Name = "btnDangKyMoi";
            btnDangKyMoi.Size = new Size(274, 67);
            btnDangKyMoi.TabIndex = 3;
            btnDangKyMoi.Text = "Đăng ký dịch vụ";
            btnDangKyMoi.UseVisualStyleBackColor = true;
            btnDangKyMoi.Click += btnDangKyMoi_Click;
            // 
            // btnGiaHanThe
            // 
            btnGiaHanThe.Location = new Point(349, 283);
            btnGiaHanThe.Margin = new Padding(3, 4, 3, 4);
            btnGiaHanThe.Name = "btnGiaHanThe";
            btnGiaHanThe.Size = new Size(274, 67);
            btnGiaHanThe.TabIndex = 4;
            btnGiaHanThe.Text = "Gia hạn thẻ";
            btnGiaHanThe.UseVisualStyleBackColor = true;
            // 
            // btnHoaDon
            // 
            btnHoaDon.Location = new Point(349, 174);
            btnHoaDon.Margin = new Padding(3, 4, 3, 4);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(274, 67);
            btnHoaDon.TabIndex = 5;
            btnHoaDon.Text = "Quản lý hóa đơn";
            btnHoaDon.UseVisualStyleBackColor = true;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Location = new Point(349, 64);
            btnNhanVien.Margin = new Padding(3, 4, 3, 4);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(274, 67);
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "Quản lý nhân viên";
            btnNhanVien.UseVisualStyleBackColor = true;
            // 
            // btnHuanLuyenVien
            // 
            btnHuanLuyenVien.Location = new Point(683, 283);
            btnHuanLuyenVien.Margin = new Padding(3, 4, 3, 4);
            btnHuanLuyenVien.Name = "btnHuanLuyenVien";
            btnHuanLuyenVien.Size = new Size(274, 67);
            btnHuanLuyenVien.TabIndex = 7;
            btnHuanLuyenVien.Text = "Quản lý huấn luyện viên";
            btnHuanLuyenVien.UseVisualStyleBackColor = true;
            // 
            // btnDiemDanh
            // 
            btnDiemDanh.Location = new Point(683, 64);
            btnDiemDanh.Margin = new Padding(3, 4, 3, 4);
            btnDiemDanh.Name = "btnDiemDanh";
            btnDiemDanh.Size = new Size(274, 67);
            btnDiemDanh.TabIndex = 8;
            btnDiemDanh.Text = "Điểm danh";
            btnDiemDanh.UseVisualStyleBackColor = true;


            btnDiemDanh.Click += btnDiemDanh_Click;

            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(683, 174);
            btnThongKe.Margin = new Padding(3, 4, 3, 4);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(274, 67);
            btnThongKe.TabIndex = 9;
            btnThongKe.Text = "Thống kê doanh thu";
            btnThongKe.UseVisualStyleBackColor = true;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(349, 421);
            btnThoat.Margin = new Padding(3, 4, 3, 4);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(274, 67);
            btnThoat.TabIndex = 10;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(981, 547);
            Controls.Add(btnThoat);
            Controls.Add(btnThongKe);
            Controls.Add(btnDiemDanh);
            Controls.Add(btnHuanLuyenVien);
            Controls.Add(btnNhanVien);
            Controls.Add(btnHoaDon);
            Controls.Add(btnGiaHanThe);
            Controls.Add(btnDangKyMoi);
            Controls.Add(btnGoiTap);
            Controls.Add(btnHoiVien);
            Controls.Add(lblNguoiDung);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý phòng gym";
            Load += FrmMain_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNguoiDung;
        private Button btnHoiVien;
        private Button btnGoiTap;
        private Button btnDangKyMoi;
        private Button btnGiaHanThe;
        private Button btnHoaDon;
        private Button btnNhanVien;
        private Button btnHuanLuyenVien;
        private Button btnDiemDanh;
        private Button btnThongKe;
        private Button btnThoat;
    }
}
