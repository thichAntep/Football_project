using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QuanLySanBong.DTO;

namespace QuanLySanBong.GUI
{
    // Bố cục / màu / kiểu nút nằm trong Form_Main.Designer.cs (kéo thả được).
    // File này chỉ chứa logic: điều hướng màn hình, tô nút đang chọn, đăng xuất.
    public partial class Form_Main : Form
    {
        // Mỗi nút menu -> cách tạo màn hình. Màn hình chỉ được tạo khi mở lần đầu rồi giữ lại dùng tiếp.
        private readonly Dictionary<Button, Func<UserControl>> cachTao;
        private readonly Dictionary<Button, UserControl> daTao = new Dictionary<Button, UserControl>();
        private Button? nutDangChon;

        /// <summary>true nếu form đóng do bấm Đăng xuất (FormDangNhap sẽ hiện lại).</summary>
        public bool DaDangXuat { get; private set; }

        public Form_Main()
        {
            InitializeComponent();

            cachTao = new Dictionary<Button, Func<UserControl>>
            {
                [btnTrangChu] = () => new ucTrangChu(),
                [btnDatSan] = () => new ucDatSan(),
                [btnDichVu] = () => new ucDichVu(),
                [btnHoaDon] = () => new ucHoaDon(),
                [btnBaoCao] = () => new ucBaoCao(),
                [btnKhachHang] = () => new ucKhachHang()
            };

            // Thông tin phụ thuộc người đăng nhập (không đặt được trong Designer)
            Text = "Quản Lý Sân Bóng  —  " + PhienDangNhap.HoTen;
            lblNguoiDung.Text = "👤  " + PhienDangNhap.HoTen + "\n" + (PhienDangNhap.LaAdmin ? "Quản trị viên" : "Nhân viên");
            btnThemSan.Visible = PhienDangNhap.LaAdmin;      // chỉ Admin được thêm / xóa sân

            FormClosed += (s, e) => { foreach (var uc in daTao.Values) uc.Dispose(); };
        }

        private void Form_Main_Load(object? sender, EventArgs e)
        {
            MoManHinh(btnTrangChu);
        }

        // ================== ĐIỀU HƯỚNG ==================

        private void MoManHinh(Button nut)
        {
            if (!daTao.TryGetValue(nut, out UserControl? manHinh))
            {
                manHinh = cachTao[nut]();
                manHinh.Dock = DockStyle.Fill;
                daTao[nut] = manHinh;
            }

            pnlContent.SuspendLayout();
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(manHinh);
            pnlContent.ResumeLayout();

            // Tô nút đang chọn (màu nền khác với các nút còn lại)
            if (nutDangChon != null)
            {
                nutDangChon.BackColor = BangMau.Sidebar;
                nutDangChon.ForeColor = Color.FromArgb(226, 232, 240);
                nutDangChon.FlatAppearance.MouseOverBackColor = BangMau.SidebarHover;
            }
            nut.BackColor = BangMau.Chinh;
            nut.ForeColor = Color.White;
            nut.FlatAppearance.MouseOverBackColor = BangMau.Chinh;
            nutDangChon = nut;
        }

        private void btnTrangChu_Click(object? sender, EventArgs e) => MoManHinh(btnTrangChu);
        private void btnDatSan_Click(object? sender, EventArgs e) => MoManHinh(btnDatSan);
        private void btnDichVu_Click(object? sender, EventArgs e) => MoManHinh(btnDichVu);
        private void btnHoaDon_Click(object? sender, EventArgs e) => MoManHinh(btnHoaDon);
        private void btnBaoCao_Click(object? sender, EventArgs e) => MoManHinh(btnBaoCao);
        private void btnKhachHang_Click(object? sender, EventArgs e) => MoManHinh(btnKhachHang);

        private void btnThemSan_Click(object? sender, EventArgs e)
        {
            using (FormThemSan f = new FormThemSan())
                f.ShowDialog(this);

            // Danh sách sân có thể đã đổi: bỏ các màn hình đã tạo để lần mở sau tải lại dữ liệu mới
            Button? dangMo = nutDangChon;
            pnlContent.Controls.Clear();
            foreach (var uc in daTao.Values) uc.Dispose();
            daTao.Clear();
            MoManHinh(dangMo ?? btnTrangChu);
        }

        private void btnDangXuat_Click(object? sender, EventArgs e)
        {
            if (!ThongBao.XacNhan("Bạn muốn đăng xuất?", "Đăng xuất")) return;
            DaDangXuat = true;
            PhienDangNhap.DangXuat();
            Close();
        }
    }
}
