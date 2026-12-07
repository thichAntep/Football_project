namespace QuanLySanBong.GUI
{
    partial class FormDangNhap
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
            lblTieuDe = new Label();
            lblTenDangNhap = new Label();
            lblMatKhau = new Label();
            txtTenDangNhap = new TextBox();
            txtMatKhau = new TextBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            btnDangKy = new Button();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(37, 99, 235);
            lblTieuDe.Location = new Point(153, 38);
            lblTieuDe.Margin = new Padding(6, 0, 6, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(594, 55);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "ĐĂNG NHẬP HỆ THỐNG";
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTenDangNhap.ForeColor = Color.FromArgb(30, 41, 59);
            lblTenDangNhap.Location = new Point(62, 168);
            lblTenDangNhap.Margin = new Padding(6, 0, 6, 0);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(203, 31);
            lblTenDangNhap.TabIndex = 1;
            lblTenDangNhap.Text = "Tên đăng nhập:";
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMatKhau.ForeColor = Color.FromArgb(30, 41, 59);
            lblMatKhau.Location = new Point(132, 257);
            lblMatKhau.Margin = new Padding(6, 0, 6, 0);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(133, 31);
            lblMatKhau.TabIndex = 2;
            lblMatKhau.Text = "Mật khẩu:";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTenDangNhap.Location = new Point(302, 168);
            txtTenDangNhap.Margin = new Padding(6);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(461, 38);
            txtTenDangNhap.TabIndex = 3;
            //
            // txtMatKhau
            //
            txtMatKhau.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatKhau.Location = new Point(302, 254);
            txtMatKhau.Margin = new Padding(6);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(461, 38);
            txtMatKhau.TabIndex = 4;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // btnDangNhap
            //
            btnDangNhap.BackColor = Color.FromArgb(37, 99, 235);
            btnDangNhap.Cursor = Cursors.Hand;
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnDangNhap.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(167, 426);
            btnDangNhap.Margin = new Padding(6);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(214, 81);
            btnDangNhap.TabIndex = 5;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            //
            // btnThoat
            //
            btnThoat.BackColor = Color.White;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnThoat.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnThoat.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnThoat.ForeColor = Color.FromArgb(30, 41, 59);
            btnThoat.Location = new Point(700, 535);
            btnThoat.Margin = new Padding(6);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(176, 62);
            btnThoat.TabIndex = 6;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            //
            // btnDangKy
            //
            btnDangKy.BackColor = Color.White;
            btnDangKy.Cursor = Cursors.Hand;
            btnDangKy.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnDangKy.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnDangKy.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.FromArgb(30, 41, 59);
            btnDangKy.Location = new Point(533, 426);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(214, 81);
            btnDangKy.TabIndex = 7;
            btnDangKy.Text = "Đăng Ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            //
            // FormDangNhap
            //
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            CancelButton = btnThoat;
            ClientSize = new Size(891, 619);
            Controls.Add(btnDangKy);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(txtMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblMatKhau);
            Controls.Add(lblTenDangNhap);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(6);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý sân bóng";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;
        private Button btnDangKy;
    }
}
