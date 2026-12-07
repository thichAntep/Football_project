using System;

namespace QuanLySanBong.DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public int? MaSan { get; set; }
        public int? MaKH { get; set; }
        public int? MaTK { get; set; }
        public DateTime GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public decimal TienSan { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; } = "";

        // Chỉ dùng để hiển thị (không phải cột của bảng HoaDon)
        public string TenSan { get; set; } = "";
        public string TenKH { get; set; } = "";
        public decimal TienCoc { get; set; }              // lấy từ phiếu đặt sân lúc thanh toán
        public int? MaPhieu { get; set; }                 // phiếu đặt sân ứng với hóa đơn (null = khách vãng lai)
        public decimal ConPhaiThu => Math.Max(0, TongTien - TienCoc);
        public double SoGio => ((GioRa ?? DateTime.Now) - GioVao).TotalHours;
    }
}
