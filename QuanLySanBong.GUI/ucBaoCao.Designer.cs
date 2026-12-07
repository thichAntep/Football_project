namespace QuanLySanBong.GUI
{
    partial class ucBaoCao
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            flpBoLoc = new FlowLayoutPanel();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            lblSan = new Label();
            cboSanBong = new ComboBox();
            btnHomNay = new Button();
            btnThangNay = new Button();
            btnThongKe = new Button();
            btnXuatExcel = new Button();
            pnlCards = new Panel();
            tlpThe = new TableLayoutPanel();
            pnlTheTongDoanhThu = new Panel();
            lblTongDoanhThuPhu = new Label();
            lblTongDoanhThu = new Label();
            lblTongDoanhThuTieuDe = new Label();
            vachTongDoanhThu = new Panel();
            pnlTheTienSan = new Panel();
            lblTienSanPhu = new Label();
            lblTienSan = new Label();
            lblTienSanTieuDe = new Label();
            vachTienSan = new Panel();
            pnlTheTienDichVu = new Panel();
            lblTienDichVuPhu = new Label();
            lblTienDichVu = new Label();
            lblTienDichVuTieuDe = new Label();
            vachTienDichVu = new Panel();
            pnlTheTongHoaDon = new Panel();
            lblTongHoaDonPhu = new Label();
            lblTongHoaDon = new Label();
            lblTongHoaDonTieuDe = new Label();
            vachTongHoaDon = new Panel();
            dgvBaoCao = new DataGridView();
            colMaHD = new DataGridViewTextBoxColumn();
            colTenSan = new DataGridViewTextBoxColumn();
            colTenKH = new DataGridViewTextBoxColumn();
            colNhanVienLap = new DataGridViewTextBoxColumn();
            colGioVao = new DataGridViewTextBoxColumn();
            colGioRa = new DataGridViewTextBoxColumn();
            colTienSan = new DataGridViewTextBoxColumn();
            colTienDichVu = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            flpBoLoc.SuspendLayout();
            pnlCards.SuspendLayout();
            tlpThe.SuspendLayout();
            pnlTheTongDoanhThu.SuspendLayout();
            pnlTheTienSan.SuspendLayout();
            pnlTheTienDichVu.SuspendLayout();
            pnlTheTongHoaDon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            SuspendLayout();
            //
            // groupBox1
            //
            groupBox1.Controls.Add(flpBoLoc);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.ForeColor = Color.FromArgb(30, 41, 59);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1285, 180);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "BỘ LỌC THỐNG KÊ";
            //
            // flpBoLoc
            //
            flpBoLoc.Controls.Add(lblTuNgay);
            flpBoLoc.Controls.Add(dtpTuNgay);
            flpBoLoc.Controls.Add(lblDenNgay);
            flpBoLoc.Controls.Add(dtpDenNgay);
            flpBoLoc.Controls.Add(lblSan);
            flpBoLoc.Controls.Add(cboSanBong);
            flpBoLoc.Controls.Add(btnHomNay);
            flpBoLoc.Controls.Add(btnThangNay);
            flpBoLoc.Controls.Add(btnThongKe);
            flpBoLoc.Controls.Add(btnXuatExcel);
            flpBoLoc.Dock = DockStyle.Fill;
            flpBoLoc.Location = new Point(3, 35);
            flpBoLoc.Name = "flpBoLoc";
            flpBoLoc.Padding = new Padding(13, 9, 0, 0);
            flpBoLoc.Size = new Size(1279, 142);
            flpBoLoc.TabIndex = 0;
            //
            // lblTuNgay
            //
            lblTuNgay.Anchor = AnchorStyles.Left;
            lblTuNgay.AutoSize = true;
            lblTuNgay.ForeColor = Color.FromArgb(30, 41, 59);
            lblTuNgay.Location = new Point(21, 31);
            lblTuNgay.Margin = new Padding(8, 22, 4, 0);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(116, 32);
            lblTuNgay.TabIndex = 0;
            lblTuNgay.Text = "Từ Ngày: ";
            //
            // dtpTuNgay
            //
            dtpTuNgay.Anchor = AnchorStyles.Left;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(145, 22);
            dtpTuNgay.Margin = new Padding(0, 13, 13, 0);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(280, 39);
            dtpTuNgay.TabIndex = 1;
            //
            // lblDenNgay
            //
            lblDenNgay.Anchor = AnchorStyles.Left;
            lblDenNgay.AutoSize = true;
            lblDenNgay.ForeColor = Color.FromArgb(30, 41, 59);
            lblDenNgay.Location = new Point(446, 31);
            lblDenNgay.Margin = new Padding(8, 22, 4, 0);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(133, 32);
            lblDenNgay.TabIndex = 2;
            lblDenNgay.Text = "Đến Ngày: ";
            //
            // dtpDenNgay
            //
            dtpDenNgay.Anchor = AnchorStyles.Left;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(591, 22);
            dtpDenNgay.Margin = new Padding(0, 13, 13, 0);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(280, 39);
            dtpDenNgay.TabIndex = 3;
            //
            // lblSan
            //
            lblSan.Anchor = AnchorStyles.Left;
            lblSan.AutoSize = true;
            lblSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblSan.Location = new Point(892, 31);
            lblSan.Margin = new Padding(8, 22, 4, 0);
            lblSan.Name = "lblSan";
            lblSan.Size = new Size(129, 32);
            lblSan.TabIndex = 4;
            lblSan.Text = "Chọn Sân: ";
            //
            // cboSanBong
            //
            cboSanBong.Anchor = AnchorStyles.Left;
            cboSanBong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanBong.FormattingEnabled = true;
            cboSanBong.Location = new Point(1025, 22);
            cboSanBong.Margin = new Padding(0, 13, 13, 0);
            cboSanBong.Name = "cboSanBong";
            cboSanBong.Size = new Size(410, 40);
            cboSanBong.TabIndex = 5;
            //
            // btnHomNay
            //
            btnHomNay.Anchor = AnchorStyles.Left;
            btnHomNay.BackColor = Color.White;
            btnHomNay.Cursor = Cursors.Hand;
            btnHomNay.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnHomNay.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnHomNay.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnHomNay.FlatStyle = FlatStyle.Flat;
            btnHomNay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHomNay.ForeColor = Color.FromArgb(30, 41, 59);
            btnHomNay.Location = new Point(19, 85);
            btnHomNay.Margin = new Padding(6, 13, 0, 0);
            btnHomNay.Name = "btnHomNay";
            btnHomNay.Size = new Size(236, 73);
            btnHomNay.TabIndex = 6;
            btnHomNay.Text = "Hôm Nay";
            btnHomNay.UseVisualStyleBackColor = false;
            btnHomNay.Click += btnHomNay_Click;
            //
            // btnThangNay
            //
            btnThangNay.Anchor = AnchorStyles.Left;
            btnThangNay.BackColor = Color.White;
            btnThangNay.Cursor = Cursors.Hand;
            btnThangNay.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnThangNay.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnThangNay.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnThangNay.FlatStyle = FlatStyle.Flat;
            btnThangNay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThangNay.ForeColor = Color.FromArgb(30, 41, 59);
            btnThangNay.Location = new Point(261, 85);
            btnThangNay.Margin = new Padding(6, 13, 0, 0);
            btnThangNay.Name = "btnThangNay";
            btnThangNay.Size = new Size(236, 73);
            btnThangNay.TabIndex = 7;
            btnThangNay.Text = "Tháng Này";
            btnThangNay.UseVisualStyleBackColor = false;
            btnThangNay.Click += btnThangNay_Click;
            //
            // btnThongKe
            //
            btnThongKe.Anchor = AnchorStyles.Left;
            btnThongKe.BackColor = Color.FromArgb(37, 99, 235);
            btnThongKe.Cursor = Cursors.Hand;
            btnThongKe.FlatAppearance.BorderSize = 0;
            btnThongKe.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnThongKe.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(503, 85);
            btnThongKe.Margin = new Padding(6, 13, 0, 0);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(236, 73);
            btnThongKe.TabIndex = 8;
            btnThongKe.Text = "Thống Kê";
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Anchor = AnchorStyles.Left;
            btnXuatExcel.BackColor = Color.FromArgb(37, 99, 235);
            btnXuatExcel.Cursor = Cursors.Hand;
            btnXuatExcel.FlatAppearance.BorderSize = 0;
            btnXuatExcel.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnXuatExcel.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnXuatExcel.FlatStyle = FlatStyle.Flat;
            btnXuatExcel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXuatExcel.ForeColor = Color.White;
            btnXuatExcel.Location = new Point(745, 85);
            btnXuatExcel.Margin = new Padding(6, 13, 0, 0);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(236, 73);
            btnXuatExcel.TabIndex = 9;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = false;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // pnlCards
            //
            pnlCards.Controls.Add(tlpThe);
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Location = new Point(0, 180);
            pnlCards.Name = "pnlCards";
            pnlCards.Padding = new Padding(22, 22, 22, 13);
            pnlCards.Size = new Size(1285, 282);
            pnlCards.TabIndex = 1;
            //
            // tlpThe
            //
            tlpThe.ColumnCount = 4;
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.Controls.Add(pnlTheTongDoanhThu, 0, 0);
            tlpThe.Controls.Add(pnlTheTienSan, 1, 0);
            tlpThe.Controls.Add(pnlTheTienDichVu, 2, 0);
            tlpThe.Controls.Add(pnlTheTongHoaDon, 3, 0);
            tlpThe.Dock = DockStyle.Fill;
            tlpThe.Location = new Point(22, 22);
            tlpThe.Name = "tlpThe";
            tlpThe.RowCount = 1;
            tlpThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThe.Size = new Size(1241, 247);
            tlpThe.TabIndex = 0;
            //
            // pnlTheTongDoanhThu
            //
            pnlTheTongDoanhThu.BackColor = Color.White;
            pnlTheTongDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            pnlTheTongDoanhThu.Controls.Add(lblTongDoanhThuPhu);
            pnlTheTongDoanhThu.Controls.Add(lblTongDoanhThu);
            pnlTheTongDoanhThu.Controls.Add(lblTongDoanhThuTieuDe);
            pnlTheTongDoanhThu.Controls.Add(vachTongDoanhThu);
            pnlTheTongDoanhThu.Dock = DockStyle.Fill;
            pnlTheTongDoanhThu.Location = new Point(22, 22);
            pnlTheTongDoanhThu.Margin = new Padding(22);
            pnlTheTongDoanhThu.Name = "pnlTheTongDoanhThu";
            pnlTheTongDoanhThu.Size = new Size(266, 203);
            pnlTheTongDoanhThu.TabIndex = 0;
            //
            // lblTongDoanhThuPhu
            //
            lblTongDoanhThuPhu.Dock = DockStyle.Fill;
            lblTongDoanhThuPhu.Font = new Font("Segoe UI", 9F);
            lblTongDoanhThuPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblTongDoanhThuPhu.Location = new Point(11, 144);
            lblTongDoanhThuPhu.Name = "lblTongDoanhThuPhu";
            lblTongDoanhThuPhu.Padding = new Padding(34, 0, 0, 0);
            lblTongDoanhThuPhu.Size = new Size(253, 57);
            lblTongDoanhThuPhu.TabIndex = 3;
            lblTongDoanhThuPhu.Text = "hóa đơn đã thanh toán";
            //
            // lblTongDoanhThu
            //
            lblTongDoanhThu.Dock = DockStyle.Top;
            lblTongDoanhThu.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTongDoanhThu.ForeColor = Color.FromArgb(30, 41, 59);
            lblTongDoanhThu.Location = new Point(11, 60);
            lblTongDoanhThu.Name = "lblTongDoanhThu";
            lblTongDoanhThu.Padding = new Padding(34, 0, 0, 0);
            lblTongDoanhThu.Size = new Size(253, 84);
            lblTongDoanhThu.TabIndex = 2;
            lblTongDoanhThu.Text = "0 đ";
            lblTongDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTongDoanhThuTieuDe
            //
            lblTongDoanhThuTieuDe.Dock = DockStyle.Top;
            lblTongDoanhThuTieuDe.Font = new Font("Segoe UI", 10F);
            lblTongDoanhThuTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTongDoanhThuTieuDe.Location = new Point(11, 0);
            lblTongDoanhThuTieuDe.Name = "lblTongDoanhThuTieuDe";
            lblTongDoanhThuTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblTongDoanhThuTieuDe.Size = new Size(253, 60);
            lblTongDoanhThuTieuDe.TabIndex = 1;
            lblTongDoanhThuTieuDe.Text = "TỔNG DOANH THU";
            lblTongDoanhThuTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachTongDoanhThu
            //
            vachTongDoanhThu.BackColor = Color.FromArgb(37, 99, 235);
            vachTongDoanhThu.Dock = DockStyle.Left;
            vachTongDoanhThu.Location = new Point(0, 0);
            vachTongDoanhThu.Name = "vachTongDoanhThu";
            vachTongDoanhThu.Size = new Size(11, 201);
            vachTongDoanhThu.TabIndex = 0;
            //
            // pnlTheTienSan
            //
            pnlTheTienSan.BackColor = Color.White;
            pnlTheTienSan.BorderStyle = BorderStyle.FixedSingle;
            pnlTheTienSan.Controls.Add(lblTienSanPhu);
            pnlTheTienSan.Controls.Add(lblTienSan);
            pnlTheTienSan.Controls.Add(lblTienSanTieuDe);
            pnlTheTienSan.Controls.Add(vachTienSan);
            pnlTheTienSan.Dock = DockStyle.Fill;
            pnlTheTienSan.Location = new Point(332, 22);
            pnlTheTienSan.Margin = new Padding(22);
            pnlTheTienSan.Name = "pnlTheTienSan";
            pnlTheTienSan.Size = new Size(266, 203);
            pnlTheTienSan.TabIndex = 1;
            //
            // lblTienSanPhu
            //
            lblTienSanPhu.Dock = DockStyle.Fill;
            lblTienSanPhu.Font = new Font("Segoe UI", 9F);
            lblTienSanPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblTienSanPhu.Location = new Point(11, 144);
            lblTienSanPhu.Name = "lblTienSanPhu";
            lblTienSanPhu.Padding = new Padding(34, 0, 0, 0);
            lblTienSanPhu.Size = new Size(253, 57);
            lblTienSanPhu.TabIndex = 3;
            //
            // lblTienSan
            //
            lblTienSan.Dock = DockStyle.Top;
            lblTienSan.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTienSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblTienSan.Location = new Point(11, 60);
            lblTienSan.Name = "lblTienSan";
            lblTienSan.Padding = new Padding(34, 0, 0, 0);
            lblTienSan.Size = new Size(253, 84);
            lblTienSan.TabIndex = 2;
            lblTienSan.Text = "0 đ";
            lblTienSan.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTienSanTieuDe
            //
            lblTienSanTieuDe.Dock = DockStyle.Top;
            lblTienSanTieuDe.Font = new Font("Segoe UI", 10F);
            lblTienSanTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTienSanTieuDe.Location = new Point(11, 0);
            lblTienSanTieuDe.Name = "lblTienSanTieuDe";
            lblTienSanTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblTienSanTieuDe.Size = new Size(253, 60);
            lblTienSanTieuDe.TabIndex = 1;
            lblTienSanTieuDe.Text = "TIỀN SÂN";
            lblTienSanTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachTienSan
            //
            vachTienSan.BackColor = Color.FromArgb(22, 163, 74);
            vachTienSan.Dock = DockStyle.Left;
            vachTienSan.Location = new Point(0, 0);
            vachTienSan.Name = "vachTienSan";
            vachTienSan.Size = new Size(11, 201);
            vachTienSan.TabIndex = 0;
            //
            // pnlTheTienDichVu
            //
            pnlTheTienDichVu.BackColor = Color.White;
            pnlTheTienDichVu.BorderStyle = BorderStyle.FixedSingle;
            pnlTheTienDichVu.Controls.Add(lblTienDichVuPhu);
            pnlTheTienDichVu.Controls.Add(lblTienDichVu);
            pnlTheTienDichVu.Controls.Add(lblTienDichVuTieuDe);
            pnlTheTienDichVu.Controls.Add(vachTienDichVu);
            pnlTheTienDichVu.Dock = DockStyle.Fill;
            pnlTheTienDichVu.Location = new Point(642, 22);
            pnlTheTienDichVu.Margin = new Padding(22);
            pnlTheTienDichVu.Name = "pnlTheTienDichVu";
            pnlTheTienDichVu.Size = new Size(266, 203);
            pnlTheTienDichVu.TabIndex = 2;
            //
            // lblTienDichVuPhu
            //
            lblTienDichVuPhu.Dock = DockStyle.Fill;
            lblTienDichVuPhu.Font = new Font("Segoe UI", 9F);
            lblTienDichVuPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblTienDichVuPhu.Location = new Point(11, 144);
            lblTienDichVuPhu.Name = "lblTienDichVuPhu";
            lblTienDichVuPhu.Padding = new Padding(34, 0, 0, 0);
            lblTienDichVuPhu.Size = new Size(253, 57);
            lblTienDichVuPhu.TabIndex = 3;
            //
            // lblTienDichVu
            //
            lblTienDichVu.Dock = DockStyle.Top;
            lblTienDichVu.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTienDichVu.ForeColor = Color.FromArgb(30, 41, 59);
            lblTienDichVu.Location = new Point(11, 60);
            lblTienDichVu.Name = "lblTienDichVu";
            lblTienDichVu.Padding = new Padding(34, 0, 0, 0);
            lblTienDichVu.Size = new Size(253, 84);
            lblTienDichVu.TabIndex = 2;
            lblTienDichVu.Text = "0 đ";
            lblTienDichVu.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTienDichVuTieuDe
            //
            lblTienDichVuTieuDe.Dock = DockStyle.Top;
            lblTienDichVuTieuDe.Font = new Font("Segoe UI", 10F);
            lblTienDichVuTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTienDichVuTieuDe.Location = new Point(11, 0);
            lblTienDichVuTieuDe.Name = "lblTienDichVuTieuDe";
            lblTienDichVuTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblTienDichVuTieuDe.Size = new Size(253, 60);
            lblTienDichVuTieuDe.TabIndex = 1;
            lblTienDichVuTieuDe.Text = "TIỀN DỊCH VỤ";
            lblTienDichVuTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachTienDichVu
            //
            vachTienDichVu.BackColor = Color.FromArgb(217, 119, 6);
            vachTienDichVu.Dock = DockStyle.Left;
            vachTienDichVu.Location = new Point(0, 0);
            vachTienDichVu.Name = "vachTienDichVu";
            vachTienDichVu.Size = new Size(11, 201);
            vachTienDichVu.TabIndex = 0;
            //
            // pnlTheTongHoaDon
            //
            pnlTheTongHoaDon.BackColor = Color.White;
            pnlTheTongHoaDon.BorderStyle = BorderStyle.FixedSingle;
            pnlTheTongHoaDon.Controls.Add(lblTongHoaDonPhu);
            pnlTheTongHoaDon.Controls.Add(lblTongHoaDon);
            pnlTheTongHoaDon.Controls.Add(lblTongHoaDonTieuDe);
            pnlTheTongHoaDon.Controls.Add(vachTongHoaDon);
            pnlTheTongHoaDon.Dock = DockStyle.Fill;
            pnlTheTongHoaDon.Location = new Point(952, 22);
            pnlTheTongHoaDon.Margin = new Padding(22);
            pnlTheTongHoaDon.Name = "pnlTheTongHoaDon";
            pnlTheTongHoaDon.Size = new Size(267, 203);
            pnlTheTongHoaDon.TabIndex = 3;
            //
            // lblTongHoaDonPhu
            //
            lblTongHoaDonPhu.Dock = DockStyle.Fill;
            lblTongHoaDonPhu.Font = new Font("Segoe UI", 9F);
            lblTongHoaDonPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblTongHoaDonPhu.Location = new Point(11, 144);
            lblTongHoaDonPhu.Name = "lblTongHoaDonPhu";
            lblTongHoaDonPhu.Padding = new Padding(34, 0, 0, 0);
            lblTongHoaDonPhu.Size = new Size(254, 57);
            lblTongHoaDonPhu.TabIndex = 3;
            //
            // lblTongHoaDon
            //
            lblTongHoaDon.Dock = DockStyle.Top;
            lblTongHoaDon.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblTongHoaDon.ForeColor = Color.FromArgb(30, 41, 59);
            lblTongHoaDon.Location = new Point(11, 60);
            lblTongHoaDon.Name = "lblTongHoaDon";
            lblTongHoaDon.Padding = new Padding(34, 0, 0, 0);
            lblTongHoaDon.Size = new Size(254, 84);
            lblTongHoaDon.TabIndex = 2;
            lblTongHoaDon.Text = "0";
            lblTongHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTongHoaDonTieuDe
            //
            lblTongHoaDonTieuDe.Dock = DockStyle.Top;
            lblTongHoaDonTieuDe.Font = new Font("Segoe UI", 10F);
            lblTongHoaDonTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblTongHoaDonTieuDe.Location = new Point(11, 0);
            lblTongHoaDonTieuDe.Name = "lblTongHoaDonTieuDe";
            lblTongHoaDonTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblTongHoaDonTieuDe.Size = new Size(254, 60);
            lblTongHoaDonTieuDe.TabIndex = 1;
            lblTongHoaDonTieuDe.Text = "SỐ HÓA ĐƠN";
            lblTongHoaDonTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachTongHoaDon
            //
            vachTongHoaDon.BackColor = Color.FromArgb(14, 165, 233);
            vachTongHoaDon.Dock = DockStyle.Left;
            vachTongHoaDon.Location = new Point(0, 0);
            vachTongHoaDon.Name = "vachTongHoaDon";
            vachTongHoaDon.Size = new Size(11, 201);
            vachTongHoaDon.TabIndex = 0;
            //
            // dgvBaoCao
            //
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.AllowUserToDeleteRows = false;
            dgvBaoCao.AllowUserToResizeRows = false;
            dgvBaoCao.AutoGenerateColumns = false;
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvBaoCao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvBaoCao.BackgroundColor = Color.White;
            dgvBaoCao.BorderStyle = BorderStyle.None;
            dgvBaoCao.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvBaoCao.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvBaoCao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvBaoCao.ColumnHeadersHeight = 86;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBaoCao.Columns.AddRange(new DataGridViewColumn[] { colMaHD, colTenSan, colTenKH, colNhanVienLap, colGioVao, colGioRa, colTienSan, colTienDichVu, colTongTien, colTrangThai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvBaoCao.DefaultCellStyle = dataGridViewCellStyle3;
            dgvBaoCao.Dock = DockStyle.Fill;
            dgvBaoCao.EnableHeadersVisualStyles = false;
            dgvBaoCao.GridColor = Color.FromArgb(226, 232, 240);
            dgvBaoCao.Location = new Point(0, 462);
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.RowHeadersVisible = false;
            dgvBaoCao.RowHeadersWidth = 82;
            dgvBaoCao.RowTemplate.Height = 74;
            dgvBaoCao.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBaoCao.Size = new Size(1285, 144);
            dgvBaoCao.TabIndex = 2;
            //
            // colMaHD
            //
            colMaHD.DataPropertyName = "MaHD";
            colMaHD.HeaderText = "Mã HĐ";
            colMaHD.MinimumWidth = 10;
            colMaHD.Name = "MaHD";
            colMaHD.ReadOnly = true;
            //
            // colTenSan
            //
            colTenSan.DataPropertyName = "TenSan";
            colTenSan.HeaderText = "Tên sân";
            colTenSan.MinimumWidth = 10;
            colTenSan.Name = "TenSan";
            colTenSan.ReadOnly = true;
            //
            // colTenKH
            //
            colTenKH.DataPropertyName = "TenKH";
            colTenKH.HeaderText = "Khách hàng";
            colTenKH.MinimumWidth = 10;
            colTenKH.Name = "TenKH";
            colTenKH.ReadOnly = true;
            //
            // colNhanVienLap
            //
            colNhanVienLap.DataPropertyName = "NhanVienLap";
            colNhanVienLap.HeaderText = "NV lập";
            colNhanVienLap.MinimumWidth = 10;
            colNhanVienLap.Name = "NhanVienLap";
            colNhanVienLap.ReadOnly = true;
            //
            // colGioVao
            //
            colGioVao.DataPropertyName = "GioVao";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy HH:mm";
            colGioVao.DefaultCellStyle = dataGridViewCellStyle4;
            colGioVao.HeaderText = "Giờ vào";
            colGioVao.MinimumWidth = 10;
            colGioVao.Name = "GioVao";
            colGioVao.ReadOnly = true;
            //
            // colGioRa
            //
            colGioRa.DataPropertyName = "GioRa";
            dataGridViewCellStyle5.Format = "dd/MM/yyyy HH:mm";
            colGioRa.DefaultCellStyle = dataGridViewCellStyle5;
            colGioRa.HeaderText = "Giờ ra";
            colGioRa.MinimumWidth = 10;
            colGioRa.Name = "GioRa";
            colGioRa.ReadOnly = true;
            //
            // colTienSan
            //
            colTienSan.DataPropertyName = "TienSan";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colTienSan.DefaultCellStyle = dataGridViewCellStyle6;
            colTienSan.HeaderText = "Tiền sân";
            colTienSan.MinimumWidth = 10;
            colTienSan.Name = "TienSan";
            colTienSan.ReadOnly = true;
            //
            // colTienDichVu
            //
            colTienDichVu.DataPropertyName = "TienDichVu";
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "N0";
            colTienDichVu.DefaultCellStyle = dataGridViewCellStyle7;
            colTienDichVu.HeaderText = "Tiền dịch vụ";
            colTienDichVu.MinimumWidth = 10;
            colTienDichVu.Name = "TienDichVu";
            colTienDichVu.ReadOnly = true;
            //
            // colTongTien
            //
            colTongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle8;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.MinimumWidth = 10;
            colTongTien.Name = "TongTien";
            colTongTien.ReadOnly = true;
            //
            // colTrangThai
            //
            colTrangThai.DataPropertyName = "TrangThai";
            colTrangThai.HeaderText = "Trạng thái";
            colTrangThai.MinimumWidth = 10;
            colTrangThai.Name = "TrangThai";
            colTrangThai.ReadOnly = true;
            //
            // ucBaoCao
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(dgvBaoCao);
            Controls.Add(pnlCards);
            Controls.Add(groupBox1);
            Name = "ucBaoCao";
            Size = new Size(1285, 606);
            Load += ucBaoCao_Load;
            groupBox1.ResumeLayout(false);
            flpBoLoc.ResumeLayout(false);
            flpBoLoc.PerformLayout();
            pnlCards.ResumeLayout(false);
            tlpThe.ResumeLayout(false);
            pnlTheTongDoanhThu.ResumeLayout(false);
            pnlTheTienSan.ResumeLayout(false);
            pnlTheTienDichVu.ResumeLayout(false);
            pnlTheTongHoaDon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private FlowLayoutPanel flpBoLoc;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Label lblSan;
        private ComboBox cboSanBong;
        private Button btnHomNay;
        private Button btnThangNay;
        private Button btnThongKe;
        private Button btnXuatExcel;
        private Panel pnlCards;
        private TableLayoutPanel tlpThe;
        private Panel pnlTheTongDoanhThu;
        private Label lblTongDoanhThuPhu;
        private Label lblTongDoanhThu;
        private Label lblTongDoanhThuTieuDe;
        private Panel vachTongDoanhThu;
        private Panel pnlTheTienSan;
        private Label lblTienSanPhu;
        private Label lblTienSan;
        private Label lblTienSanTieuDe;
        private Panel vachTienSan;
        private Panel pnlTheTienDichVu;
        private Label lblTienDichVuPhu;
        private Label lblTienDichVu;
        private Label lblTienDichVuTieuDe;
        private Panel vachTienDichVu;
        private Panel pnlTheTongHoaDon;
        private Label lblTongHoaDonPhu;
        private Label lblTongHoaDon;
        private Label lblTongHoaDonTieuDe;
        private Panel vachTongHoaDon;
        private DataGridView dgvBaoCao;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colTenSan;
        private DataGridViewTextBoxColumn colTenKH;
        private DataGridViewTextBoxColumn colNhanVienLap;
        private DataGridViewTextBoxColumn colGioVao;
        private DataGridViewTextBoxColumn colGioRa;
        private DataGridViewTextBoxColumn colTienSan;
        private DataGridViewTextBoxColumn colTienDichVu;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colTrangThai;
    }
}
