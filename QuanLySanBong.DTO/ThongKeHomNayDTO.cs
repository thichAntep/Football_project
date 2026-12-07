namespace QuanLySanBong.DTO
{
    /// <summary>Số liệu cho các thẻ trên Trang Chủ.</summary>
    public class ThongKeHomNayDTO
    {
        public int LuotDatHomNay { get; set; }      // phiếu đặt hôm nay (trừ phiếu hủy)
        public int LuotSapToi { get; set; }         // phiếu "Đã đặt" hôm nay chưa tới giờ đá
        public int SanTrongLucNay { get; set; }     // sân không bảo trì, không có người đá lúc này
        public int TongSoSan { get; set; }
        public decimal DoanhThuHomNay { get; set; } // tổng hóa đơn đã thanh toán hôm nay
    }
}
