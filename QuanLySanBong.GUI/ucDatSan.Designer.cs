namespace QuanLySanBong.GUI
{
    partial class ucDatSan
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
            tblMain = new TableLayoutPanel();
            tblTrai = new TableLayoutPanel();
            lblTieuDeTrai = new Label();
            tblLoc = new TableLayoutPanel();
            btnTimKiem = new Button();
            dtpNgay = new DateTimePicker();
            lblLoaiSan = new Label();
            cboLoaiSan = new ComboBox();
            fplChuThich = new FlowLayoutPanel();
            lblChuThich = new Label();
            pnlMauTrong = new Panel();
            lblMauTrong = new Label();
            pnlMauDaDat = new Panel();
            lblMauDaDat = new Label();
            pnlMauDangDa = new Panel();
            lblMauDangDa = new Label();
            pnlMauBaoTri = new Panel();
            lblMauBaoTri = new Label();
            fplSoDoSan = new FlowLayoutPanel();
            tblPhai = new TableLayoutPanel();
            lblTieuDePhai = new Label();
            tblFieds = new TableLayoutPanel();
            label1 = new Label();
            txtSan = new TextBox();
            label2 = new Label();
            txtNgay = new TextBox();
            label3 = new Label();
            txtKhunGio = new TextBox();
            label4 = new Label();
            txtDonGia = new TextBox();
            label5 = new Label();
            txtSDT = new TextBox();
            label6 = new Label();
            txtTenKH = new TextBox();
            label7 = new Label();
            numTienCoc = new NumericUpDown();
            label8 = new Label();
            txtGhiChu = new TextBox();
            tblNut = new TableLayoutPanel();
            btnDatSan = new Button();
            btnHuyPhieu = new Button();
            btnLamMoi = new Button();
            tblMain.SuspendLayout();
            tblTrai.SuspendLayout();
            tblLoc.SuspendLayout();
            fplChuThich.SuspendLayout();
            tblPhai.SuspendLayout();
            tblFieds.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTienCoc).BeginInit();
            tblNut.SuspendLayout();
            SuspendLayout();
            //
            // tblMain
            //
            tblMain.ColumnCount = 2;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tblMain.Controls.Add(tblTrai, 0, 0);
            tblMain.Controls.Add(tblPhai, 1, 0);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(0, 0);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 1;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Size = new Size(1260, 717);
            tblMain.TabIndex = 0;
            //
            // tblTrai
            //
            tblTrai.ColumnCount = 1;
            tblTrai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTrai.Controls.Add(lblTieuDeTrai, 0, 0);
            tblTrai.Controls.Add(tblLoc, 0, 1);
            tblTrai.Controls.Add(fplChuThich, 0, 2);
            tblTrai.Controls.Add(fplSoDoSan, 0, 3);
            tblTrai.Dock = DockStyle.Fill;
            tblTrai.Location = new Point(3, 3);
            tblTrai.Name = "tblTrai";
            tblTrai.RowCount = 4;
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTrai.Size = new Size(876, 711);
            tblTrai.TabIndex = 0;
            //
            // lblTieuDeTrai
            //
            lblTieuDeTrai.Dock = DockStyle.Fill;
            lblTieuDeTrai.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTieuDeTrai.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDeTrai.Location = new Point(3, 0);
            lblTieuDeTrai.Name = "lblTieuDeTrai";
            lblTieuDeTrai.Size = new Size(870, 70);
            lblTieuDeTrai.TabIndex = 0;
            lblTieuDeTrai.Text = "SƠ ĐỒ VÀ TÌNH TRẠNG SÂN";
            lblTieuDeTrai.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tblLoc
            //
            tblLoc.ColumnCount = 4;
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblLoc.Controls.Add(btnTimKiem, 0, 0);
            tblLoc.Controls.Add(dtpNgay, 1, 0);
            tblLoc.Controls.Add(lblLoaiSan, 2, 0);
            tblLoc.Controls.Add(cboLoaiSan, 3, 0);
            tblLoc.Dock = DockStyle.Fill;
            tblLoc.Location = new Point(3, 73);
            tblLoc.Name = "tblLoc";
            tblLoc.RowCount = 1;
            tblLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLoc.Size = new Size(870, 90);
            tblLoc.TabIndex = 1;
            //
            // btnTimKiem
            //
            btnTimKiem.Anchor = AnchorStyles.None;
            btnTimKiem.BackColor = Color.FromArgb(37, 99, 235);
            btnTimKiem.Cursor = Cursors.Hand;
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnTimKiem.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(10, 6);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(280, 77);
            btnTimKiem.TabIndex = 0;
            btnTimKiem.Text = "🔍  Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            //
            // dtpNgay
            //
            dtpNgay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpNgay.CustomFormat = "dd/MM/yyyy";
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.Location = new Point(306, 25);
            dtpNgay.Margin = new Padding(6, 3, 13, 3);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(231, 39);
            dtpNgay.TabIndex = 1;
            //
            // lblLoaiSan
            //
            lblLoaiSan.Anchor = AnchorStyles.Right;
            lblLoaiSan.AutoSize = true;
            lblLoaiSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblLoaiSan.Location = new Point(556, 29);
            lblLoaiSan.Name = "lblLoaiSan";
            lblLoaiSan.Size = new Size(108, 32);
            lblLoaiSan.TabIndex = 2;
            lblLoaiSan.Text = "Loại sân:";
            //
            // cboLoaiSan
            //
            cboLoaiSan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLoaiSan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSan.FormattingEnabled = true;
            cboLoaiSan.Location = new Point(676, 25);
            cboLoaiSan.Margin = new Padding(6, 3, 13, 3);
            cboLoaiSan.Name = "cboLoaiSan";
            cboLoaiSan.Size = new Size(181, 40);
            cboLoaiSan.TabIndex = 3;
            //
            // fplChuThich
            //
            fplChuThich.Controls.Add(lblChuThich);
            fplChuThich.Controls.Add(pnlMauTrong);
            fplChuThich.Controls.Add(lblMauTrong);
            fplChuThich.Controls.Add(pnlMauDaDat);
            fplChuThich.Controls.Add(lblMauDaDat);
            fplChuThich.Controls.Add(pnlMauDangDa);
            fplChuThich.Controls.Add(lblMauDangDa);
            fplChuThich.Controls.Add(pnlMauBaoTri);
            fplChuThich.Controls.Add(lblMauBaoTri);
            fplChuThich.Dock = DockStyle.Fill;
            fplChuThich.Location = new Point(3, 169);
            fplChuThich.Name = "fplChuThich";
            fplChuThich.Size = new Size(870, 64);
            fplChuThich.TabIndex = 2;
            //
            // lblChuThich
            //
            lblChuThich.AutoSize = true;
            lblChuThich.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            lblChuThich.ForeColor = Color.FromArgb(30, 41, 59);
            lblChuThich.Location = new Point(13, 17);
            lblChuThich.Margin = new Padding(13, 17, 13, 6);
            lblChuThich.Name = "lblChuThich";
            lblChuThich.Size = new Size(119, 30);
            lblChuThich.TabIndex = 0;
            lblChuThich.Text = "Chú thích:";
            //
            // pnlMauTrong
            //
            pnlMauTrong.BackColor = Color.FromArgb(220, 252, 231);
            pnlMauTrong.BorderStyle = BorderStyle.FixedSingle;
            pnlMauTrong.Location = new Point(171, 26);
            pnlMauTrong.Margin = new Padding(26, 26, 9, 0);
            pnlMauTrong.Name = "pnlMauTrong";
            pnlMauTrong.Size = new Size(30, 30);
            pnlMauTrong.TabIndex = 1;
            //
            // lblMauTrong
            //
            lblMauTrong.AutoSize = true;
            lblMauTrong.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauTrong.Location = new Point(210, 17);
            lblMauTrong.Margin = new Padding(0, 17, 9, 0);
            lblMauTrong.Name = "lblMauTrong";
            lblMauTrong.Size = new Size(77, 32);
            lblMauTrong.TabIndex = 2;
            lblMauTrong.Text = "Trống";
            //
            // pnlMauDaDat
            //
            pnlMauDaDat.BackColor = Color.FromArgb(254, 243, 199);
            pnlMauDaDat.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDaDat.Location = new Point(322, 26);
            pnlMauDaDat.Margin = new Padding(26, 26, 9, 0);
            pnlMauDaDat.Name = "pnlMauDaDat";
            pnlMauDaDat.Size = new Size(30, 30);
            pnlMauDaDat.TabIndex = 3;
            //
            // lblMauDaDat
            //
            lblMauDaDat.AutoSize = true;
            lblMauDaDat.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauDaDat.Location = new Point(361, 17);
            lblMauDaDat.Margin = new Padding(0, 17, 9, 0);
            lblMauDaDat.Name = "lblMauDaDat";
            lblMauDaDat.Size = new Size(94, 32);
            lblMauDaDat.TabIndex = 4;
            lblMauDaDat.Text = "Đã đặt";
            //
            // pnlMauDangDa
            //
            pnlMauDangDa.BackColor = Color.FromArgb(59, 130, 246);
            pnlMauDangDa.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDangDa.Location = new Point(490, 26);
            pnlMauDangDa.Margin = new Padding(26, 26, 9, 0);
            pnlMauDangDa.Name = "pnlMauDangDa";
            pnlMauDangDa.Size = new Size(30, 30);
            pnlMauDangDa.TabIndex = 5;
            //
            // lblMauDangDa
            //
            lblMauDangDa.AutoSize = true;
            lblMauDangDa.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauDangDa.Location = new Point(529, 17);
            lblMauDangDa.Margin = new Padding(0, 17, 9, 0);
            lblMauDangDa.Name = "lblMauDangDa";
            lblMauDangDa.Size = new Size(108, 32);
            lblMauDangDa.TabIndex = 6;
            lblMauDangDa.Text = "Đang đá";
            //
            // pnlMauBaoTri
            //
            pnlMauBaoTri.BackColor = Color.FromArgb(203, 213, 225);
            pnlMauBaoTri.BorderStyle = BorderStyle.FixedSingle;
            pnlMauBaoTri.Location = new Point(672, 26);
            pnlMauBaoTri.Margin = new Padding(26, 26, 9, 0);
            pnlMauBaoTri.Name = "pnlMauBaoTri";
            pnlMauBaoTri.Size = new Size(30, 30);
            pnlMauBaoTri.TabIndex = 7;
            //
            // lblMauBaoTri
            //
            lblMauBaoTri.AutoSize = true;
            lblMauBaoTri.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauBaoTri.Location = new Point(711, 17);
            lblMauBaoTri.Margin = new Padding(0, 17, 9, 0);
            lblMauBaoTri.Name = "lblMauBaoTri";
            lblMauBaoTri.Size = new Size(85, 32);
            lblMauBaoTri.TabIndex = 8;
            lblMauBaoTri.Text = "Bảo trì";
            //
            // fplSoDoSan
            //
            fplSoDoSan.AutoScroll = true;
            fplSoDoSan.BackColor = Color.White;
            fplSoDoSan.Dock = DockStyle.Fill;
            fplSoDoSan.FlowDirection = FlowDirection.TopDown;
            fplSoDoSan.Location = new Point(3, 239);
            fplSoDoSan.Name = "fplSoDoSan";
            fplSoDoSan.Size = new Size(870, 469);
            fplSoDoSan.TabIndex = 3;
            fplSoDoSan.WrapContents = false;
            //
            // tblPhai
            //
            tblPhai.ColumnCount = 1;
            tblPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPhai.Controls.Add(lblTieuDePhai, 0, 0);
            tblPhai.Controls.Add(tblFieds, 0, 1);
            tblPhai.Controls.Add(tblNut, 0, 2);
            tblPhai.Dock = DockStyle.Fill;
            tblPhai.Location = new Point(885, 3);
            tblPhai.Name = "tblPhai";
            tblPhai.RowCount = 3;
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 120F));
            tblPhai.Size = new Size(372, 711);
            tblPhai.TabIndex = 1;
            //
            // lblTieuDePhai
            //
            lblTieuDePhai.Dock = DockStyle.Fill;
            lblTieuDePhai.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTieuDePhai.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDePhai.Location = new Point(3, 0);
            lblTieuDePhai.Name = "lblTieuDePhai";
            lblTieuDePhai.Size = new Size(366, 70);
            lblTieuDePhai.TabIndex = 0;
            lblTieuDePhai.Text = "PHIẾU ĐẶT";
            lblTieuDePhai.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tblFieds
            //
            tblFieds.ColumnCount = 2;
            tblFieds.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblFieds.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblFieds.Controls.Add(label1, 0, 0);
            tblFieds.Controls.Add(txtSan, 1, 0);
            tblFieds.Controls.Add(label2, 0, 1);
            tblFieds.Controls.Add(txtNgay, 1, 1);
            tblFieds.Controls.Add(label3, 0, 2);
            tblFieds.Controls.Add(txtKhunGio, 1, 2);
            tblFieds.Controls.Add(label4, 0, 3);
            tblFieds.Controls.Add(txtDonGia, 1, 3);
            tblFieds.Controls.Add(label5, 0, 4);
            tblFieds.Controls.Add(txtSDT, 1, 4);
            tblFieds.Controls.Add(label6, 0, 5);
            tblFieds.Controls.Add(txtTenKH, 1, 5);
            tblFieds.Controls.Add(label7, 0, 6);
            tblFieds.Controls.Add(numTienCoc, 1, 6);
            tblFieds.Controls.Add(label8, 0, 7);
            tblFieds.Controls.Add(txtGhiChu, 1, 7);
            tblFieds.Dock = DockStyle.Fill;
            tblFieds.Location = new Point(3, 73);
            tblFieds.Name = "tblFieds";
            tblFieds.RowCount = 8;
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblFieds.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblFieds.Size = new Size(366, 515);
            tblFieds.TabIndex = 1;
            //
            // label1
            //
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(13, 16);
            label1.Margin = new Padding(13, 0, 3, 0);
            label1.Name = "label1";
            label1.Size = new Size(53, 32);
            label1.TabIndex = 0;
            label1.Text = "Sân";
            //
            // txtSan
            //
            txtSan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSan.BackColor = Color.FromArgb(241, 245, 249);
            txtSan.Location = new Point(149, 12);
            txtSan.Name = "txtSan";
            txtSan.ReadOnly = true;
            txtSan.Size = new Size(214, 39);
            txtSan.TabIndex = 1;
            //
            // label2
            //
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(30, 41, 59);
            label2.Location = new Point(13, 80);
            label2.Margin = new Padding(13, 0, 3, 0);
            label2.Name = "label2";
            label2.Size = new Size(70, 32);
            label2.TabIndex = 2;
            label2.Text = "Ngày";
            //
            // txtNgay
            //
            txtNgay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtNgay.BackColor = Color.FromArgb(241, 245, 249);
            txtNgay.Location = new Point(149, 76);
            txtNgay.Name = "txtNgay";
            txtNgay.ReadOnly = true;
            txtNgay.Size = new Size(214, 39);
            txtNgay.TabIndex = 3;
            //
            // label3
            //
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(13, 144);
            label3.Margin = new Padding(13, 0, 3, 0);
            label3.Name = "label3";
            label3.Size = new Size(127, 32);
            label3.TabIndex = 4;
            label3.Text = "Khung Giờ";
            //
            // txtKhunGio
            //
            txtKhunGio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtKhunGio.BackColor = Color.FromArgb(241, 245, 249);
            txtKhunGio.Location = new Point(149, 140);
            txtKhunGio.Name = "txtKhunGio";
            txtKhunGio.ReadOnly = true;
            txtKhunGio.Size = new Size(214, 39);
            txtKhunGio.TabIndex = 5;
            //
            // label4
            //
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(30, 41, 59);
            label4.Location = new Point(13, 208);
            label4.Margin = new Padding(13, 0, 3, 0);
            label4.Name = "label4";
            label4.Size = new Size(100, 32);
            label4.TabIndex = 6;
            label4.Text = "Đơn Giá";
            //
            // txtDonGia
            //
            txtDonGia.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDonGia.BackColor = Color.FromArgb(241, 245, 249);
            txtDonGia.Location = new Point(149, 204);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.ReadOnly = true;
            txtDonGia.Size = new Size(214, 39);
            txtDonGia.TabIndex = 7;
            //
            // label5
            //
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.ForeColor = Color.FromArgb(30, 41, 59);
            label5.Location = new Point(13, 272);
            label5.Margin = new Padding(13, 0, 3, 0);
            label5.Name = "label5";
            label5.Size = new Size(164, 32);
            label5.TabIndex = 8;
            label5.Text = "Số Điện Thoại";
            //
            // txtSDT
            //
            txtSDT.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSDT.Location = new Point(149, 268);
            txtSDT.MaxLength = 11;
            txtSDT.Name = "txtSDT";
            txtSDT.PlaceholderText = "Nhập SĐT để tìm khách cũ";
            txtSDT.Size = new Size(214, 39);
            txtSDT.TabIndex = 9;
            txtSDT.Leave += txtSDT_Leave;
            //
            // label6
            //
            label6.Anchor = AnchorStyles.Left;
            label6.AutoSize = true;
            label6.ForeColor = Color.FromArgb(30, 41, 59);
            label6.Location = new Point(13, 336);
            label6.Margin = new Padding(13, 0, 3, 0);
            label6.Name = "label6";
            label6.Size = new Size(124, 32);
            label6.TabIndex = 10;
            label6.Text = "Tên Khách";
            //
            // txtTenKH
            //
            txtTenKH.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenKH.Location = new Point(149, 332);
            txtTenKH.Name = "txtTenKH";
            txtTenKH.Size = new Size(214, 39);
            txtTenKH.TabIndex = 11;
            //
            // label7
            //
            label7.Anchor = AnchorStyles.Left;
            label7.AutoSize = true;
            label7.ForeColor = Color.FromArgb(30, 41, 59);
            label7.Location = new Point(13, 400);
            label7.Margin = new Padding(13, 0, 3, 0);
            label7.Name = "label7";
            label7.Size = new Size(107, 32);
            label7.TabIndex = 12;
            label7.Text = "Tiền Cọc";
            //
            // numTienCoc
            //
            numTienCoc.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numTienCoc.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            numTienCoc.Location = new Point(149, 396);
            numTienCoc.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numTienCoc.Name = "numTienCoc";
            numTienCoc.Size = new Size(214, 39);
            numTienCoc.TabIndex = 13;
            numTienCoc.ThousandsSeparator = true;
            //
            // label8
            //
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            label8.AutoSize = true;
            label8.ForeColor = Color.FromArgb(30, 41, 59);
            label8.Location = new Point(13, 470);
            label8.Margin = new Padding(13, 12, 3, 0);
            label8.Name = "label8";
            label8.Size = new Size(100, 32);
            label8.TabIndex = 14;
            label8.Text = "Ghi Chú";
            //
            // txtGhiChu
            //
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Location = new Point(149, 460);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(214, 52);
            txtGhiChu.TabIndex = 15;
            //
            // tblNut
            //
            tblNut.ColumnCount = 3;
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tblNut.Controls.Add(btnDatSan, 0, 0);
            tblNut.Controls.Add(btnHuyPhieu, 1, 0);
            tblNut.Controls.Add(btnLamMoi, 2, 0);
            tblNut.Dock = DockStyle.Fill;
            tblNut.Location = new Point(3, 594);
            tblNut.Name = "tblNut";
            tblNut.RowCount = 1;
            tblNut.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblNut.Size = new Size(366, 114);
            tblNut.TabIndex = 2;
            //
            // btnDatSan
            //
            btnDatSan.BackColor = Color.FromArgb(37, 99, 235);
            btnDatSan.Cursor = Cursors.Hand;
            btnDatSan.Dock = DockStyle.Fill;
            btnDatSan.FlatAppearance.BorderSize = 0;
            btnDatSan.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnDatSan.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnDatSan.FlatStyle = FlatStyle.Flat;
            btnDatSan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDatSan.ForeColor = Color.White;
            btnDatSan.Location = new Point(11, 19);
            btnDatSan.Margin = new Padding(8, 19, 8, 19);
            btnDatSan.Name = "btnDatSan";
            btnDatSan.Size = new Size(106, 76);
            btnDatSan.TabIndex = 0;
            btnDatSan.Text = "Đặt Sân";
            btnDatSan.UseVisualStyleBackColor = false;
            btnDatSan.Click += btnDatSan_Click;
            //
            // btnHuyPhieu
            //
            btnHuyPhieu.BackColor = Color.FromArgb(220, 38, 38);
            btnHuyPhieu.Cursor = Cursors.Hand;
            btnHuyPhieu.Dock = DockStyle.Fill;
            btnHuyPhieu.FlatAppearance.BorderSize = 0;
            btnHuyPhieu.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
            btnHuyPhieu.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnHuyPhieu.FlatStyle = FlatStyle.Flat;
            btnHuyPhieu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuyPhieu.ForeColor = Color.White;
            btnHuyPhieu.Location = new Point(133, 19);
            btnHuyPhieu.Margin = new Padding(8, 19, 8, 19);
            btnHuyPhieu.Name = "btnHuyPhieu";
            btnHuyPhieu.Size = new Size(106, 76);
            btnHuyPhieu.TabIndex = 1;
            btnHuyPhieu.Text = "Hủy";
            btnHuyPhieu.UseVisualStyleBackColor = false;
            btnHuyPhieu.Click += btnHuyPhieu_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.Dock = DockStyle.Fill;
            btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.FromArgb(30, 41, 59);
            btnLamMoi.Location = new Point(255, 19);
            btnLamMoi.Margin = new Padding(8, 19, 8, 19);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(108, 76);
            btnLamMoi.TabIndex = 2;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            //
            // ucDatSan
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(tblMain);
            Name = "ucDatSan";
            Size = new Size(1260, 717);
            Load += ucDatSan_Load;
            tblMain.ResumeLayout(false);
            tblTrai.ResumeLayout(false);
            tblTrai.PerformLayout();
            tblLoc.ResumeLayout(false);
            tblLoc.PerformLayout();
            fplChuThich.ResumeLayout(false);
            fplChuThich.PerformLayout();
            tblPhai.ResumeLayout(false);
            tblFieds.ResumeLayout(false);
            tblFieds.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTienCoc).EndInit();
            tblNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblMain;
        private TableLayoutPanel tblTrai;
        private Label lblTieuDeTrai;
        private TableLayoutPanel tblLoc;
        private Button btnTimKiem;
        private DateTimePicker dtpNgay;
        private Label lblLoaiSan;
        private ComboBox cboLoaiSan;
        private FlowLayoutPanel fplChuThich;
        private Label lblChuThich;
        private Panel pnlMauTrong;
        private Label lblMauTrong;
        private Panel pnlMauDaDat;
        private Label lblMauDaDat;
        private Panel pnlMauDangDa;
        private Label lblMauDangDa;
        private Panel pnlMauBaoTri;
        private Label lblMauBaoTri;
        private FlowLayoutPanel fplSoDoSan;
        private TableLayoutPanel tblPhai;
        private Label lblTieuDePhai;
        private TableLayoutPanel tblFieds;
        private Label label1;
        private TextBox txtSan;
        private Label label2;
        private TextBox txtNgay;
        private Label label3;
        private TextBox txtKhunGio;
        private Label label4;
        private TextBox txtDonGia;
        private Label label5;
        private TextBox txtSDT;
        private Label label6;
        private TextBox txtTenKH;
        private Label label7;
        private NumericUpDown numTienCoc;
        private Label label8;
        private TextBox txtGhiChu;
        private TableLayoutPanel tblNut;
        private Button btnDatSan;
        private Button btnHuyPhieu;
        private Button btnLamMoi;
    }
}
