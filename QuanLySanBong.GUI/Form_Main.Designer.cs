namespace QuanLySanBong.GUI
{
    partial class Form_Main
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
            pnlMenu = new Panel();
            tlnMenu = new TableLayoutPanel();
            btnTrangChu = new Button();
            btnDatSan = new Button();
            btnDichVu = new Button();
            btnHoaDon = new Button();
            btnBaoCao = new Button();
            btnThemSan = new Button();
            btnKhachHang = new Button();
            btnDangXuat = new Button();
            lblNguoiDung = new Label();
            pnlLogo = new Panel();
            lblTenPhanMem = new Label();
            pnlContent = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            pnlMenu.SuspendLayout();
            tlnMenu.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(15, 35, 75);
            pnlMenu.Controls.Add(tlnMenu);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(lblNguoiDung);
            pnlMenu.Controls.Add(pnlLogo);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(452, 991);
            pnlMenu.TabIndex = 0;
            // 
            // tlnMenu
            // 
            tlnMenu.BackColor = Color.FromArgb(15, 35, 75);
            tlnMenu.ColumnCount = 1;
            tlnMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlnMenu.Controls.Add(btnDichVu, 0, 2);
            tlnMenu.Controls.Add(btnHoaDon, 0, 3);
            tlnMenu.Controls.Add(btnBaoCao, 0, 5);
            tlnMenu.Controls.Add(btnThemSan, 0, 6);
            tlnMenu.Controls.Add(btnKhachHang, 0, 4);
            tlnMenu.Controls.Add(btnTrangChu, 0, 0);
            tlnMenu.Controls.Add(btnDatSan, 0, 1);
            tlnMenu.Dock = DockStyle.Fill;
            tlnMenu.Location = new Point(0, 284);
            tlnMenu.Name = "tlnMenu";
            tlnMenu.Padding = new Padding(22, 26, 22, 0);
            tlnMenu.RowCount = 8;
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            tlnMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlnMenu.Size = new Size(452, 591);
            tlnMenu.TabIndex = 3;
            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = Color.FromArgb(15, 35, 75);
            btnTrangChu.Cursor = Cursors.Hand;
            btnTrangChu.Dock = DockStyle.Fill;
            btnTrangChu.FlatAppearance.BorderSize = 0;
            btnTrangChu.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnTrangChu.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.Font = new Font("Segoe UI Semibold", 10.5F);
            btnTrangChu.ForeColor = Color.FromArgb(226, 232, 240);
            btnTrangChu.Location = new Point(22, 32);
            btnTrangChu.Margin = new Padding(0, 6, 0, 6);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Padding = new Padding(30, 0, 0, 0);
            btnTrangChu.Size = new Size(408, 104);
            btnTrangChu.TabIndex = 0;
            btnTrangChu.TabStop = false;
            btnTrangChu.Text = "🏠   Trang chủ";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // btnDatSan
            // 
            btnDatSan.BackColor = Color.FromArgb(15, 35, 75);
            btnDatSan.Cursor = Cursors.Hand;
            btnDatSan.Dock = DockStyle.Fill;
            btnDatSan.FlatAppearance.BorderSize = 0;
            btnDatSan.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnDatSan.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnDatSan.FlatStyle = FlatStyle.Flat;
            btnDatSan.Font = new Font("Segoe UI Semibold", 10.5F);
            btnDatSan.ForeColor = Color.FromArgb(226, 232, 240);
            btnDatSan.Location = new Point(22, 148);
            btnDatSan.Margin = new Padding(0, 6, 0, 6);
            btnDatSan.Name = "btnDatSan";
            btnDatSan.Padding = new Padding(30, 0, 0, 0);
            btnDatSan.Size = new Size(408, 104);
            btnDatSan.TabIndex = 2;
            btnDatSan.TabStop = false;
            btnDatSan.Text = "📅   Đặt sân";
            btnDatSan.TextAlign = ContentAlignment.MiddleLeft;
            btnDatSan.UseVisualStyleBackColor = false;
            btnDatSan.Click += btnDatSan_Click;
            // 
            // btnDichVu
            // 
            btnDichVu.BackColor = Color.FromArgb(15, 35, 75);
            btnDichVu.Cursor = Cursors.Hand;
            btnDichVu.Dock = DockStyle.Fill;
            btnDichVu.FlatAppearance.BorderSize = 0;
            btnDichVu.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnDichVu.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnDichVu.FlatStyle = FlatStyle.Flat;
            btnDichVu.Font = new Font("Segoe UI Semibold", 10.5F);
            btnDichVu.ForeColor = Color.FromArgb(226, 232, 240);
            btnDichVu.Location = new Point(22, 264);
            btnDichVu.Margin = new Padding(0, 6, 0, 6);
            btnDichVu.Name = "btnDichVu";
            btnDichVu.Padding = new Padding(30, 0, 0, 0);
            btnDichVu.Size = new Size(408, 104);
            btnDichVu.TabIndex = 1;
            btnDichVu.TabStop = false;
            btnDichVu.Text = "\U0001f964   Dịch vụ";
            btnDichVu.TextAlign = ContentAlignment.MiddleLeft;
            btnDichVu.UseVisualStyleBackColor = false;
            btnDichVu.Click += btnDichVu_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.FromArgb(15, 35, 75);
            btnHoaDon.Cursor = Cursors.Hand;
            btnHoaDon.Dock = DockStyle.Fill;
            btnHoaDon.FlatAppearance.BorderSize = 0;
            btnHoaDon.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnHoaDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.Font = new Font("Segoe UI Semibold", 10.5F);
            btnHoaDon.ForeColor = Color.FromArgb(226, 232, 240);
            btnHoaDon.Location = new Point(22, 380);
            btnHoaDon.Margin = new Padding(0, 6, 0, 6);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Padding = new Padding(30, 0, 0, 0);
            btnHoaDon.Size = new Size(408, 104);
            btnHoaDon.TabIndex = 3;
            btnHoaDon.TabStop = false;
            btnHoaDon.Text = "\U0001f9fe   Hóa đơn";
            btnHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnBaoCao
            // 
            btnBaoCao.BackColor = Color.FromArgb(15, 35, 75);
            btnBaoCao.Cursor = Cursors.Hand;
            btnBaoCao.Dock = DockStyle.Fill;
            btnBaoCao.FlatAppearance.BorderSize = 0;
            btnBaoCao.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnBaoCao.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnBaoCao.FlatStyle = FlatStyle.Flat;
            btnBaoCao.Font = new Font("Segoe UI Semibold", 10.5F);
            btnBaoCao.ForeColor = Color.FromArgb(226, 232, 240);
            btnBaoCao.Location = new Point(22, 496);
            btnBaoCao.Margin = new Padding(0, 6, 0, 6);
            btnBaoCao.Name = "btnBaoCao";
            btnBaoCao.Padding = new Padding(30, 0, 0, 0);
            btnBaoCao.Size = new Size(408, 104);
            btnBaoCao.TabIndex = 4;
            btnBaoCao.TabStop = false;
            btnBaoCao.Text = "📊   Báo cáo";
            btnBaoCao.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoCao.UseVisualStyleBackColor = false;
            btnBaoCao.Click += btnBaoCao_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.FromArgb(15, 35, 75);
            btnKhachHang.Cursor = Cursors.Hand;
            btnKhachHang.Dock = DockStyle.Fill;
            btnKhachHang.FlatAppearance.BorderSize = 0;
            btnKhachHang.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnKhachHang.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.Font = new Font("Segoe UI Semibold", 10.5F);
            btnKhachHang.ForeColor = Color.FromArgb(226, 232, 240);
            btnKhachHang.Location = new Point(22, 496);
            btnKhachHang.Margin = new Padding(0, 6, 0, 6);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Padding = new Padding(30, 0, 0, 0);
            btnKhachHang.Size = new Size(408, 104);
            btnKhachHang.TabIndex = 6;
            btnKhachHang.TabStop = false;
            btnKhachHang.Text = "👥   Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnThemSan
            // 
            btnThemSan.BackColor = Color.FromArgb(15, 35, 75);
            btnThemSan.Cursor = Cursors.Hand;
            btnThemSan.Dock = DockStyle.Fill;
            btnThemSan.FlatAppearance.BorderSize = 0;
            btnThemSan.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnThemSan.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnThemSan.FlatStyle = FlatStyle.Flat;
            btnThemSan.Font = new Font("Segoe UI Semibold", 10.5F);
            btnThemSan.ForeColor = Color.FromArgb(226, 232, 240);
            btnThemSan.Location = new Point(22, 612);
            btnThemSan.Margin = new Padding(0, 6, 0, 6);
            btnThemSan.Name = "btnThemSan";
            btnThemSan.Padding = new Padding(30, 0, 0, 0);
            btnThemSan.Size = new Size(408, 104);
            btnThemSan.TabIndex = 5;
            btnThemSan.TabStop = false;
            btnThemSan.Text = "⚙   Quản lý sân";
            btnThemSan.TextAlign = ContentAlignment.MiddleLeft;
            btnThemSan.UseVisualStyleBackColor = false;
            btnThemSan.Click += btnThemSan_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.FromArgb(15, 35, 75);
            btnDangXuat.Cursor = Cursors.Hand;
            btnDangXuat.Dock = DockStyle.Bottom;
            btnDangXuat.FlatAppearance.BorderSize = 0;
            btnDangXuat.FlatAppearance.MouseDownBackColor = Color.FromArgb(30, 58, 110);
            btnDangXuat.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 110);
            btnDangXuat.FlatStyle = FlatStyle.Flat;
            btnDangXuat.Font = new Font("Segoe UI Semibold", 10.5F);
            btnDangXuat.ForeColor = Color.FromArgb(226, 232, 240);
            btnDangXuat.Location = new Point(0, 875);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Padding = new Padding(30, 0, 0, 0);
            btnDangXuat.Size = new Size(452, 116);
            btnDangXuat.TabIndex = 2;
            btnDangXuat.TabStop = false;
            btnDangXuat.Text = "⎋   Đăng xuất";
            btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.AutoEllipsis = true;
            lblNguoiDung.BackColor = Color.FromArgb(30, 58, 110);
            lblNguoiDung.Dock = DockStyle.Top;
            lblNguoiDung.Font = new Font("Segoe UI", 9.5F);
            lblNguoiDung.ForeColor = Color.FromArgb(203, 213, 225);
            lblNguoiDung.Location = new Point(0, 172);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Padding = new Padding(34, 0, 13, 0);
            lblNguoiDung.Size = new Size(452, 112);
            lblNguoiDung.TabIndex = 1;
            lblNguoiDung.Text = "👤  Người dùng\r\nNhân viên";
            lblNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblTenPhanMem);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(452, 172);
            pnlLogo.TabIndex = 0;
            // 
            // lblTenPhanMem
            // 
            lblTenPhanMem.Dock = DockStyle.Fill;
            lblTenPhanMem.Font = new Font("Segoe UI Semibold", 12.5F, FontStyle.Bold);
            lblTenPhanMem.ForeColor = Color.White;
            lblTenPhanMem.Location = new Point(0, 0);
            lblTenPhanMem.Name = "lblTenPhanMem";
            lblTenPhanMem.Size = new Size(452, 172);
            lblTenPhanMem.TabIndex = 0;
            lblTenPhanMem.Text = "⚽  Quản Lý Sân Bóng";
            lblTenPhanMem.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.FromArgb(243, 246, 250);
            pnlContent.Controls.Add(flowLayoutPanel1);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(452, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1367, 991);
            pnlContent.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Location = new Point(400, 603);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(400, 200);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // Form_Main
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1819, 991);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Name = "Form_Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Sân Bóng";
            WindowState = FormWindowState.Maximized;
            Load += Form_Main_Load;
            pnlMenu.ResumeLayout(false);
            tlnMenu.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private TableLayoutPanel tlnMenu;
        private Button btnTrangChu;
        private Button btnDatSan;
        private Button btnDichVu;
        private Button btnHoaDon;
        private Button btnBaoCao;
        private Button btnThemSan;
        private Button btnKhachHang;
        private Button btnDangXuat;
        private Label lblNguoiDung;
        private Panel pnlLogo;
        private Label lblTenPhanMem;
        private Panel pnlContent;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
