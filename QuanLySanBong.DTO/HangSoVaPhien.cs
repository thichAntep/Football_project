using System;

namespace QuanLySanBong.DTO
{
    /// <summary>
    /// CÁC GIÁ TRỊ CHỮ LƯU TRONG DB. Phải KHỚP với dữ liệu thật trong bảng.
    /// Luôn dùng các hằng này thay vì gõ chuỗi trực tiếp trong code / SQL.
    /// </summary>
    public static class HangSo
    {
        // SanBong.TrangThai
        public const string SAN_TRONG = "Trống";
        public const string SAN_DANG_SU_DUNG = "Đang sử dụng";
        public const string SAN_BAO_TRI = "Bảo trì";

        // PHIEUDATSAN.TrangThai
        public const string PHIEU_DA_DAT = "Đã đặt";
        public const string PHIEU_DA_HUY = "Đã hủy";
        public const string PHIEU_HOAN_THANH = "Hoàn thành";

        // HoaDon.TrangThai
        public const string HD_CHUA_THANH_TOAN = "Chưa thanh toán";
        public const string HD_DA_THANH_TOAN = "Đã thanh toán";

        // TaiKhoan.VaiTro
        public const string VAI_TRO_ADMIN = "Admin";
        public const string VAI_TRO_NHAN_VIEN = "NhanVien";
    }

    /// <summary>Tài khoản đang đăng nhập. Gán trong FormDangNhap sau khi đăng nhập thành công.</summary>
    public static class PhienDangNhap
    {
        public static int MaTK { get; set; }
        public static string HoTen { get; set; } = "";
        public static string VaiTro { get; set; } = "";

        public static bool LaAdmin =>
            string.Equals(VaiTro, HangSo.VAI_TRO_ADMIN, StringComparison.OrdinalIgnoreCase);

        public static void DangXuat()
        {
            MaTK = 0;
            HoTen = "";
            VaiTro = "";
        }
    }
}
