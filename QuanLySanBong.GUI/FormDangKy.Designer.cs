namespace QuanLySanBong.GUI
{
    partial class FormDangKy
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
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblNhapLaiMatKhau = new Label();
            txtNhapLaiMatKhau = new TextBox();
            btnDangKy = new Button();
            btnQuaylai = new Button();
            SuspendLayout();
            //
            // lblHoTen
            //
            lblHoTen.AutoSize = true;
            lblHoTen.ForeColor = Color.FromArgb(30, 41, 59);
            lblHoTen.Location = new Point(194, 98);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(95, 32);
            lblHoTen.TabIndex = 8;
            lblHoTen.Text = "Họ Tên:";
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(401, 91);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(372, 39);
            txtHoTen.TabIndex = 0;
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.ForeColor = Color.FromArgb(30, 41, 59);
            lblTenDangNhap.Location = new Point(142, 161);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(193, 32);
            lblTenDangNhap.TabIndex = 9;
            lblTenDangNhap.Text = "Tên Đăng Nhập: ";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(401, 154);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(372, 39);
            txtTenDangNhap.TabIndex = 1;
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.ForeColor = Color.FromArgb(30, 41, 59);
            lblMatKhau.Location = new Point(172, 220);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(129, 32);
            lblMatKhau.TabIndex = 10;
            lblMatKhau.Text = "Mật Khẩu: ";
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(401, 213);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(372, 39);
            txtMatKhau.TabIndex = 2;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblNhapLaiMatKhau
            //
            lblNhapLaiMatKhau.AutoSize = true;
            lblNhapLaiMatKhau.ForeColor = Color.FromArgb(30, 41, 59);
            lblNhapLaiMatKhau.Location = new Point(108, 282);
            lblNhapLaiMatKhau.Name = "lblNhapLaiMatKhau";
            lblNhapLaiMatKhau.Size = new Size(230, 32);
            lblNhapLaiMatKhau.TabIndex = 11;
            lblNhapLaiMatKhau.Text = "Nhập Lại Mật Khẩu: ";
            //
            // txtNhapLaiMatKhau
            //
            txtNhapLaiMatKhau.Location = new Point(401, 275);
            txtNhapLaiMatKhau.Name = "txtNhapLaiMatKhau";
            txtNhapLaiMatKhau.Size = new Size(372, 39);
            txtNhapLaiMatKhau.TabIndex = 3;
            txtNhapLaiMatKhau.UseSystemPasswordChar = true;
            //
            // btnDangKy
            //
            btnDangKy.BackColor = Color.FromArgb(37, 99, 235);
            btnDangKy.Cursor = Cursors.Hand;
            btnDangKy.FlatAppearance.BorderSize = 0;
            btnDangKy.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnDangKy.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(272, 345);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(150, 46);
            btnDangKy.TabIndex = 4;
            btnDangKy.Text = "Đăng Ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            //
            // btnQuaylai
            //
            btnQuaylai.BackColor = Color.White;
            btnQuaylai.Cursor = Cursors.Hand;
            btnQuaylai.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnQuaylai.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnQuaylai.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnQuaylai.FlatStyle = FlatStyle.Flat;
            btnQuaylai.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuaylai.ForeColor = Color.FromArgb(30, 41, 59);
            btnQuaylai.Location = new Point(736, 345);
            btnQuaylai.Name = "btnQuaylai";
            btnQuaylai.Size = new Size(150, 46);
            btnQuaylai.TabIndex = 5;
            btnQuaylai.Text = "Quay Lại";
            btnQuaylai.UseVisualStyleBackColor = false;
            btnQuaylai.Click += btnQuayLai_Click;
            //
            // FormDangKy
            //
            AcceptButton = btnDangKy;
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            CancelButton = btnQuaylai;
            ClientSize = new Size(1106, 450);
            Controls.Add(btnQuaylai);
            Controls.Add(btnDangKy);
            Controls.Add(txtNhapLaiMatKhau);
            Controls.Add(lblNhapLaiMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(txtHoTen);
            Controls.Add(lblHoTen);
            Name = "FormDangKy";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng ký tài khoản nhân viên";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblNhapLaiMatKhau;
        private TextBox txtNhapLaiMatKhau;
        private Button btnDangKy;
        private Button btnQuaylai;
    }
}
