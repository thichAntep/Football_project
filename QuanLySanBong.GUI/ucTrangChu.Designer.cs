namespace QuanLySanBong.GUI
{
    partial class ucTrangChu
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
            pnlHeader = new Panel();
            tlpThe = new TableLayoutPanel();
            pnlTheSanDaDat = new Panel();
            lblSanDaDatPhu = new Label();
            lblSanDaDat = new Label();
            lblSanDaDatTieuDe = new Label();
            vachSanDaDat = new Panel();
            pnlTheDoanhThu = new Panel();
            lblDoanhThuPhu = new Label();
            lblDoanhThu = new Label();
            lblDoanhThuTieuDe = new Label();
            vachDoanhThu = new Panel();
            pnlTheKhachMoi = new Panel();
            lblKhachMoiPhu = new Label();
            lblKhachMoi = new Label();
            lblKhachMoiTieuDe = new Label();
            vachKhachMoi = new Panel();
            pnlTheSanTrong = new Panel();
            lblSanTrongPhu = new Label();
            lblSanTrong = new Label();
            lblSanTrongTieuDe = new Label();
            vachSanTrong = new Panel();
            pnlLich = new Panel();
            dgvLich = new DataGridView();
            pnlThanhCongCu = new Panel();
            flpTrai = new FlowLayoutPanel();
            lblTieuDeLich = new Label();
            dtpNgay = new DateTimePicker();
            pnlMauTrong = new Panel();
            lblMauTrong = new Label();
            pnlMauDaDat = new Panel();
            lblMauDaDat = new Label();
            pnlMauDangDa = new Panel();
            lblMauDangDa = new Label();
            pnlMauDaQua = new Panel();
            lblMauDaQua = new Label();
            pnlMauBaoTri = new Panel();
            lblMauBaoTri = new Label();
            btnThemSan = new Button();
            pnlHeader.SuspendLayout();
            tlpThe.SuspendLayout();
            pnlTheSanDaDat.SuspendLayout();
            pnlTheDoanhThu.SuspendLayout();
            pnlTheKhachMoi.SuspendLayout();
            pnlTheSanTrong.SuspendLayout();
            pnlLich.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLich).BeginInit();
            pnlThanhCongCu.SuspendLayout();
            flpTrai.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.FromArgb(243, 246, 250);
            pnlHeader.Controls.Add(tlpThe);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(22, 22, 22, 0);
            pnlHeader.Size = new Size(1602, 280);
            pnlHeader.TabIndex = 0;
            //
            // tlpThe
            //
            tlpThe.ColumnCount = 4;
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpThe.Controls.Add(pnlTheSanDaDat, 0, 0);
            tlpThe.Controls.Add(pnlTheDoanhThu, 1, 0);
            tlpThe.Controls.Add(pnlTheKhachMoi, 2, 0);
            tlpThe.Controls.Add(pnlTheSanTrong, 3, 0);
            tlpThe.Dock = DockStyle.Fill;
            tlpThe.Location = new Point(22, 22);
            tlpThe.Name = "tlpThe";
            tlpThe.RowCount = 1;
            tlpThe.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpThe.Size = new Size(1558, 258);
            tlpThe.TabIndex = 0;
            //
            // pnlTheSanDaDat
            //
            pnlTheSanDaDat.BackColor = Color.White;
            pnlTheSanDaDat.BorderStyle = BorderStyle.FixedSingle;
            pnlTheSanDaDat.Controls.Add(lblSanDaDatPhu);
            pnlTheSanDaDat.Controls.Add(lblSanDaDat);
            pnlTheSanDaDat.Controls.Add(lblSanDaDatTieuDe);
            pnlTheSanDaDat.Controls.Add(vachSanDaDat);
            pnlTheSanDaDat.Dock = DockStyle.Fill;
            pnlTheSanDaDat.Location = new Point(22, 22);
            pnlTheSanDaDat.Margin = new Padding(22);
            pnlTheSanDaDat.Name = "pnlTheSanDaDat";
            pnlTheSanDaDat.Size = new Size(346, 214);
            pnlTheSanDaDat.TabIndex = 0;
            //
            // lblSanDaDatPhu
            //
            lblSanDaDatPhu.Dock = DockStyle.Fill;
            lblSanDaDatPhu.Font = new Font("Segoe UI", 9F);
            lblSanDaDatPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblSanDaDatPhu.Location = new Point(11, 144);
            lblSanDaDatPhu.Name = "lblSanDaDatPhu";
            lblSanDaDatPhu.Padding = new Padding(34, 0, 0, 0);
            lblSanDaDatPhu.Size = new Size(333, 68);
            lblSanDaDatPhu.TabIndex = 3;
            lblSanDaDatPhu.Text = "phiếu đặt (không tính phiếu hủy)";
            //
            // lblSanDaDat
            //
            lblSanDaDat.Dock = DockStyle.Top;
            lblSanDaDat.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblSanDaDat.ForeColor = Color.FromArgb(30, 41, 59);
            lblSanDaDat.Location = new Point(11, 60);
            lblSanDaDat.Name = "lblSanDaDat";
            lblSanDaDat.Padding = new Padding(34, 0, 0, 0);
            lblSanDaDat.Size = new Size(333, 84);
            lblSanDaDat.TabIndex = 2;
            lblSanDaDat.Text = "—";
            lblSanDaDat.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSanDaDatTieuDe
            //
            lblSanDaDatTieuDe.Dock = DockStyle.Top;
            lblSanDaDatTieuDe.Font = new Font("Segoe UI", 10F);
            lblSanDaDatTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblSanDaDatTieuDe.Location = new Point(11, 0);
            lblSanDaDatTieuDe.Name = "lblSanDaDatTieuDe";
            lblSanDaDatTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblSanDaDatTieuDe.Size = new Size(333, 60);
            lblSanDaDatTieuDe.TabIndex = 1;
            lblSanDaDatTieuDe.Text = "LƯỢT ĐẶT HÔM NAY";
            lblSanDaDatTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachSanDaDat
            //
            vachSanDaDat.BackColor = Color.FromArgb(37, 99, 235);
            vachSanDaDat.Dock = DockStyle.Left;
            vachSanDaDat.Location = new Point(0, 0);
            vachSanDaDat.Name = "vachSanDaDat";
            vachSanDaDat.Size = new Size(11, 212);
            vachSanDaDat.TabIndex = 0;
            //
            // pnlTheDoanhThu
            //
            pnlTheDoanhThu.BackColor = Color.White;
            pnlTheDoanhThu.BorderStyle = BorderStyle.FixedSingle;
            pnlTheDoanhThu.Controls.Add(lblDoanhThuPhu);
            pnlTheDoanhThu.Controls.Add(lblDoanhThu);
            pnlTheDoanhThu.Controls.Add(lblDoanhThuTieuDe);
            pnlTheDoanhThu.Controls.Add(vachDoanhThu);
            pnlTheDoanhThu.Dock = DockStyle.Fill;
            pnlTheDoanhThu.Location = new Point(411, 22);
            pnlTheDoanhThu.Margin = new Padding(22);
            pnlTheDoanhThu.Name = "pnlTheDoanhThu";
            pnlTheDoanhThu.Size = new Size(346, 214);
            pnlTheDoanhThu.TabIndex = 1;
            //
            // lblDoanhThuPhu
            //
            lblDoanhThuPhu.Dock = DockStyle.Fill;
            lblDoanhThuPhu.Font = new Font("Segoe UI", 9F);
            lblDoanhThuPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblDoanhThuPhu.Location = new Point(11, 144);
            lblDoanhThuPhu.Name = "lblDoanhThuPhu";
            lblDoanhThuPhu.Padding = new Padding(34, 0, 0, 0);
            lblDoanhThuPhu.Size = new Size(333, 68);
            lblDoanhThuPhu.TabIndex = 3;
            lblDoanhThuPhu.Text = "hóa đơn đã thanh toán";
            //
            // lblDoanhThu
            //
            lblDoanhThu.Dock = DockStyle.Top;
            lblDoanhThu.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblDoanhThu.ForeColor = Color.FromArgb(30, 41, 59);
            lblDoanhThu.Location = new Point(11, 60);
            lblDoanhThu.Name = "lblDoanhThu";
            lblDoanhThu.Padding = new Padding(34, 0, 0, 0);
            lblDoanhThu.Size = new Size(333, 84);
            lblDoanhThu.TabIndex = 2;
            lblDoanhThu.Text = "—";
            lblDoanhThu.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblDoanhThuTieuDe
            //
            lblDoanhThuTieuDe.Dock = DockStyle.Top;
            lblDoanhThuTieuDe.Font = new Font("Segoe UI", 10F);
            lblDoanhThuTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblDoanhThuTieuDe.Location = new Point(11, 0);
            lblDoanhThuTieuDe.Name = "lblDoanhThuTieuDe";
            lblDoanhThuTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblDoanhThuTieuDe.Size = new Size(333, 60);
            lblDoanhThuTieuDe.TabIndex = 1;
            lblDoanhThuTieuDe.Text = "DOANH THU HÔM NAY";
            lblDoanhThuTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachDoanhThu
            //
            vachDoanhThu.BackColor = Color.FromArgb(22, 163, 74);
            vachDoanhThu.Dock = DockStyle.Left;
            vachDoanhThu.Location = new Point(0, 0);
            vachDoanhThu.Name = "vachDoanhThu";
            vachDoanhThu.Size = new Size(11, 212);
            vachDoanhThu.TabIndex = 0;
            //
            // pnlTheKhachMoi
            //
            pnlTheKhachMoi.BackColor = Color.White;
            pnlTheKhachMoi.BorderStyle = BorderStyle.FixedSingle;
            pnlTheKhachMoi.Controls.Add(lblKhachMoiPhu);
            pnlTheKhachMoi.Controls.Add(lblKhachMoi);
            pnlTheKhachMoi.Controls.Add(lblKhachMoiTieuDe);
            pnlTheKhachMoi.Controls.Add(vachKhachMoi);
            pnlTheKhachMoi.Dock = DockStyle.Fill;
            pnlTheKhachMoi.Location = new Point(800, 22);
            pnlTheKhachMoi.Margin = new Padding(22);
            pnlTheKhachMoi.Name = "pnlTheKhachMoi";
            pnlTheKhachMoi.Size = new Size(346, 214);
            pnlTheKhachMoi.TabIndex = 2;
            //
            // lblKhachMoiPhu
            //
            lblKhachMoiPhu.Dock = DockStyle.Fill;
            lblKhachMoiPhu.Font = new Font("Segoe UI", 9F);
            lblKhachMoiPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblKhachMoiPhu.Location = new Point(11, 144);
            lblKhachMoiPhu.Name = "lblKhachMoiPhu";
            lblKhachMoiPhu.Padding = new Padding(34, 0, 0, 0);
            lblKhachMoiPhu.Size = new Size(333, 68);
            lblKhachMoiPhu.TabIndex = 3;
            lblKhachMoiPhu.Text = "phiếu chưa tới giờ đá";
            //
            // lblKhachMoi
            //
            lblKhachMoi.Dock = DockStyle.Top;
            lblKhachMoi.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblKhachMoi.ForeColor = Color.FromArgb(30, 41, 59);
            lblKhachMoi.Location = new Point(11, 60);
            lblKhachMoi.Name = "lblKhachMoi";
            lblKhachMoi.Padding = new Padding(34, 0, 0, 0);
            lblKhachMoi.Size = new Size(333, 84);
            lblKhachMoi.TabIndex = 2;
            lblKhachMoi.Text = "—";
            lblKhachMoi.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblKhachMoiTieuDe
            //
            lblKhachMoiTieuDe.Dock = DockStyle.Top;
            lblKhachMoiTieuDe.Font = new Font("Segoe UI", 10F);
            lblKhachMoiTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblKhachMoiTieuDe.Location = new Point(11, 0);
            lblKhachMoiTieuDe.Name = "lblKhachMoiTieuDe";
            lblKhachMoiTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblKhachMoiTieuDe.Size = new Size(333, 60);
            lblKhachMoiTieuDe.TabIndex = 1;
            lblKhachMoiTieuDe.Text = "LƯỢT SẮP TỚI HÔM NAY";
            lblKhachMoiTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachKhachMoi
            //
            vachKhachMoi.BackColor = Color.FromArgb(217, 119, 6);
            vachKhachMoi.Dock = DockStyle.Left;
            vachKhachMoi.Location = new Point(0, 0);
            vachKhachMoi.Name = "vachKhachMoi";
            vachKhachMoi.Size = new Size(11, 212);
            vachKhachMoi.TabIndex = 0;
            //
            // pnlTheSanTrong
            //
            pnlTheSanTrong.BackColor = Color.White;
            pnlTheSanTrong.BorderStyle = BorderStyle.FixedSingle;
            pnlTheSanTrong.Controls.Add(lblSanTrongPhu);
            pnlTheSanTrong.Controls.Add(lblSanTrong);
            pnlTheSanTrong.Controls.Add(lblSanTrongTieuDe);
            pnlTheSanTrong.Controls.Add(vachSanTrong);
            pnlTheSanTrong.Dock = DockStyle.Fill;
            pnlTheSanTrong.Location = new Point(1189, 22);
            pnlTheSanTrong.Margin = new Padding(22);
            pnlTheSanTrong.Name = "pnlTheSanTrong";
            pnlTheSanTrong.Size = new Size(347, 214);
            pnlTheSanTrong.TabIndex = 3;
            //
            // lblSanTrongPhu
            //
            lblSanTrongPhu.Dock = DockStyle.Fill;
            lblSanTrongPhu.Font = new Font("Segoe UI", 9F);
            lblSanTrongPhu.ForeColor = Color.FromArgb(100, 116, 139);
            lblSanTrongPhu.Location = new Point(11, 144);
            lblSanTrongPhu.Name = "lblSanTrongPhu";
            lblSanTrongPhu.Padding = new Padding(34, 0, 0, 0);
            lblSanTrongPhu.Size = new Size(334, 68);
            lblSanTrongPhu.TabIndex = 3;
            lblSanTrongPhu.Text = "sân sẵn sàng nhận khách";
            //
            // lblSanTrong
            //
            lblSanTrong.Dock = DockStyle.Top;
            lblSanTrong.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold);
            lblSanTrong.ForeColor = Color.FromArgb(30, 41, 59);
            lblSanTrong.Location = new Point(11, 60);
            lblSanTrong.Name = "lblSanTrong";
            lblSanTrong.Padding = new Padding(34, 0, 0, 0);
            lblSanTrong.Size = new Size(334, 84);
            lblSanTrong.TabIndex = 2;
            lblSanTrong.Text = "—";
            lblSanTrong.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblSanTrongTieuDe
            //
            lblSanTrongTieuDe.Dock = DockStyle.Top;
            lblSanTrongTieuDe.Font = new Font("Segoe UI", 10F);
            lblSanTrongTieuDe.ForeColor = Color.FromArgb(100, 116, 139);
            lblSanTrongTieuDe.Location = new Point(11, 0);
            lblSanTrongTieuDe.Name = "lblSanTrongTieuDe";
            lblSanTrongTieuDe.Padding = new Padding(34, 0, 0, 0);
            lblSanTrongTieuDe.Size = new Size(334, 60);
            lblSanTrongTieuDe.TabIndex = 1;
            lblSanTrongTieuDe.Text = "SÂN TRỐNG LÚC NÀY";
            lblSanTrongTieuDe.TextAlign = ContentAlignment.BottomLeft;
            //
            // vachSanTrong
            //
            vachSanTrong.BackColor = Color.FromArgb(14, 165, 233);
            vachSanTrong.Dock = DockStyle.Left;
            vachSanTrong.Location = new Point(0, 0);
            vachSanTrong.Name = "vachSanTrong";
            vachSanTrong.Size = new Size(11, 212);
            vachSanTrong.TabIndex = 0;
            //
            // pnlLich
            //
            pnlLich.Controls.Add(dgvLich);
            pnlLich.Controls.Add(pnlThanhCongCu);
            pnlLich.Dock = DockStyle.Fill;
            pnlLich.Location = new Point(0, 280);
            pnlLich.Name = "pnlLich";
            pnlLich.Padding = new Padding(43, 13, 43, 34);
            pnlLich.Size = new Size(1602, 440);
            pnlLich.TabIndex = 1;
            //
            // dgvLich
            //
            dgvLich.AllowUserToAddRows = false;
            dgvLich.AllowUserToDeleteRows = false;
            dgvLich.AllowUserToResizeRows = false;
            dgvLich.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
            dgvLich.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvLich.BackgroundColor = Color.White;
            dgvLich.BorderStyle = BorderStyle.None;
            dgvLich.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            dgvLich.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(241, 245, 249);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvLich.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvLich.ColumnHeadersHeight = 86;
            dgvLich.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.Padding = new Padding(13, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvLich.DefaultCellStyle = dataGridViewCellStyle3;
            dgvLich.Dock = DockStyle.Fill;
            dgvLich.EnableHeadersVisualStyles = false;
            dgvLich.GridColor = Color.FromArgb(226, 232, 240);
            dgvLich.Location = new Point(43, 127);
            dgvLich.Name = "dgvLich";
            dgvLich.ReadOnly = true;
            dgvLich.RowHeadersVisible = false;
            dgvLich.RowHeadersWidth = 82;
            dgvLich.RowTemplate.Height = 138;
            dgvLich.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvLich.Size = new Size(1516, 279);
            dgvLich.TabIndex = 1;
            //
            // pnlThanhCongCu
            //
            pnlThanhCongCu.Controls.Add(flpTrai);
            pnlThanhCongCu.Controls.Add(btnThemSan);
            pnlThanhCongCu.Dock = DockStyle.Top;
            pnlThanhCongCu.Location = new Point(43, 13);
            pnlThanhCongCu.Name = "pnlThanhCongCu";
            pnlThanhCongCu.Size = new Size(1516, 114);
            pnlThanhCongCu.TabIndex = 0;
            //
            // flpTrai
            //
            flpTrai.Controls.Add(lblTieuDeLich);
            flpTrai.Controls.Add(dtpNgay);
            flpTrai.Controls.Add(pnlMauTrong);
            flpTrai.Controls.Add(lblMauTrong);
            flpTrai.Controls.Add(pnlMauDaDat);
            flpTrai.Controls.Add(lblMauDaDat);
            flpTrai.Controls.Add(pnlMauDangDa);
            flpTrai.Controls.Add(lblMauDangDa);
            flpTrai.Controls.Add(pnlMauDaQua);
            flpTrai.Controls.Add(lblMauDaQua);
            flpTrai.Controls.Add(pnlMauBaoTri);
            flpTrai.Controls.Add(lblMauBaoTri);
            flpTrai.Dock = DockStyle.Fill;
            flpTrai.Location = new Point(0, 0);
            flpTrai.Name = "flpTrai";
            flpTrai.Size = new Size(1194, 114);
            flpTrai.TabIndex = 0;
            flpTrai.WrapContents = false;
            //
            // lblTieuDeLich
            //
            lblTieuDeLich.AutoSize = true;
            lblTieuDeLich.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold);
            lblTieuDeLich.ForeColor = Color.FromArgb(30, 41, 59);
            lblTieuDeLich.Location = new Point(3, 22);
            lblTieuDeLich.Margin = new Padding(3, 22, 26, 0);
            lblTieuDeLich.Name = "lblTieuDeLich";
            lblTieuDeLich.Size = new Size(140, 47);
            lblTieuDeLich.TabIndex = 0;
            lblTieuDeLich.Text = "Lịch sân";
            //
            // dtpNgay
            //
            dtpNgay.CustomFormat = "dddd, dd/MM/yyyy";
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.Location = new Point(172, 26);
            dtpNgay.Margin = new Padding(0, 26, 26, 0);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(495, 39);
            dtpNgay.TabIndex = 1;
            //
            // pnlMauTrong
            //
            pnlMauTrong.BackColor = Color.FromArgb(220, 252, 231);
            pnlMauTrong.BorderStyle = BorderStyle.FixedSingle;
            pnlMauTrong.Location = new Point(721, 29);
            pnlMauTrong.Margin = new Padding(26, 26, 9, 0);
            pnlMauTrong.Name = "pnlMauTrong";
            pnlMauTrong.Size = new Size(30, 30);
            pnlMauTrong.TabIndex = 2;
            //
            // lblMauTrong
            //
            lblMauTrong.AutoSize = true;
            lblMauTrong.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauTrong.Location = new Point(760, 17);
            lblMauTrong.Margin = new Padding(0, 17, 9, 0);
            lblMauTrong.Name = "lblMauTrong";
            lblMauTrong.Size = new Size(77, 32);
            lblMauTrong.TabIndex = 3;
            lblMauTrong.Text = "Trống";
            //
            // pnlMauDaDat
            //
            pnlMauDaDat.BackColor = Color.FromArgb(254, 243, 199);
            pnlMauDaDat.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDaDat.Location = new Point(872, 29);
            pnlMauDaDat.Margin = new Padding(26, 26, 9, 0);
            pnlMauDaDat.Name = "pnlMauDaDat";
            pnlMauDaDat.Size = new Size(30, 30);
            pnlMauDaDat.TabIndex = 4;
            //
            // lblMauDaDat
            //
            lblMauDaDat.AutoSize = true;
            lblMauDaDat.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauDaDat.Location = new Point(911, 17);
            lblMauDaDat.Margin = new Padding(0, 17, 9, 0);
            lblMauDaDat.Name = "lblMauDaDat";
            lblMauDaDat.Size = new Size(94, 32);
            lblMauDaDat.TabIndex = 5;
            lblMauDaDat.Text = "Đã đặt";
            //
            // pnlMauDangDa
            //
            pnlMauDangDa.BackColor = Color.FromArgb(59, 130, 246);
            pnlMauDangDa.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDangDa.Location = new Point(1040, 29);
            pnlMauDangDa.Margin = new Padding(26, 26, 9, 0);
            pnlMauDangDa.Name = "pnlMauDangDa";
            pnlMauDangDa.Size = new Size(30, 30);
            pnlMauDangDa.TabIndex = 6;
            //
            // lblMauDangDa
            //
            lblMauDangDa.AutoSize = true;
            lblMauDangDa.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauDangDa.Location = new Point(1079, 17);
            lblMauDangDa.Margin = new Padding(0, 17, 9, 0);
            lblMauDangDa.Name = "lblMauDangDa";
            lblMauDangDa.Size = new Size(165, 32);
            lblMauDangDa.TabIndex = 7;
            lblMauDangDa.Text = "Đang sử dụng";
            //
            // pnlMauDaQua
            //
            pnlMauDaQua.BackColor = Color.FromArgb(241, 245, 249);
            pnlMauDaQua.BorderStyle = BorderStyle.FixedSingle;
            pnlMauDaQua.Location = new Point(1278, 29);
            pnlMauDaQua.Margin = new Padding(26, 26, 9, 0);
            pnlMauDaQua.Name = "pnlMauDaQua";
            pnlMauDaQua.Size = new Size(30, 30);
            pnlMauDaQua.TabIndex = 8;
            //
            // lblMauDaQua
            //
            lblMauDaQua.AutoSize = true;
            lblMauDaQua.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauDaQua.Location = new Point(1317, 17);
            lblMauDaQua.Margin = new Padding(0, 17, 9, 0);
            lblMauDaQua.Name = "lblMauDaQua";
            lblMauDaQua.Size = new Size(96, 32);
            lblMauDaQua.TabIndex = 9;
            lblMauDaQua.Text = "Đã qua";
            //
            // pnlMauBaoTri
            //
            pnlMauBaoTri.BackColor = Color.FromArgb(203, 213, 225);
            pnlMauBaoTri.BorderStyle = BorderStyle.FixedSingle;
            pnlMauBaoTri.Location = new Point(1448, 29);
            pnlMauBaoTri.Margin = new Padding(26, 26, 9, 0);
            pnlMauBaoTri.Name = "pnlMauBaoTri";
            pnlMauBaoTri.Size = new Size(30, 30);
            pnlMauBaoTri.TabIndex = 10;
            //
            // lblMauBaoTri
            //
            lblMauBaoTri.AutoSize = true;
            lblMauBaoTri.ForeColor = Color.FromArgb(100, 116, 139);
            lblMauBaoTri.Location = new Point(1487, 17);
            lblMauBaoTri.Margin = new Padding(0, 17, 9, 0);
            lblMauBaoTri.Name = "lblMauBaoTri";
            lblMauBaoTri.Size = new Size(85, 32);
            lblMauBaoTri.TabIndex = 11;
            lblMauBaoTri.Text = "Bảo trì";
            //
            // btnThemSan
            //
            btnThemSan.BackColor = Color.FromArgb(37, 99, 235);
            btnThemSan.Cursor = Cursors.Hand;
            btnThemSan.Dock = DockStyle.Right;
            btnThemSan.FlatAppearance.BorderSize = 0;
            btnThemSan.FlatAppearance.MouseDownBackColor = Color.FromArgb(29, 78, 216);
            btnThemSan.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
            btnThemSan.FlatStyle = FlatStyle.Flat;
            btnThemSan.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThemSan.ForeColor = Color.White;
            btnThemSan.Location = new Point(1194, 0);
            btnThemSan.Name = "btnThemSan";
            btnThemSan.Size = new Size(322, 114);
            btnThemSan.TabIndex = 1;
            btnThemSan.Text = "⚙  Quản lý sân";
            btnThemSan.UseVisualStyleBackColor = false;
            btnThemSan.Click += btnThemSan_Click;
            //
            // ucTrangChu
            //
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 250);
            Controls.Add(pnlLich);
            Controls.Add(pnlHeader);
            Name = "ucTrangChu";
            Size = new Size(1602, 720);
            pnlHeader.ResumeLayout(false);
            tlpThe.ResumeLayout(false);
            pnlTheSanDaDat.ResumeLayout(false);
            pnlTheDoanhThu.ResumeLayout(false);
            pnlTheKhachMoi.ResumeLayout(false);
            pnlTheSanTrong.ResumeLayout(false);
            pnlLich.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLich).EndInit();
            pnlThanhCongCu.ResumeLayout(false);
            flpTrai.ResumeLayout(false);
            flpTrai.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private TableLayoutPanel tlpThe;
        private Panel pnlTheSanDaDat;
        private Label lblSanDaDatPhu;
        private Label lblSanDaDat;
        private Label lblSanDaDatTieuDe;
        private Panel vachSanDaDat;
        private Panel pnlTheDoanhThu;
        private Label lblDoanhThuPhu;
        private Label lblDoanhThu;
        private Label lblDoanhThuTieuDe;
        private Panel vachDoanhThu;
        private Panel pnlTheKhachMoi;
        private Label lblKhachMoiPhu;
        private Label lblKhachMoi;
        private Label lblKhachMoiTieuDe;
        private Panel vachKhachMoi;
        private Panel pnlTheSanTrong;
        private Label lblSanTrongPhu;
        private Label lblSanTrong;
        private Label lblSanTrongTieuDe;
        private Panel vachSanTrong;
        private Panel pnlLich;
        private DataGridView dgvLich;
        private Panel pnlThanhCongCu;
        private FlowLayoutPanel flpTrai;
        private Label lblTieuDeLich;
        private DateTimePicker dtpNgay;
        private Panel pnlMauTrong;
        private Label lblMauTrong;
        private Panel pnlMauDaDat;
        private Label lblMauDaDat;
        private Panel pnlMauDangDa;
        private Label lblMauDangDa;
        private Panel pnlMauDaQua;
        private Label lblMauDaQua;
        private Panel pnlMauBaoTri;
        private Label lblMauBaoTri;
        private Button btnThemSan;
    }
}
