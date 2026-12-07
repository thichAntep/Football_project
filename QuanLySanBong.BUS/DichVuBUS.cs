using System.Collections.Generic;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    public class DichVuBUS
    {
        private readonly DichVuDAL dal = new DichVuDAL();
        private readonly HoaDonDAL hoaDonDal = new HoaDonDAL();

        public List<SanDangDaDTO> LayDanhSachSan() => dal.LayDSSan();
        public List<string> LayDanhSachDVT() => dal.LayDSDonViTinh();
        public List<DichVuDTO> LayDanhSachDichVu() => dal.LayTatCaDichVu();

        /// <summary>Chi tiết hóa đơn đang mở của sân. Chỉ đọc, KHÔNG tạo hóa đơn mới.</summary>
        public List<ChiTietDichVuDTO> LayChiTiet(int maSan, out int? maHD)
        {
            maHD = hoaDonDal.LayHoaDonDangMo(maSan);
            return maHD.HasValue ? dal.LayChiTietDichVu(maHD.Value) : new List<ChiTietDichVuDTO>();
        }

        /// <summary>Gọi thêm 1 món. Hóa đơn của sân được mở tự động ở món đầu tiên.</summary>
        public bool ThemDichVu(int maSan, DichVuDTO dv, out string thongBao)
        {
            thongBao = "";
            if (dv.SoLuongTon <= 0 || dal.ThemMon(maSan, dv.MaDV, PhienDangNhap.MaTK) < 0)
            {
                thongBao = $"Dịch vụ '{dv.TenDV}' đã hết hàng trong kho!";
                return false;
            }
            return true;
        }

        /// <summary>Giảm 1 hoặc xóa hẳn món khỏi hóa đơn, hoàn lại kho.</summary>
        public bool XoaDichVu(int maHD, int maDV, bool xoaHet) => dal.GiamMon(maHD, maDV, xoaHet);
    }
}
