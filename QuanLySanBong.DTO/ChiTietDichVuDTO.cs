using System;

namespace QuanLySanBong.DTO
{
    public class ChiTietDichVuDTO
    {
        public int MaHD { get; set; }
        public int MaDV { get; set; }
        public string TenDV { get; set; } = "";
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien => SoLuong * DonGia;
    }

    /// <summary>Một sân trong ComboBox của màn Dịch Vụ.</summary>
    public class SanDangDaDTO
    {
        public int MaSan { get; set; }
        public string TenSan { get; set; } = "";
        public int? MaHD { get; set; }   // hóa đơn chưa thanh toán đang mở (null = chưa có)

        public string TenHienThi => MaHD.HasValue ? $"{TenSan}  •  HĐ #{MaHD} đang mở" : TenSan;
        public override string ToString() => TenHienThi;
    }
}
