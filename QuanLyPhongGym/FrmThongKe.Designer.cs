namespace QuanLyPhongGym
{
    partial class FrmThongKe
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
            dtpTuNgay = new DateTimePicker();
            label3 = new Label();
            dtpDenNgay = new DateTimePicker();
            btnThongKe = new Button();
            btnTatCa = new Button();
            dgvDoanhThu = new DataGridView();
            lblSoHoaDon = new Label();
            lblTongDoanhThu = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(279, 9);
            label1.Name = "label1";
            label1.Size = new Size(329, 38);
            label1.TabIndex = 0;
            label1.Text = "THỐNG KÊ DOANH THU";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 74);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 1;
            label2.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Location = new Point(150, 74);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(218, 27);
            dtpTuNgay.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 131);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 3;
            label3.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Location = new Point(150, 131);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(250, 27);
            dtpDenNgay.TabIndex = 4;
            // 
            // btnThongKe
            // 
            btnThongKe.Location = new Point(150, 184);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(94, 29);
            btnThongKe.TabIndex = 5;
            btnThongKe.Text = "Thống kê";
            btnThongKe.UseVisualStyleBackColor = true;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnTatCa
            // 
            btnTatCa.Location = new Point(274, 184);
            btnTatCa.Name = "btnTatCa";
            btnTatCa.Size = new Size(94, 29);
            btnTatCa.TabIndex = 6;
            btnTatCa.Text = "Xem tất cả";
            btnTatCa.UseVisualStyleBackColor = true;
            btnTatCa.Click += btnTatCa_Click;
            // 
            // dgvDoanhThu
            // 
            dgvDoanhThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDoanhThu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDoanhThu.Location = new Point(46, 232);
            dgvDoanhThu.Name = "dgvDoanhThu";
            dgvDoanhThu.RowHeadersWidth = 51;
            dgvDoanhThu.Size = new Size(770, 188);
            dgvDoanhThu.TabIndex = 7;
            // 
            // lblSoHoaDon
            // 
            lblSoHoaDon.AutoSize = true;
            lblSoHoaDon.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSoHoaDon.Location = new Point(193, 435);
            lblSoHoaDon.Name = "lblSoHoaDon";
            lblSoHoaDon.Size = new Size(175, 25);
            lblSoHoaDon.TabIndex = 8;
            lblSoHoaDon.Text = "Tổng số hóa đơn: 0";
            // 
            // lblTongDoanhThu
            // 
            lblTongDoanhThu.AutoSize = true;
            lblTongDoanhThu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTongDoanhThu.Location = new Point(193, 466);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Size = new Size(236, 28);
            lblTongDoanhThu.TabIndex = 9;
            lblTongDoanhThu.Text = "Tổng doanh thu: 0 VNĐ";
            // 
            // FrmThongKe
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 503);
            Controls.Add(lblTongDoanhThu);
            Controls.Add(lblSoHoaDon);
            Controls.Add(dgvDoanhThu);
            Controls.Add(btnTatCa);
            Controls.Add(btnThongKe);
            Controls.Add(dtpDenNgay);
            Controls.Add(label3);
            Controls.Add(dtpTuNgay);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FrmThongKe";
            Text = "FrmThongKe";
            Load += FrmThongKe_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDoanhThu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dtpTuNgay;
        private Label label3;
        private DateTimePicker dtpDenNgay;
        private Button btnThongKe;
        private Button btnTatCa;
        private DataGridView dgvDoanhThu;
        private Label lblSoHoaDon;
        private Label lblTongDoanhThu;
    }
}