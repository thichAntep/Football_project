namespace QuanLySanBong.GUI
{
    partial class ucDichVu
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
            tblMain = new TableLayoutPanel();
            tblTrai = new TableLayoutPanel();
            lblTieuDeTrai = new Label();
            tblLoc = new TableLayoutPanel();
            txtTimKiem = new TextBox();
            cboLoaiDV = new ComboBox();
            fplDichVu = new FlowLayoutPanel();
            tblPhai = new TableLayoutPanel();
            lblTieuDePhai = new Label();
            cboSanDangDa = new ComboBox();
            dgvPhieu = new DataGridView();
            colMaDV = new DataGridViewTextBoxColumn();
            colTenDV = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            colXoa = new DataGridViewButtonColumn();
            tblNut = new TableLayoutPanel();
            btnThanhToan = new Button();
            btnInHoaDon = new Button();
            tblMain.SuspendLayout();
            tblTrai.SuspendLayout();
            tblLoc.SuspendLayout();
            tblPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).BeginInit();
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
            tblMain.Size = new Size(1196, 729);
            tblMain.TabIndex = 0;
            //
            // tblTrai
            //
            tblTrai.ColumnCount = 1;
            tblTrai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblTrai.Controls.Add(lblTieuDeTrai, 0, 0);
            tblTrai.Controls.Add(tblLoc, 0, 1);
            tblTrai.Controls.Add(fplDichVu, 0, 2);
            tblTrai.Dock = DockStyle.Fill;
            tblTrai.Location = new Point(3, 3);
            tblTrai.Name = "tblTrai";
            tblTrai.RowCount = 3;
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tblTrai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblTrai.Size = new Size(831, 723);
            tblTrai.TabIndex = 0;
            //
            // lblTieuDeTrai
            //
            lblTieuDeTrai.Dock = DockStyle.Fill;
            lblTieuDeTrai.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTieuDeTrai.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDeTrai.Location = new Point(3, 0);
            lblTieuDeTrai.Name = "lblTieuDeTrai";
            lblTieuDeTrai.Size = new Size(825, 70);
            lblTieuDeTrai.TabIndex = 0;
            lblTieuDeTrai.Text = "Dịch Vụ Thêm";
            lblTieuDeTrai.TextAlign = ContentAlignment.MiddleCenter;
            //
            // tblLoc
            //
            tblLoc.ColumnCount = 2;
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tblLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tblLoc.Controls.Add(txtTimKiem, 0, 0);
            tblLoc.Controls.Add(cboLoaiDV, 1, 0);
            tblLoc.Dock = DockStyle.Fill;
            tblLoc.Location = new Point(3, 73);
            tblLoc.Name = "tblLoc";
            tblLoc.RowCount = 1;
            tblLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblLoc.Size = new Size(825, 84);
            tblLoc.TabIndex = 1;
            //
            // txtTimKiem
            //
            txtTimKiem.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTimKiem.Location = new Point(13, 22);
            txtTimKiem.Margin = new Padding(13, 3, 13, 3);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "🔍 Nhập tên món/dịch vụ cần tìm...";
            txtTimKiem.Size = new Size(510, 39);
            txtTimKiem.TabIndex = 0;
            //
            // cboLoaiDV
            //
            cboLoaiDV.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDV.FormattingEnabled = true;
            cboLoaiDV.Location = new Point(549, 22);
            cboLoaiDV.Margin = new Padding(13, 3, 13, 3);
            cboLoaiDV.Name = "cboLoaiDV";
            cboLoaiDV.Size = new Size(263, 40);
            cboLoaiDV.TabIndex = 1;
            //
            // fplDichVu
            //
            fplDichVu.AutoScroll = true;
            fplDichVu.BackColor = Color.FromArgb(243, 246, 250);
            fplDichVu.Dock = DockStyle.Fill;
            fplDichVu.Location = new Point(3, 163);
            fplDichVu.Name = "fplDichVu";
            fplDichVu.Size = new Size(825, 557);
            fplDichVu.TabIndex = 2;
            //
            // tblPhai
            //
            tblPhai.ColumnCount = 1;
            tblPhai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblPhai.Controls.Add(lblTieuDePhai, 0, 0);
            tblPhai.Controls.Add(cboSanDangDa, 0, 1);
            tblPhai.Controls.Add(dgvPhieu, 0, 2);
            tblPhai.Controls.Add(tblNut, 0, 3);
            tblPhai.Dock = DockStyle.Fill;
            tblPhai.Location = new Point(840, 3);
            tblPhai.Name = "tblPhai";
            tblPhai.RowCount = 4;
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblPhai.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tblPhai.Size = new Size(353, 723);
            tblPhai.TabIndex = 1;
            //
            // lblTieuDePhai
            //
            lblTieuDePhai.Dock = DockStyle.Fill;
            lblTieuDePhai.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblTieuDePhai.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDePhai.Location = new Point(3, 0);
            lblTieuDePhai.Name = "lblTieuDePhai";
            lblTieuDePhai.Size = new Size(347, 70);
            lblTieuDePhai.TabIndex = 0;
            lblTieuDePhai.Text = "Phiếu Thanh Toán";
            lblTieuDePhai.TextAlign = ContentAlignment.MiddleCenter;
            //
            // cboSanDangDa
            //
            cboSanDangDa.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboSanDangDa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanDangDa.FormattingEnabled = true;
            cboSanDangDa.Location = new Point(13, 90);
            cboSanDangDa.Margin = new Padding(13, 3, 13, 3);
            cboSanDangDa.Name = "cboSanDangDa";
            cboSanDangDa.Size = new Size(327, 40);
            cboSanDangDa.TabIndex = 1;
            //
            // dgvPhieu
            //
            dgvPhieu.AllowUserToAddRows = false;
            dgvPhieu.AllowUserToDeleteRows = false;
            dgvPhieu.AllowUserToResizeRows = false;
            dgvPhieu.AutoGenerateColumns = false;
            dgvPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvPhieu.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvPhieu.BackgroundColor = Color.White;
            dgvPhieu.BorderStyle = BorderStyle.None;
            dgvPhieu.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPhieu.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvPhieu.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvPhieu.ColumnHeadersHeight = 86;
            dgvPhieu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvPhieu.Columns.AddRange(new DataGridViewColumn[] { colMaDV, colTenDV, colSoLuong, colDonGia, colThanhTien, colXoa });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvPhieu.DefaultCellStyle = dataGridViewCellStyle3;
            dgvPhieu.Dock = DockStyle.Fill;
            dgvPhieu.EnableHeadersVisualStyles = false;
            dgvPhieu.GridColor = Color.FromArgb(226, 232, 240);
            dgvPhieu.Location = new Point(3, 143);
            dgvPhieu.Name = "dgvPhieu";
            dgvPhieu.RowHeadersVisible = false;
            dgvPhieu.RowHeadersWidth = 82;
            dgvPhieu.RowTemplate.Height = 74;
            dgvPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPhieu.Size = new Size(347, 467);
            dgvPhieu.TabIndex = 2;
            dgvPhieu.CellContentClick += dgvPhieu_CellContentClick;
            //
            // colMaDV
            //
            colMaDV.DataPropertyName = "MaDV";
            colMaDV.HeaderText = "MaDV";
            colMaDV.MinimumWidth = 10;
            colMaDV.Name = "colMaDV";
            colMaDV.Visible = false;
            //
            // colTenDV
            //
            colTenDV.DataPropertyName = "TenDV";
            colTenDV.FillWeight = 42F;
            colTenDV.HeaderText = "Tên dịch vụ";
            colTenDV.MinimumWidth = 10;
            colTenDV.Name = "colTenDV";
            colTenDV.ReadOnly = true;
            //
            // colSoLuong
            //
            colSoLuong.DataPropertyName = "SoLuong";
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoLuong.DefaultCellStyle = dataGridViewCellStyle4;
            colSoLuong.FillWeight = 13F;
            colSoLuong.HeaderText = "SL";
            colSoLuong.MinimumWidth = 10;
            colSoLuong.Name = "colSoLuong";
            colSoLuong.ReadOnly = true;
            //
            // colDonGia
            //
            colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle5;
            colDonGia.FillWeight = 20F;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 10;
            colDonGia.Name = "colDonGia";
            colDonGia.ReadOnly = true;
            //
            // colThanhTien
            //
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle6.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle6;
            colThanhTien.FillWeight = 23F;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 10;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            //
            // colXoa
            //
            colXoa.FillWeight = 10F;
            colXoa.FlatStyle = FlatStyle.Flat;
            colXoa.HeaderText = "";
            colXoa.MinimumWidth = 10;
            colXoa.Name = "colXoa";
            colXoa.Text = "✕";
            colXoa.UseColumnTextForButtonValue = true;
            //
            // tblNut
            //
            tblNut.ColumnCount = 2;
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblNut.Controls.Add(btnThanhToan, 0, 0);
            tblNut.Controls.Add(btnInHoaDon, 1, 0);
            tblNut.Dock = DockStyle.Fill;
            tblNut.Location = new Point(3, 616);
            tblNut.Name = "tblNut";
            tblNut.RowCount = 1;
            tblNut.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblNut.Size = new Size(347, 104);
            tblNut.TabIndex = 3;
            //
            // btnThanhToan
            //
            btnThanhToan.BackColor = Color.FromArgb(37, 99, 235);
            btnThanhToan.Cursor = Cursors.Hand;
            btnThanhToan.Dock = DockStyle.Fill;
            btnThanhToan.FlatAppearance.BorderSize = 0;
            btnThanhToan.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnThanhToan.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(10, 10);
            btnThanhToan.Margin = new Padding(10);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(153, 84);
            btnThanhToan.TabIndex = 0;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            //
            // btnInHoaDon
            //
            btnInHoaDon.BackColor = Color.White;
            btnInHoaDon.Cursor = Cursors.Hand;
            btnInHoaDon.Dock = DockStyle.Fill;
            btnInHoaDon.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
            btnInHoaDon.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 232, 240);
            btnInHoaDon.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 245, 249);
            btnInHoaDon.FlatStyle = FlatStyle.Flat;
            btnInHoaDon.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInHoaDon.ForeColor = Color.FromArgb(30, 41, 59);
            btnInHoaDon.Location = new Point(183, 10);
            btnInHoaDon.Margin = new Padding(10);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(154, 84);
            btnInHoaDon.TabIndex = 1;
            btnInHoaDon.Text = "🖨  In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = false;
            btnInHoaDon.Click += btnInHoaDon_Click;
            //
            // ucDichVu
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(tblMain);
            Name = "ucDichVu";
            Size = new Size(1196, 729);
            Load += ucDichVu_Load;
            tblMain.ResumeLayout(false);
            tblTrai.ResumeLayout(false);
            tblLoc.ResumeLayout(false);
            tblLoc.PerformLayout();
            tblPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhieu).EndInit();
            tblNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblMain;
        private TableLayoutPanel tblTrai;
        private Label lblTieuDeTrai;
        private TableLayoutPanel tblLoc;
        private TextBox txtTimKiem;
        private ComboBox cboLoaiDV;
        private FlowLayoutPanel fplDichVu;
        private TableLayoutPanel tblPhai;
        private Label lblTieuDePhai;
        private ComboBox cboSanDangDa;
        private DataGridView dgvPhieu;
        private DataGridViewTextBoxColumn colMaDV;
        private DataGridViewTextBoxColumn colTenDV;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private DataGridViewButtonColumn colXoa;
        private TableLayoutPanel tblNut;
        private Button btnThanhToan;
        private Button btnInHoaDon;
    }
}
