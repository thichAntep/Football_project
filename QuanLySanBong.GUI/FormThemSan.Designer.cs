namespace QuanLySanBong.GUI
{
    partial class FormThemSan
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            tlpChinh = new TableLayoutPanel();
            pnlDanhSach = new Panel();
            dgvDanhSachSan = new DataGridView();
            colDsTenSan = new DataGridViewTextBoxColumn();
            colDsLoaiSan = new DataGridViewTextBoxColumn();
            colDsTrangThai = new DataGridViewTextBoxColumn();
            colDsKhungGio = new DataGridViewTextBoxColumn();
            colDsGiaTien = new DataGridViewTextBoxColumn();
            pnlTrenThem = new Panel();
            btnThemSan = new Button();
            grpThemSan = new GroupBox();
            tlpThem = new TableLayoutPanel();
            lblTenSan = new Label();
            txtTenSan = new TextBox();
            lblLoaiSan = new Label();
            cboLoaiSan = new ComboBox();
            lblGiaTien = new Label();
            nudGiaTien = new NumericUpDown();
            lblKhungGio = new Label();
            clbKhungGio = new CheckedListBox();
            flpNutThem = new FlowLayoutPanel();
            btnLuuThem = new Button();
            btnHuy = new Button();
            pnlDanhSachXoa = new Panel();
            dgvDanhSachXoa = new DataGridView();
            colXoaTenSan = new DataGridViewTextBoxColumn();
            colXoaLoaiSan = new DataGridViewTextBoxColumn();
            colXoaTrangThai = new DataGridViewTextBoxColumn();
            colXoaKhungGio = new DataGridViewTextBoxColumn();
            colXoaGiaTien = new DataGridViewTextBoxColumn();
            pnlTrenXoa = new Panel();
            btnXoaSan = new Button();
            grpXoaSan = new GroupBox();
            tlpXoa = new TableLayoutPanel();
            lblChonSan = new Label();
            cboXoaSan = new ComboBox();
            lblChonKhungGio = new Label();
            cboXoaKhungGio = new ComboBox();
            lblThongTinLoai = new Label();
            lblLoaiSanXoa = new Label();
            lblThongTinGia = new Label();
            lblGiaTienXoa = new Label();
            flpNutXoa = new FlowLayoutPanel();
            btnXacNhanXoar = new Button();
            btnHuyXoa = new Button();
            tlpChinh.SuspendLayout();
            pnlDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachSan).BeginInit();
            pnlTrenThem.SuspendLayout();
            grpThemSan.SuspendLayout();
            tlpThem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiaTien).BeginInit();
            flpNutThem.SuspendLayout();
            pnlDanhSachXoa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachXoa).BeginInit();
            pnlTrenXoa.SuspendLayout();
            grpXoaSan.SuspendLayout();
            tlpXoa.SuspendLayout();
            flpNutXoa.SuspendLayout();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblTieuDe.Size = new Size(2200, 100);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Quản Lý Sân";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            //
            // tlpChinh
            //
            tlpChinh.ColumnCount = 2;
            tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpChinh.Controls.Add(pnlDanhSach, 0, 0);
            tlpChinh.Controls.Add(grpThemSan, 1, 0);
            tlpChinh.Controls.Add(pnlDanhSachXoa, 0, 1);
            tlpChinh.Controls.Add(grpXoaSan, 1, 1);
            tlpChinh.Dock = DockStyle.Fill;
            tlpChinh.Location = new Point(0, 100);
            tlpChinh.Name = "tlpChinh";
            tlpChinh.Padding = new Padding(22, 0, 22, 22);
            tlpChinh.RowCount = 2;
            tlpChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpChinh.Size = new Size(2200, 1150);
            tlpChinh.TabIndex = 1;
            //
            // pnlDanhSach
            //
            pnlDanhSach.Controls.Add(dgvDanhSachSan);
            pnlDanhSach.Controls.Add(pnlTrenThem);
            pnlDanhSach.Dock = DockStyle.Fill;
            pnlDanhSach.Location = new Point(25, 3);
            pnlDanhSach.Name = "pnlDanhSach";
            pnlDanhSach.Size = new Size(1170, 559);
            pnlDanhSach.TabIndex = 0;
            //
            // dgvDanhSachSan
            //
            dgvDanhSachSan.AllowUserToAddRows = false;
            dgvDanhSachSan.AllowUserToDeleteRows = false;
            dgvDanhSachSan.AllowUserToResizeRows = false;
            dgvDanhSachSan.AutoGenerateColumns = false;
            dgvDanhSachSan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvDanhSachSan.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvDanhSachSan.BackgroundColor = Color.White;
            dgvDanhSachSan.BorderStyle = BorderStyle.None;
            dgvDanhSachSan.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDanhSachSan.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvDanhSachSan.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvDanhSachSan.ColumnHeadersHeight = 86;
            dgvDanhSachSan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDanhSachSan.Columns.AddRange(new DataGridViewColumn[] { colDsTenSan, colDsLoaiSan, colDsTrangThai, colDsKhungGio, colDsGiaTien });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvDanhSachSan.DefaultCellStyle = dataGridViewCellStyle3;
            dgvDanhSachSan.Dock = DockStyle.Fill;
            dgvDanhSachSan.EnableHeadersVisualStyles = false;
            dgvDanhSachSan.GridColor = Color.FromArgb(226, 232, 240);
            dgvDanhSachSan.Location = new Point(0, 100);
            dgvDanhSachSan.MultiSelect = false;
            dgvDanhSachSan.Name = "dgvDanhSachSan";
            dgvDanhSachSan.ReadOnly = true;
            dgvDanhSachSan.RowHeadersVisible = false;
            dgvDanhSachSan.RowHeadersWidth = 82;
            dgvDanhSachSan.RowTemplate.Height = 74;
            dgvDanhSachSan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachSan.Size = new Size(1170, 459);
            dgvDanhSachSan.TabIndex = 1;
            //
            // colDsTenSan
            //
            colDsTenSan.DataPropertyName = "Tên sân";
            colDsTenSan.HeaderText = "Tên sân";
            colDsTenSan.MinimumWidth = 10;
            colDsTenSan.Name = "colDsTenSan";
            colDsTenSan.ReadOnly = true;
            //
            // colDsLoaiSan
            //
            colDsLoaiSan.DataPropertyName = "Loại sân";
            colDsLoaiSan.HeaderText = "Loại sân";
            colDsLoaiSan.MinimumWidth = 10;
            colDsLoaiSan.Name = "colDsLoaiSan";
            colDsLoaiSan.ReadOnly = true;
            //
            // colDsTrangThai
            //
            colDsTrangThai.DataPropertyName = "Trạng thái";
            colDsTrangThai.HeaderText = "Trạng thái";
            colDsTrangThai.MinimumWidth = 10;
            colDsTrangThai.Name = "colDsTrangThai";
            colDsTrangThai.ReadOnly = true;
            //
            // colDsKhungGio
            //
            colDsKhungGio.DataPropertyName = "Khung giờ";
            colDsKhungGio.HeaderText = "Khung giờ";
            colDsKhungGio.MinimumWidth = 10;
            colDsKhungGio.Name = "colDsKhungGio";
            colDsKhungGio.ReadOnly = true;
            //
            // colDsGiaTien
            //
            colDsGiaTien.DataPropertyName = "Giá tiền";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle4.Format = "N0";
            colDsGiaTien.DefaultCellStyle = dataGridViewCellStyle4;
            colDsGiaTien.HeaderText = "Giá tiền";
            colDsGiaTien.MinimumWidth = 10;
            colDsGiaTien.Name = "colDsGiaTien";
            colDsGiaTien.ReadOnly = true;
            //
            // pnlTrenThem
            //
            pnlTrenThem.Controls.Add(btnThemSan);
            pnlTrenThem.Dock = DockStyle.Top;
            pnlTrenThem.Location = new Point(0, 0);
            pnlTrenThem.Name = "pnlTrenThem";
            pnlTrenThem.Size = new Size(1170, 100);
            pnlTrenThem.TabIndex = 0;
            //
            // btnThemSan
            //
            btnThemSan.BackColor = Color.FromArgb(37, 99, 235);
            btnThemSan.Cursor = Cursors.Hand;
            btnThemSan.FlatAppearance.BorderSize = 0;
            btnThemSan.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnThemSan.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnThemSan.FlatStyle = FlatStyle.Flat;
            btnThemSan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemSan.ForeColor = Color.White;
            btnThemSan.Location = new Point(0, 9);
            btnThemSan.Name = "btnThemSan";
            btnThemSan.Size = new Size(300, 82);
            btnThemSan.TabIndex = 0;
            btnThemSan.Text = "Thêm Sân";
            btnThemSan.UseVisualStyleBackColor = false;
            btnThemSan.Click += btnThemSan_Click;
            //
            // grpThemSan
            //
            grpThemSan.Controls.Add(tlpThem);
            grpThemSan.Dock = DockStyle.Fill;
            grpThemSan.ForeColor = Color.FromArgb(30, 41, 59);
            grpThemSan.Location = new Point(1201, 3);
            grpThemSan.Name = "grpThemSan";
            grpThemSan.Size = new Size(974, 559);
            grpThemSan.TabIndex = 1;
            grpThemSan.TabStop = false;
            grpThemSan.Text = "Thông Tin Sân Mới";
            grpThemSan.Visible = false;
            //
            // tlpThem
            //
            tlpThem.ColumnCount = 2;
            tlpThem.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tlpThem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpThem.Controls.Add(lblTenSan, 0, 0);
            tlpThem.Controls.Add(txtTenSan, 1, 0);
            tlpThem.Controls.Add(lblLoaiSan, 0, 1);
            tlpThem.Controls.Add(cboLoaiSan, 1, 1);
            tlpThem.Controls.Add(lblGiaTien, 0, 2);
            tlpThem.Controls.Add(nudGiaTien, 1, 2);
            tlpThem.Controls.Add(lblKhungGio, 0, 3);
            tlpThem.Controls.Add(clbKhungGio, 1, 3);
            tlpThem.Controls.Add(flpNutThem, 0, 4);
            tlpThem.SetColumnSpan(flpNutThem, 2);
            tlpThem.Dock = DockStyle.Fill;
            tlpThem.Location = new Point(3, 35);
            tlpThem.Name = "tlpThem";
            tlpThem.Padding = new Padding(22, 9, 22, 9);
            tlpThem.RowCount = 5;
            tlpThem.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpThem.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpThem.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpThem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThem.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tlpThem.Size = new Size(968, 521);
            tlpThem.TabIndex = 0;
            //
            // lblTenSan
            //
            lblTenSan.Anchor = AnchorStyles.Left;
            lblTenSan.AutoSize = true;
            lblTenSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblTenSan.Location = new Point(25, 35);
            lblTenSan.Name = "lblTenSan";
            lblTenSan.Size = new Size(98, 32);
            lblTenSan.TabIndex = 0;
            lblTenSan.Text = "Tên Sân";
            //
            // txtTenSan
            //
            txtTenSan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenSan.Location = new Point(225, 32);
            txtTenSan.Name = "txtTenSan";
            txtTenSan.Size = new Size(718, 39);
            txtTenSan.TabIndex = 1;
            //
            // lblLoaiSan
            //
            lblLoaiSan.Anchor = AnchorStyles.Left;
            lblLoaiSan.AutoSize = true;
            lblLoaiSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblLoaiSan.Location = new Point(25, 119);
            lblLoaiSan.Name = "lblLoaiSan";
            lblLoaiSan.Size = new Size(103, 32);
            lblLoaiSan.TabIndex = 2;
            lblLoaiSan.Text = "Loại Sân";
            //
            // cboLoaiSan
            //
            cboLoaiSan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLoaiSan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSan.FormattingEnabled = true;
            cboLoaiSan.Location = new Point(225, 115);
            cboLoaiSan.Name = "cboLoaiSan";
            cboLoaiSan.Size = new Size(718, 40);
            cboLoaiSan.TabIndex = 3;
            cboLoaiSan.SelectedIndexChanged += cboLoaiSan_SelectedIndexChanged;
            //
            // lblGiaTien
            //
            lblGiaTien.Anchor = AnchorStyles.Left;
            lblGiaTien.AutoSize = true;
            lblGiaTien.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaTien.Location = new Point(25, 203);
            lblGiaTien.Name = "lblGiaTien";
            lblGiaTien.Size = new Size(101, 32);
            lblGiaTien.TabIndex = 4;
            lblGiaTien.Text = "Giá Tiền";
            //
            // nudGiaTien
            //
            nudGiaTien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudGiaTien.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            nudGiaTien.Location = new Point(225, 200);
            nudGiaTien.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            nudGiaTien.Name = "nudGiaTien";
            nudGiaTien.Size = new Size(718, 39);
            nudGiaTien.TabIndex = 5;
            nudGiaTien.ThousandsSeparator = true;
            //
            // lblKhungGio
            //
            lblKhungGio.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            lblKhungGio.AutoSize = true;
            lblKhungGio.ForeColor = Color.FromArgb(30, 41, 59);
            lblKhungGio.Location = new Point(25, 270);
            lblKhungGio.Margin = new Padding(3, 12, 3, 0);
            lblKhungGio.Name = "lblKhungGio";
            lblKhungGio.Size = new Size(127, 32);
            lblKhungGio.TabIndex = 6;
            lblKhungGio.Text = "Khung Giờ";
            //
            // clbKhungGio
            //
            clbKhungGio.Dock = DockStyle.Fill;
            clbKhungGio.FormattingEnabled = true;
            clbKhungGio.Location = new Point(225, 261);
            clbKhungGio.Name = "clbKhungGio";
            clbKhungGio.Size = new Size(718, 141);
            clbKhungGio.TabIndex = 7;
            //
            // flpNutThem
            //
            flpNutThem.Controls.Add(btnLuuThem);
            flpNutThem.Controls.Add(btnHuy);
            flpNutThem.Dock = DockStyle.Fill;
            flpNutThem.Location = new Point(25, 411);
            flpNutThem.Name = "flpNutThem";
            flpNutThem.Size = new Size(918, 98);
            flpNutThem.TabIndex = 8;
            //
            // btnLuuThem
            //
            btnLuuThem.BackColor = Color.FromArgb(37, 99, 235);
            btnLuuThem.Cursor = Cursors.Hand;
            btnLuuThem.FlatAppearance.BorderSize = 0;
            btnLuuThem.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnLuuThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnLuuThem.FlatStyle = FlatStyle.Flat;
            btnLuuThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLuuThem.ForeColor = Color.White;
            btnLuuThem.Location = new Point(3, 13);
            btnLuuThem.Margin = new Padding(3, 13, 22, 3);
            btnLuuThem.Name = "btnLuuThem";
            btnLuuThem.Size = new Size(300, 82);
            btnLuuThem.TabIndex = 0;
            btnLuuThem.Text = "Lưu Sân";
            btnLuuThem.UseVisualStyleBackColor = false;
            btnLuuThem.Click += btnLuuThem_Click;
            //
            // btnHuy
            //
            btnHuy.BackColor = Color.White;
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnHuy.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnHuy.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuy.ForeColor = Color.FromArgb(30, 41, 59);
            btnHuy.Location = new Point(328, 13);
            btnHuy.Margin = new Padding(3, 13, 22, 3);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(300, 82);
            btnHuy.TabIndex = 1;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            //
            // pnlDanhSachXoa
            //
            pnlDanhSachXoa.Controls.Add(dgvDanhSachXoa);
            pnlDanhSachXoa.Controls.Add(pnlTrenXoa);
            pnlDanhSachXoa.Dock = DockStyle.Fill;
            pnlDanhSachXoa.Location = new Point(25, 568);
            pnlDanhSachXoa.Name = "pnlDanhSachXoa";
            pnlDanhSachXoa.Size = new Size(1170, 560);
            pnlDanhSachXoa.TabIndex = 2;
            //
            // dgvDanhSachXoa
            //
            dgvDanhSachXoa.AllowUserToAddRows = false;
            dgvDanhSachXoa.AllowUserToDeleteRows = false;
            dgvDanhSachXoa.AllowUserToResizeRows = false;
            dgvDanhSachXoa.AutoGenerateColumns = false;
            dgvDanhSachXoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(248, 250, 252);
            dgvDanhSachXoa.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            dgvDanhSachXoa.BackgroundColor = Color.White;
            dgvDanhSachXoa.BorderStyle = BorderStyle.None;
            dgvDanhSachXoa.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDanhSachXoa.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle6.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvDanhSachXoa.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvDanhSachXoa.ColumnHeadersHeight = 86;
            dgvDanhSachXoa.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDanhSachXoa.Columns.AddRange(new DataGridViewColumn[] { colXoaTenSan, colXoaLoaiSan, colXoaTrangThai, colXoaKhungGio, colXoaGiaTien });
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = Color.White;
            dataGridViewCellStyle7.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
            dgvDanhSachXoa.DefaultCellStyle = dataGridViewCellStyle7;
            dgvDanhSachXoa.Dock = DockStyle.Fill;
            dgvDanhSachXoa.EnableHeadersVisualStyles = false;
            dgvDanhSachXoa.GridColor = Color.FromArgb(226, 232, 240);
            dgvDanhSachXoa.Location = new Point(0, 100);
            dgvDanhSachXoa.MultiSelect = false;
            dgvDanhSachXoa.Name = "dgvDanhSachXoa";
            dgvDanhSachXoa.ReadOnly = true;
            dgvDanhSachXoa.RowHeadersVisible = false;
            dgvDanhSachXoa.RowHeadersWidth = 82;
            dgvDanhSachXoa.RowTemplate.Height = 74;
            dgvDanhSachXoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachXoa.Size = new Size(1170, 460);
            dgvDanhSachXoa.TabIndex = 1;
            //
            // colXoaTenSan
            //
            colXoaTenSan.DataPropertyName = "Tên sân";
            colXoaTenSan.HeaderText = "Tên sân";
            colXoaTenSan.MinimumWidth = 10;
            colXoaTenSan.Name = "colXoaTenSan";
            colXoaTenSan.ReadOnly = true;
            //
            // colXoaLoaiSan
            //
            colXoaLoaiSan.DataPropertyName = "Loại sân";
            colXoaLoaiSan.HeaderText = "Loại sân";
            colXoaLoaiSan.MinimumWidth = 10;
            colXoaLoaiSan.Name = "colXoaLoaiSan";
            colXoaLoaiSan.ReadOnly = true;
            //
            // colXoaTrangThai
            //
            colXoaTrangThai.DataPropertyName = "Trạng thái";
            colXoaTrangThai.HeaderText = "Trạng thái";
            colXoaTrangThai.MinimumWidth = 10;
            colXoaTrangThai.Name = "colXoaTrangThai";
            colXoaTrangThai.ReadOnly = true;
            //
            // colXoaKhungGio
            //
            colXoaKhungGio.DataPropertyName = "Khung giờ";
            colXoaKhungGio.HeaderText = "Khung giờ";
            colXoaKhungGio.MinimumWidth = 10;
            colXoaKhungGio.Name = "colXoaKhungGio";
            colXoaKhungGio.ReadOnly = true;
            //
            // colXoaGiaTien
            //
            colXoaGiaTien.DataPropertyName = "Giá tiền";
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle8.Format = "N0";
            colXoaGiaTien.DefaultCellStyle = dataGridViewCellStyle8;
            colXoaGiaTien.HeaderText = "Giá tiền";
            colXoaGiaTien.MinimumWidth = 10;
            colXoaGiaTien.Name = "colXoaGiaTien";
            colXoaGiaTien.ReadOnly = true;
            //
            // pnlTrenXoa
            //
            pnlTrenXoa.Controls.Add(btnXoaSan);
            pnlTrenXoa.Dock = DockStyle.Top;
            pnlTrenXoa.Location = new Point(0, 0);
            pnlTrenXoa.Name = "pnlTrenXoa";
            pnlTrenXoa.Size = new Size(1170, 100);
            pnlTrenXoa.TabIndex = 0;
            //
            // btnXoaSan
            //
            btnXoaSan.BackColor = Color.White;
            btnXoaSan.Cursor = Cursors.Hand;
            btnXoaSan.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnXoaSan.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnXoaSan.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnXoaSan.FlatStyle = FlatStyle.Flat;
            btnXoaSan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoaSan.ForeColor = Color.FromArgb(30, 41, 59);
            btnXoaSan.Location = new Point(0, 9);
            btnXoaSan.Name = "btnXoaSan";
            btnXoaSan.Size = new Size(300, 82);
            btnXoaSan.TabIndex = 0;
            btnXoaSan.Text = "Xóa khung giờ";
            btnXoaSan.UseVisualStyleBackColor = false;
            btnXoaSan.Click += btnXoaSan_Click;
            //
            // grpXoaSan
            //
            grpXoaSan.Controls.Add(tlpXoa);
            grpXoaSan.Dock = DockStyle.Fill;
            grpXoaSan.ForeColor = Color.FromArgb(30, 41, 59);
            grpXoaSan.Location = new Point(1201, 568);
            grpXoaSan.Name = "grpXoaSan";
            grpXoaSan.Size = new Size(974, 560);
            grpXoaSan.TabIndex = 3;
            grpXoaSan.TabStop = false;
            grpXoaSan.Text = "Thông Tin Sân Cần Xóa";
            grpXoaSan.Visible = false;
            //
            // tlpXoa
            //
            tlpXoa.ColumnCount = 2;
            tlpXoa.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tlpXoa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpXoa.Controls.Add(lblChonSan, 0, 0);
            tlpXoa.Controls.Add(cboXoaSan, 1, 0);
            tlpXoa.Controls.Add(lblChonKhungGio, 0, 1);
            tlpXoa.Controls.Add(cboXoaKhungGio, 1, 1);
            tlpXoa.Controls.Add(lblThongTinLoai, 0, 2);
            tlpXoa.Controls.Add(lblLoaiSanXoa, 1, 2);
            tlpXoa.Controls.Add(lblThongTinGia, 0, 3);
            tlpXoa.Controls.Add(lblGiaTienXoa, 1, 3);
            tlpXoa.Controls.Add(flpNutXoa, 0, 4);
            tlpXoa.SetColumnSpan(flpNutXoa, 2);
            tlpXoa.Dock = DockStyle.Fill;
            tlpXoa.Location = new Point(3, 35);
            tlpXoa.Name = "tlpXoa";
            tlpXoa.Padding = new Padding(22, 9, 22, 9);
            tlpXoa.RowCount = 5;
            tlpXoa.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpXoa.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpXoa.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpXoa.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            tlpXoa.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpXoa.Size = new Size(968, 522);
            tlpXoa.TabIndex = 0;
            //
            // lblChonSan
            //
            lblChonSan.Anchor = AnchorStyles.Left;
            lblChonSan.AutoSize = true;
            lblChonSan.ForeColor = Color.FromArgb(30, 41, 59);
            lblChonSan.Location = new Point(25, 35);
            lblChonSan.Name = "lblChonSan";
            lblChonSan.Size = new Size(117, 32);
            lblChonSan.TabIndex = 0;
            lblChonSan.Text = "Chọn Sân";
            //
            // cboXoaSan
            //
            cboXoaSan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboXoaSan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboXoaSan.FormattingEnabled = true;
            cboXoaSan.Location = new Point(225, 31);
            cboXoaSan.Name = "cboXoaSan";
            cboXoaSan.Size = new Size(718, 40);
            cboXoaSan.TabIndex = 1;
            cboXoaSan.SelectedIndexChanged += cboXoaSan_SelectedIndexChanged;
            //
            // lblChonKhungGio
            //
            lblChonKhungGio.Anchor = AnchorStyles.Left;
            lblChonKhungGio.AutoSize = true;
            lblChonKhungGio.ForeColor = Color.FromArgb(30, 41, 59);
            lblChonKhungGio.Location = new Point(25, 119);
            lblChonKhungGio.Name = "lblChonKhungGio";
            lblChonKhungGio.Size = new Size(127, 32);
            lblChonKhungGio.TabIndex = 2;
            lblChonKhungGio.Text = "Khung Giờ";
            //
            // cboXoaKhungGio
            //
            cboXoaKhungGio.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboXoaKhungGio.DropDownStyle = ComboBoxStyle.DropDownList;
            cboXoaKhungGio.FormattingEnabled = true;
            cboXoaKhungGio.Location = new Point(225, 115);
            cboXoaKhungGio.Name = "cboXoaKhungGio";
            cboXoaKhungGio.Size = new Size(718, 40);
            cboXoaKhungGio.TabIndex = 3;
            cboXoaKhungGio.SelectedIndexChanged += cboXoaKhungGio_SelectedIndexChanged;
            //
            // lblThongTinLoai
            //
            lblThongTinLoai.Anchor = AnchorStyles.Left;
            lblThongTinLoai.AutoSize = true;
            lblThongTinLoai.ForeColor = Color.FromArgb(30, 41, 59);
            lblThongTinLoai.Location = new Point(25, 203);
            lblThongTinLoai.Name = "lblThongTinLoai";
            lblThongTinLoai.Size = new Size(103, 32);
            lblThongTinLoai.TabIndex = 4;
            lblThongTinLoai.Text = "Loại Sân";
            //
            // lblLoaiSanXoa
            //
            lblLoaiSanXoa.Anchor = AnchorStyles.Left;
            lblLoaiSanXoa.AutoSize = true;
            lblLoaiSanXoa.ForeColor = Color.FromArgb(30, 41, 59);
            lblLoaiSanXoa.Location = new Point(225, 203);
            lblLoaiSanXoa.Name = "lblLoaiSanXoa";
            lblLoaiSanXoa.Size = new Size(124, 32);
            lblLoaiSanXoa.TabIndex = 5;
            lblLoaiSanXoa.Text = "Chưa chọn";
            //
            // lblThongTinGia
            //
            lblThongTinGia.Anchor = AnchorStyles.Left;
            lblThongTinGia.AutoSize = true;
            lblThongTinGia.ForeColor = Color.FromArgb(30, 41, 59);
            lblThongTinGia.Location = new Point(25, 287);
            lblThongTinGia.Name = "lblThongTinGia";
            lblThongTinGia.Size = new Size(101, 32);
            lblThongTinGia.TabIndex = 6;
            lblThongTinGia.Text = "Giá Tiền";
            //
            // lblGiaTienXoa
            //
            lblGiaTienXoa.Anchor = AnchorStyles.Left;
            lblGiaTienXoa.AutoSize = true;
            lblGiaTienXoa.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaTienXoa.Location = new Point(225, 287);
            lblGiaTienXoa.Name = "lblGiaTienXoa";
            lblGiaTienXoa.Size = new Size(124, 32);
            lblGiaTienXoa.TabIndex = 7;
            lblGiaTienXoa.Text = "Chưa chọn";
            //
            // flpNutXoa
            //
            flpNutXoa.Controls.Add(btnXacNhanXoar);
            flpNutXoa.Controls.Add(btnHuyXoa);
            flpNutXoa.Dock = DockStyle.Fill;
            flpNutXoa.Location = new Point(25, 348);
            flpNutXoa.Name = "flpNutXoa";
            flpNutXoa.Size = new Size(918, 165);
            flpNutXoa.TabIndex = 8;
            //
            // btnXacNhanXoar
            //
            btnXacNhanXoar.BackColor = Color.FromArgb(220, 38, 38);
            btnXacNhanXoar.Cursor = Cursors.Hand;
            btnXacNhanXoar.FlatAppearance.BorderSize = 0;
            btnXacNhanXoar.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
            btnXacNhanXoar.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnXacNhanXoar.FlatStyle = FlatStyle.Flat;
            btnXacNhanXoar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXacNhanXoar.ForeColor = Color.White;
            btnXacNhanXoar.Location = new Point(3, 13);
            btnXacNhanXoar.Margin = new Padding(3, 13, 22, 3);
            btnXacNhanXoar.Name = "btnXacNhanXoar";
            btnXacNhanXoar.Size = new Size(300, 82);
            btnXacNhanXoar.TabIndex = 0;
            btnXacNhanXoar.Text = "Xóa Khung Giờ";
            btnXacNhanXoar.UseVisualStyleBackColor = false;
            btnXacNhanXoar.Click += btnXacNhanXoar_Click;
            //
            // btnHuyXoa
            //
            btnHuyXoa.BackColor = Color.White;
            btnHuyXoa.Cursor = Cursors.Hand;
            btnHuyXoa.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnHuyXoa.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnHuyXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnHuyXoa.FlatStyle = FlatStyle.Flat;
            btnHuyXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHuyXoa.ForeColor = Color.FromArgb(30, 41, 59);
            btnHuyXoa.Location = new Point(328, 13);
            btnHuyXoa.Margin = new Padding(3, 13, 22, 3);
            btnHuyXoa.Name = "btnHuyXoa";
            btnHuyXoa.Size = new Size(300, 82);
            btnHuyXoa.TabIndex = 1;
            btnHuyXoa.Text = "Hủy";
            btnHuyXoa.UseVisualStyleBackColor = false;
            btnHuyXoa.Click += btnHuyXoa_Click;
            //
            // FormThemSan
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(2200, 1250);
            Controls.Add(tlpChinh);
            Controls.Add(lblTieuDe);
            Name = "FormThemSan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý sân";
            Load += FormThemSan_Load;
            tlpChinh.ResumeLayout(false);
            pnlDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachSan).EndInit();
            pnlTrenThem.ResumeLayout(false);
            grpThemSan.ResumeLayout(false);
            tlpThem.ResumeLayout(false);
            tlpThem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudGiaTien).EndInit();
            flpNutThem.ResumeLayout(false);
            pnlDanhSachXoa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachXoa).EndInit();
            pnlTrenXoa.ResumeLayout(false);
            grpXoaSan.ResumeLayout(false);
            tlpXoa.ResumeLayout(false);
            tlpXoa.PerformLayout();
            flpNutXoa.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTieuDe;
        private TableLayoutPanel tlpChinh;
        private Panel pnlDanhSach;
        private DataGridView dgvDanhSachSan;
        private DataGridViewTextBoxColumn colDsTenSan;
        private DataGridViewTextBoxColumn colDsLoaiSan;
        private DataGridViewTextBoxColumn colDsTrangThai;
        private DataGridViewTextBoxColumn colDsKhungGio;
        private DataGridViewTextBoxColumn colDsGiaTien;
        private Panel pnlTrenThem;
        private Button btnThemSan;
        private GroupBox grpThemSan;
        private TableLayoutPanel tlpThem;
        private Label lblTenSan;
        private TextBox txtTenSan;
        private Label lblLoaiSan;
        private ComboBox cboLoaiSan;
        private Label lblGiaTien;
        private NumericUpDown nudGiaTien;
        private Label lblKhungGio;
        private CheckedListBox clbKhungGio;
        private FlowLayoutPanel flpNutThem;
        private Button btnLuuThem;
        private Button btnHuy;
        private Panel pnlDanhSachXoa;
        private DataGridView dgvDanhSachXoa;
        private DataGridViewTextBoxColumn colXoaTenSan;
        private DataGridViewTextBoxColumn colXoaLoaiSan;
        private DataGridViewTextBoxColumn colXoaTrangThai;
        private DataGridViewTextBoxColumn colXoaKhungGio;
        private DataGridViewTextBoxColumn colXoaGiaTien;
        private Panel pnlTrenXoa;
        private Button btnXoaSan;
        private GroupBox grpXoaSan;
        private TableLayoutPanel tlpXoa;
        private Label lblChonSan;
        private ComboBox cboXoaSan;
        private Label lblChonKhungGio;
        private ComboBox cboXoaKhungGio;
        private Label lblThongTinLoai;
        private Label lblLoaiSanXoa;
        private Label lblThongTinGia;
        private Label lblGiaTienXoa;
        private FlowLayoutPanel flpNutXoa;
        private Button btnXacNhanXoar;
        private Button btnHuyXoa;
    }
}
