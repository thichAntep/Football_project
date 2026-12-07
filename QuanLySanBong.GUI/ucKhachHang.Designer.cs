namespace QuanLySanBong.GUI
{
    partial class ucKhachHang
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
            tblMain = new TableLayoutPanel();
            txtTim = new TextBox();
            dgvKhach = new DataGridView();
            colMaKH = new DataGridViewTextBoxColumn();
            colTenKH = new DataGridViewTextBoxColumn();
            colSoDienThoai = new DataGridViewTextBoxColumn();
            pnlNhap = new Panel();
            tblNhap = new TableLayoutPanel();
            lblTieuDe = new Label();
            lblTen = new Label();
            txtTen = new TextBox();
            lblSdt = new Label();
            txtSdt = new TextBox();
            tblNut = new TableLayoutPanel();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            tblMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhach).BeginInit();
            pnlNhap.SuspendLayout();
            tblNhap.SuspendLayout();
            tblNut.SuspendLayout();
            SuspendLayout();
            //
            // tblMain
            //
            tblMain.ColumnCount = 2;
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tblMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tblMain.Controls.Add(txtTim, 0, 0);
            tblMain.Controls.Add(dgvKhach, 0, 1);
            tblMain.Controls.Add(pnlNhap, 1, 1);
            tblMain.Dock = DockStyle.Fill;
            tblMain.Name = "tblMain";
            tblMain.Padding = new Padding(16);
            tblMain.RowCount = 2;
            tblMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tblMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMain.Size = new Size(1191, 777);
            tblMain.TabIndex = 0;
            //
            // txtTim
            //
            txtTim.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTim.Margin = new Padding(6, 3, 6, 3);
            txtTim.Name = "txtTim";
            txtTim.PlaceholderText = "🔍  Tìm theo tên hoặc số điện thoại...";
            txtTim.TabIndex = 0;
            //
            // dgvKhach
            //
            dgvKhach.AllowUserToAddRows = false;
            dgvKhach.AllowUserToDeleteRows = false;
            dgvKhach.AllowUserToResizeRows = false;
            dgvKhach.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhach.BackgroundColor = Color.White;
            dgvKhach.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dgvKhach.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvKhach.ColumnHeadersHeight = 60;
            dgvKhach.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKhach.Columns.AddRange(new DataGridViewColumn[] { colMaKH, colTenKH, colSoDienThoai });
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dgvKhach.DefaultCellStyle = dataGridViewCellStyle2;
            dgvKhach.Dock = DockStyle.Fill;
            dgvKhach.EnableHeadersVisualStyles = false;
            dgvKhach.GridColor = Color.FromArgb(226, 232, 240);
            dgvKhach.MultiSelect = false;
            dgvKhach.Name = "dgvKhach";
            dgvKhach.ReadOnly = true;
            dgvKhach.RowHeadersVisible = false;
            dgvKhach.RowHeadersWidth = 82;
            dgvKhach.RowTemplate.Height = 52;
            dgvKhach.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKhach.TabIndex = 1;
            //
            // colMaKH
            //
            colMaKH.DataPropertyName = "MaKH";
            colMaKH.FillWeight = 50F;
            colMaKH.HeaderText = "Mã KH";
            colMaKH.MinimumWidth = 10;
            colMaKH.Name = "colMaKH";
            colMaKH.ReadOnly = true;
            //
            // colTenKH
            //
            colTenKH.DataPropertyName = "TenKH";
            colTenKH.FillWeight = 160F;
            colTenKH.HeaderText = "Tên khách hàng";
            colTenKH.MinimumWidth = 10;
            colTenKH.Name = "colTenKH";
            colTenKH.ReadOnly = true;
            //
            // colSoDienThoai
            //
            colSoDienThoai.DataPropertyName = "SoDienThoai";
            colSoDienThoai.FillWeight = 110F;
            colSoDienThoai.HeaderText = "Số điện thoại";
            colSoDienThoai.MinimumWidth = 10;
            colSoDienThoai.Name = "colSoDienThoai";
            colSoDienThoai.ReadOnly = true;
            //
            // pnlNhap
            //
            pnlNhap.BackColor = Color.White;
            pnlNhap.Controls.Add(tblNhap);
            pnlNhap.Dock = DockStyle.Fill;
            pnlNhap.Margin = new Padding(16, 3, 3, 3);
            pnlNhap.Name = "pnlNhap";
            pnlNhap.Padding = new Padding(16);
            pnlNhap.TabIndex = 2;
            //
            // tblNhap
            //
            tblNhap.ColumnCount = 1;
            tblNhap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblNhap.Controls.Add(lblTieuDe, 0, 0);
            tblNhap.Controls.Add(lblTen, 0, 1);
            tblNhap.Controls.Add(txtTen, 0, 2);
            tblNhap.Controls.Add(lblSdt, 0, 3);
            tblNhap.Controls.Add(txtSdt, 0, 4);
            tblNhap.Controls.Add(tblNut, 0, 5);
            tblNhap.Dock = DockStyle.Fill;
            tblNhap.Name = "tblNhap";
            tblNhap.RowCount = 7;
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tblNhap.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblNhap.TabIndex = 0;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Thông tin khách hàng";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblTen
            //
            lblTen.Dock = DockStyle.Fill;
            lblTen.ForeColor = Color.FromArgb(100, 116, 139);
            lblTen.Name = "lblTen";
            lblTen.TabIndex = 1;
            lblTen.Text = "Tên khách hàng";
            lblTen.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtTen
            //
            txtTen.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTen.Margin = new Padding(3, 3, 3, 3);
            txtTen.Name = "txtTen";
            txtTen.PlaceholderText = "";
            txtTen.TabIndex = 2;
            //
            // lblSdt
            //
            lblSdt.Dock = DockStyle.Fill;
            lblSdt.ForeColor = Color.FromArgb(100, 116, 139);
            lblSdt.Name = "lblSdt";
            lblSdt.TabIndex = 3;
            lblSdt.Text = "Số điện thoại";
            lblSdt.TextAlign = ContentAlignment.BottomLeft;
            //
            // txtSdt
            //
            txtSdt.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSdt.Margin = new Padding(3, 3, 3, 3);
            txtSdt.Name = "txtSdt";
            txtSdt.PlaceholderText = "9 - 11 chữ số";
            txtSdt.TabIndex = 4;
            //
            // tblNut
            //
            tblNut.ColumnCount = 2;
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblNut.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblNut.Controls.Add(btnThem, 0, 0);
            tblNut.Controls.Add(btnSua, 1, 0);
            tblNut.Controls.Add(btnXoa, 0, 1);
            tblNut.Controls.Add(btnLamMoi, 1, 1);
            tblNut.Dock = DockStyle.Fill;
            tblNut.Margin = new Padding(0, 16, 0, 0);
            tblNut.Name = "tblNut";
            tblNut.RowCount = 2;
            tblNut.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblNut.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblNut.TabIndex = 5;
            //
            // btnThem
            //
            btnThem.BackColor = Color.FromArgb(22, 163, 74);
            btnThem.Cursor = Cursors.Hand;
            btnThem.Dock = DockStyle.Fill;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            btnThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Margin = new Padding(6);
            btnThem.Name = "btnThem";
            btnThem.TabIndex = 0;
            btnThem.Text = "➕  Thêm";
            btnThem.UseVisualStyleBackColor = false;
            //
            // btnSua
            //
            btnSua.BackColor = Color.FromArgb(37, 99, 235);
            btnSua.Cursor = Cursors.Hand;
            btnSua.Dock = DockStyle.Fill;
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Margin = new Padding(6);
            btnSua.Name = "btnSua";
            btnSua.TabIndex = 1;
            btnSua.Text = "✏  Sửa";
            btnSua.UseVisualStyleBackColor = false;
            //
            // btnXoa
            //
            btnXoa.BackColor = Color.FromArgb(220, 38, 38);
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.Dock = DockStyle.Fill;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
            btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Margin = new Padding(6);
            btnXoa.Name = "btnXoa";
            btnXoa.TabIndex = 2;
            btnXoa.Text = "🗑  Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            //
            // btnLamMoi
            //
            btnLamMoi.BackColor = Color.FromArgb(100, 116, 139);
            btnLamMoi.Cursor = Cursors.Hand;
            btnLamMoi.Dock = DockStyle.Fill;
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatAppearance.MouseDownBackColor = Color.FromArgb(71, 85, 105);
            btnLamMoi.FlatAppearance.MouseOverBackColor = Color.FromArgb(71, 85, 105);
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Margin = new Padding(6);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.TabIndex = 3;
            btnLamMoi.Text = "⟳  Làm mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            //
            // ucKhachHang
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(tblMain);
            Name = "ucKhachHang";
            Size = new Size(1191, 777);
            tblMain.ResumeLayout(false);
            tblMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhach).EndInit();
            pnlNhap.ResumeLayout(false);
            tblNhap.ResumeLayout(false);
            tblNhap.PerformLayout();
            tblNut.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tblMain;
        private TextBox txtTim;
        private DataGridView dgvKhach;
        private DataGridViewTextBoxColumn colMaKH;
        private DataGridViewTextBoxColumn colTenKH;
        private DataGridViewTextBoxColumn colSoDienThoai;
        private Panel pnlNhap;
        private TableLayoutPanel tblNhap;
        private Label lblTieuDe;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblSdt;
        private TextBox txtSdt;
        private TableLayoutPanel tblNut;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
    }
}
