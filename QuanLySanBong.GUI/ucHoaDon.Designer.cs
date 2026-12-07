namespace QuanLySanBong.GUI
{
    partial class ucHoaDon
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
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            tblMain = new TableLayoutPanel();
            tblLoc = new TableLayoutPanel();
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            cboTrangThai = new ComboBox();
            txtTim = new TextBox();
            btnTim = new Button();
            tblNoiDung = new TableLayoutPanel();
            dgvHoaDon = new DataGridView();
            colMaHD = new DataGridViewTextBoxColumn();
            colTenSan = new DataGridViewTextBoxColumn();
            colTenKH = new DataGridViewTextBoxColumn();
            colGioVao = new DataGridViewTextBoxColumn();
            colGioRa = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            colTrangThai = new DataGridViewTextBoxColumn();
            pnlChiTiet = new Panel();
            tblChiTiet = new TableLayoutPanel();
            lblMaHD = new Label();
            lblSan = new Label();
            lblKhach = new Label();
            lblGioVao = new Label();
            lblGioRa = new Label();
            dgvChiTiet = new DataGridView();
            colCtTenDV = new DataGridViewTextBoxColumn();
            colCtDVT = new DataGridViewTextBoxColumn();
            colCtSoLuong = new DataGridViewTextBoxColumn();
            colCtDonGia = new DataGridViewTextBoxColumn();
            colCtThanhTien = new DataGridViewTextBoxColumn();
            lblTienSan = new Label();
            lblTienDV = new Label();
            lblTongTien = new Label();
            flpNut = new FlowLayoutPanel();
            btnThanhToan = new Button();
            btnLamMoi = new Button();
            tblMain.SuspendLayout();
            tblLoc.SuspendLayout();
            tblNoiDung.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            pnlChiTiet.SuspendLayout();
            tblChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            flpNut.SuspendLayout();
            SuspendLayout();
            //
            // tblMain
            //
            tblMain.ColumnCount = 1;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMain.Controls.Add(tblLoc, 0, 0);
            tblMain.Controls.Add(tblNoiDung, 0, 1);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Location = new Point(0, 0);
            tblMain.Name = "tblMain";
            tblMain.RowCount = 2;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Size = new Size(1191, 777);
            tblMain.TabIndex = 0;
            //
            // tblLoc
            //
            tblLoc.ColumnCount = 5;
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            tblLoc.Controls.Add(dtpTuNgay, 0, 0);
            tblLoc.Controls.Add(dtpDenNgay, 1, 0);
            tblLoc.Controls.Add(cboTrangThai, 2, 0);
            tblLoc.Controls.Add(txtTim, 3, 0);
            tblLoc.Controls.Add(btnTim, 4, 0);
            tblLoc.Dock = DockStyle.Fill;
            tblLoc.Location = new Point(3, 3);
            tblLoc.Name = "tblLoc";
            tblLoc.RowCount = 1;
            tblLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLoc.Size = new Size(1185, 104);
            tblLoc.TabIndex = 0;
            //
            // dtpTuNgay
            //
            dtpTuNgay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpTuNgay.CustomFormat = "'Từ' dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(13, 32);
            dtpTuNgay.Margin = new Padding(13, 3, 13, 3);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(235, 39);
            dtpTuNgay.TabIndex = 0;
            //
            // dtpDenNgay
            //
            dtpDenNgay.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDenNgay.CustomFormat = "'Đến' dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(274, 32);
            dtpDenNgay.Margin = new Padding(13, 3, 13, 3);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(235, 39);
            dtpDenNgay.TabIndex = 1;
            //
            // cboTrangThai
            //
            cboTrangThai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.FormattingEnabled = true;
            cboTrangThai.Location = new Point(535, 32);
            cboTrangThai.Margin = new Padding(13, 3, 13, 3);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(187, 40);
            cboTrangThai.TabIndex = 2;
            //
            // txtTim
            //
            txtTim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTim.Location = new Point(748, 32);
            txtTim.Margin = new Padding(13, 3, 13, 3);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "Mã HĐ, tên sân, tên khách... (Enter để tìm)";
            txtTim.Size = new Size(258, 39);
            txtTim.TabIndex = 3;
            //
            // btnTim
            //
            btnTim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnTim.BackColor = Color.FromArgb(37, 99, 235);
            btnTim.Cursor = Cursors.Hand;
            btnTim.FlatAppearance.BorderSize = 0;
            btnTim.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnTim.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTim.ForeColor = Color.White;
            btnTim.Location = new Point(1032, 13);
            btnTim.Margin = new Padding(13, 3, 13, 3);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(140, 77);
            btnTim.TabIndex = 4;
            btnTim.Text = "🔍  Tìm kiếm";
            btnTim.UseVisualStyleBackColor = false;
            //
            // tblNoiDung
            //
            tblNoiDung.ColumnCount = 2;
            tblNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tblNoiDung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tblNoiDung.Controls.Add(dgvHoaDon, 0, 0);
            tblNoiDung.Controls.Add(pnlChiTiet, 1, 0);
            tblNoiDung.Dock = DockStyle.Fill;
            tblNoiDung.Location = new Point(3, 113);
            tblNoiDung.Name = "tblNoiDung";
            tblNoiDung.RowCount = 1;
            tblNoiDung.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblNoiDung.Size = new Size(1185, 661);
            tblNoiDung.TabIndex = 1;
            //
            // dgvHoaDon
            //
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AllowUserToResizeRows = false;
            dgvHoaDon.AutoGenerateColumns = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvHoaDon.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvHoaDon.BackgroundColor = Color.White;
            dgvHoaDon.BorderStyle = BorderStyle.None;
            dgvHoaDon.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHoaDon.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvHoaDon.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvHoaDon.ColumnHeadersHeight = 86;
            dgvHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[] { colMaHD, colTenSan, colTenKH, colGioVao, colGioRa, colTongTien, colTrangThai });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvHoaDon.DefaultCellStyle = dataGridViewCellStyle3;
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.EnableHeadersVisualStyles = false;
            dgvHoaDon.GridColor = Color.FromArgb(226, 232, 240);
            dgvHoaDon.Location = new Point(3, 3);
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.RowHeadersWidth = 82;
            dgvHoaDon.RowTemplate.Height = 74;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Size = new Size(705, 655);
            dgvHoaDon.TabIndex = 0;
            //
            // colMaHD
            //
            colMaHD.DataPropertyName = "MaHD";
            colMaHD.FillWeight = 50F;
            colMaHD.HeaderText = "Mã HĐ";
            colMaHD.MinimumWidth = 10;
            colMaHD.Name = "MaHD";
            colMaHD.ReadOnly = true;
            //
            // colTenSan
            //
            colTenSan.DataPropertyName = "TenSan";
            colTenSan.HeaderText = "Sân";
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
            // colTongTien
            //
            colTongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colTongTien.DefaultCellStyle = dataGridViewCellStyle6;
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
            // pnlChiTiet
            //
            pnlChiTiet.Controls.Add(tblChiTiet);
            pnlChiTiet.Dock = DockStyle.Fill;
            pnlChiTiet.Location = new Point(714, 3);
            pnlChiTiet.Name = "pnlChiTiet";
            pnlChiTiet.Padding = new Padding(22, 0, 0, 0);
            pnlChiTiet.Size = new Size(468, 655);
            pnlChiTiet.TabIndex = 1;
            //
            // tblChiTiet
            //
            tblChiTiet.BackColor = Color.White;
            tblChiTiet.ColumnCount = 1;
            tblChiTiet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblChiTiet.Controls.Add(lblMaHD, 0, 0);
            tblChiTiet.Controls.Add(lblSan, 0, 1);
            tblChiTiet.Controls.Add(lblKhach, 0, 2);
            tblChiTiet.Controls.Add(lblGioVao, 0, 3);
            tblChiTiet.Controls.Add(lblGioRa, 0, 4);
            tblChiTiet.Controls.Add(dgvChiTiet, 0, 5);
            tblChiTiet.Controls.Add(lblTienSan, 0, 6);
            tblChiTiet.Controls.Add(lblTienDV, 0, 7);
            tblChiTiet.Controls.Add(lblTongTien, 0, 8);
            tblChiTiet.Controls.Add(flpNut, 0, 9);
            tblChiTiet.Dock = DockStyle.Fill;
            tblChiTiet.Location = new Point(22, 0);
            tblChiTiet.Name = "tblChiTiet";
            tblChiTiet.Padding = new Padding(30, 17, 30, 22);
            tblChiTiet.RowCount = 10;
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.RowStyles.Add(new RowStyle());
            tblChiTiet.Size = new Size(446, 655);
            tblChiTiet.TabIndex = 0;
            //
            // lblMaHD
            //
            lblMaHD.AutoSize = true;
            lblMaHD.Dock = DockStyle.Fill;
            lblMaHD.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblMaHD.ForeColor = Color.FromArgb(30, 41, 59);
            lblMaHD.Location = new Point(30, 17);
            lblMaHD.Margin = new Padding(0, 6, 0, 6);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(386, 47);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Hóa đơn #0";
            //
            // lblSan
            //
            lblSan.AutoSize = true;
            lblSan.Dock = DockStyle.Fill;
            lblSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblSan.Location = new Point(30, 76);
            lblSan.Margin = new Padding(0, 6, 0, 6);
            lblSan.Name = "lblSan";
            lblSan.Size = new Size(386, 32);
            lblSan.TabIndex = 1;
            lblSan.Text = "Sân: ";
            //
            // lblKhach
            //
            lblKhach.AutoSize = true;
            lblKhach.Dock = DockStyle.Fill;
            lblKhach.ForeColor = Color.FromArgb(30, 41, 59);
            lblKhach.Location = new Point(30, 120);
            lblKhach.Margin = new Padding(0, 6, 0, 6);
            lblKhach.Name = "lblKhach";
            lblKhach.Size = new Size(386, 32);
            lblKhach.TabIndex = 2;
            lblKhach.Text = "Khách: ";
            //
            // lblGioVao
            //
            lblGioVao.AutoSize = true;
            lblGioVao.Dock = DockStyle.Fill;
            lblGioVao.ForeColor = Color.FromArgb(30, 41, 59);
            lblGioVao.Location = new Point(30, 164);
            lblGioVao.Margin = new Padding(0, 6, 0, 6);
            lblGioVao.Name = "lblGioVao";
            lblGioVao.Size = new Size(386, 32);
            lblGioVao.TabIndex = 3;
            lblGioVao.Text = "Giờ vào: ";
            //
            // lblGioRa
            //
            lblGioRa.AutoSize = true;
            lblGioRa.Dock = DockStyle.Fill;
            lblGioRa.ForeColor = Color.FromArgb(30, 41, 59);
            lblGioRa.Location = new Point(30, 208);
            lblGioRa.Margin = new Padding(0, 6, 0, 6);
            lblGioRa.Name = "lblGioRa";
            lblGioRa.Size = new Size(386, 32);
            lblGioRa.TabIndex = 4;
            lblGioRa.Text = "Giờ ra: ";
            //
            // dgvChiTiet
            //
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AllowUserToResizeRows = false;
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(248, 250, 252);
            dgvChiTiet.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvChiTiet.BackgroundColor = Color.White;
            dgvChiTiet.BorderStyle = BorderStyle.None;
            dgvChiTiet.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvChiTiet.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle8.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvChiTiet.ColumnHeadersHeight = 86;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colCtTenDV, colCtDVT, colCtSoLuong, colCtDonGia, colCtThanhTien });
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvChiTiet.DefaultCellStyle = dataGridViewCellStyle9;
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.EnableHeadersVisualStyles = false;
            dgvChiTiet.GridColor = Color.FromArgb(226, 232, 240);
            dgvChiTiet.Location = new Point(30, 261);
            dgvChiTiet.Margin = new Padding(0, 17, 0, 17);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.ReadOnly = true;
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 82;
            dgvChiTiet.RowTemplate.Height = 74;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(386, 100);
            dgvChiTiet.TabIndex = 5;
            //
            // colCtTenDV
            //
            colCtTenDV.DataPropertyName = "TenDV";
            colCtTenDV.HeaderText = "Dịch vụ";
            colCtTenDV.MinimumWidth = 10;
            colCtTenDV.Name = "TenDV";
            colCtTenDV.ReadOnly = true;
            //
            // colCtDVT
            //
            colCtDVT.DataPropertyName = "DVT";
            colCtDVT.HeaderText = "ĐVT";
            colCtDVT.MinimumWidth = 10;
            colCtDVT.Name = "DVT";
            colCtDVT.ReadOnly = true;
            //
            // colCtSoLuong
            //
            colCtSoLuong.DataPropertyName = "SoLuong";
            colCtSoLuong.HeaderText = "SL";
            colCtSoLuong.MinimumWidth = 10;
            colCtSoLuong.Name = "SoLuong";
            colCtSoLuong.ReadOnly = true;
            //
            // colCtDonGia
            //
            colCtDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle10.Format = "N0";
            colCtDonGia.DefaultCellStyle = dataGridViewCellStyle10;
            colCtDonGia.HeaderText = "Đơn giá";
            colCtDonGia.MinimumWidth = 10;
            colCtDonGia.Name = "DonGia";
            colCtDonGia.ReadOnly = true;
            //
            // colCtThanhTien
            //
            colCtThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle11.Format = "N0";
            colCtThanhTien.DefaultCellStyle = dataGridViewCellStyle11;
            colCtThanhTien.HeaderText = "Thành tiền";
            colCtThanhTien.MinimumWidth = 10;
            colCtThanhTien.Name = "ThanhTien";
            colCtThanhTien.ReadOnly = true;
            //
            // lblTienSan
            //
            lblTienSan.AutoSize = true;
            lblTienSan.Dock = DockStyle.Fill;
            lblTienSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblTienSan.Location = new Point(30, 395);
            lblTienSan.Margin = new Padding(0, 6, 0, 6);
            lblTienSan.Name = "lblTienSan";
            lblTienSan.Size = new Size(386, 32);
            lblTienSan.TabIndex = 6;
            lblTienSan.Text = "Tiền sân: 0 đ";
            //
            // lblTienDV
            //
            lblTienDV.AutoSize = true;
            lblTienDV.Dock = DockStyle.Fill;
            lblTienDV.ForeColor = Color.FromArgb(30, 41, 59);
            lblTienDV.Location = new Point(30, 439);
            lblTienDV.Margin = new Padding(0, 6, 0, 6);
            lblTienDV.Name = "lblTienDV";
            lblTienDV.Size = new Size(386, 32);
            lblTienDV.TabIndex = 7;
            lblTienDV.Text = "Tiền dịch vụ: 0 đ";
            //
            // lblTongTien
            //
            lblTongTien.AutoSize = true;
            lblTongTien.Dock = DockStyle.Fill;
            lblTongTien.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.FromArgb(37, 99, 235);
            lblTongTien.Location = new Point(30, 483);
            lblTongTien.Margin = new Padding(0, 6, 0, 6);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(386, 47);
            lblTongTien.TabIndex = 8;
            lblTongTien.Text = "TỔNG: 0 đ";
            //
            // flpNut
            //
            flpNut.AutoSize = true;
            flpNut.Controls.Add(btnThanhToan);
            flpNut.Controls.Add(btnLamMoi);
            flpNut.Dock = DockStyle.Fill;
            flpNut.Location = new Point(30, 542);
            flpNut.Margin = new Padding(0);
            flpNut.Name = "flpNut";
            flpNut.Size = new Size(386, 95);
            flpNut.TabIndex = 9;
            flpNut.WrapContents = false;
            //
            // btnThanhToan
            //
            btnThanhToan.BackColor = Color.FromArgb(37, 99, 235);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnThanhToan.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(0, 13);
            btnThanhToan.Margin = new Padding(0, 13, 22, 0);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(300, 82);
            btnThanhToan.TabIndex = 0;
            btnThanhToan.Text = "💳  Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.White;
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnLamMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.FromArgb(30, 41, 59);
            btnLamMoi.Location = new Point(322, 13);
            btnLamMoi.Margin = new Padding(0, 13, 22, 0);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(300, 82);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            //
            // ucHoaDon
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(tblMain);
            Name = "ucHoaDon";
            Size = new Size(1191, 777);
            Load += ucHoaDon_Load;
            tblMain.ResumeLayout(false);
            tblLoc.ResumeLayout(false);
            tblLoc.PerformLayout();
            tblNoiDung.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            pnlChiTiet.ResumeLayout(false);
            tblChiTiet.ResumeLayout(false);
            tblChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            flpNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblMain;
        private TableLayoutPanel tblLoc;
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private ComboBox cboTrangThai;
        private TextBox txtTim;
        private Button btnTim;
        private TableLayoutPanel tblNoiDung;
        private DataGridView dgvHoaDon;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colTenSan;
        private DataGridViewTextBoxColumn colTenKH;
        private DataGridViewTextBoxColumn colGioVao;
        private DataGridViewTextBoxColumn colGioRa;
        private DataGridViewTextBoxColumn colTongTien;
        private DataGridViewTextBoxColumn colTrangThai;
        private Panel pnlChiTiet;
        private TableLayoutPanel tblChiTiet;
        private Label lblMaHD;
        private Label lblSan;
        private Label lblKhach;
        private Label lblGioVao;
        private Label lblGioRa;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colCtTenDV;
        private DataGridViewTextBoxColumn colCtDVT;
        private DataGridViewTextBoxColumn colCtSoLuong;
        private DataGridViewTextBoxColumn colCtDonGia;
        private DataGridViewTextBoxColumn colCtThanhTien;
        private Label lblTienSan;
        private Label lblTienDV;
        private Label lblTongTien;
        private FlowLayoutPanel flpNut;
        private Button btnThanhToan;
        private Button btnLamMoi;
    }
}
