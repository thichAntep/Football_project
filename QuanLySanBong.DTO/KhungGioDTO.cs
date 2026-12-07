using System;

namespace QuanLySanBong.DTO
{
    public class KhungGioDTO
    {
        public int MaKhungGio { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }

        public string TenKhungGio => GioBatDau.ToString(@"hh\:mm") + " - " + GioKetThuc.ToString(@"hh\:mm");
        public override string ToString() => TenKhungGio;
    }
}
