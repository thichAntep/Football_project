using System;
using System.Data;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    public class HoaDonBUS
    {
        public const string CHUA_THANH_TOAN = HangSo.HD_CHUA_THANH_TOAN;
        public const string DA_THANH_TOAN = HangSo.HD_DA_THANH_TOAN;

        private readonly HoaDonDAL dal = new HoaDonDAL();

        public DataTable TimHoaDon(DateTime tu, DateTime den, string trangThai, string tuKhoa)
        {
            if (tu.Date > den.Date)
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            return dal.TimHoaDon(tu, den, trangThai, tuKhoa);
        }

        public DataTable GetChiTietDichVu(int maHD) => dal.GetChiTietDichVu(maHD);

        public HoaDonDTO? GetById(int maHD) => dal.GetById(maHD);

        // Khách vãng lai mà hóa đơn mở quá số giờ này thì cảnh báo (thường là quên đóng hóa đơn)
        private const double GIO_CANH_BAO = 12;

        /// <summary>
        /// Tính tiền 1 hóa đơn nhưng CHƯA ghi DB (để người dùng xem lại trước khi chốt).
        /// - Có phiếu đặt sân tương ứng: tiền sân = đơn giá phiếu, trừ tiền cọc.
        /// - Khách vãng lai: tiền sân = số giờ thực tế x đơn giá giờ của loại sân.
        /// </summary>
        public HoaDonDTO TinhTien(int maHD)
        {
            HoaDonDTO hd = dal.GetById(maHD) ?? throw new InvalidOperationException("Không tìm thấy hóa đơn.");
            if (hd.TrangThai == DA_THANH_TOAN)
                throw new InvalidOperationException("Hóa đơn này đã thanh toán.");

            hd.GioRa = DateTime.Now;
            PhieuDatSanDTO? phieu = hd.MaSan.HasValue ? dal.TimPhieuCuaHoaDon(hd.MaSan.Value, hd.GioVao) : null;

            if (phieu != null)
            {
                hd.MaPhieu = phieu.MaPhieu;
                hd.MaKH ??= phieu.MaKH;
                hd.TienSan = phieu.DonGia;
                hd.TienCoc = phieu.TienCoc;
            }
            else
            {
                decimal soGio = (decimal)Math.Max(0, hd.SoGio);
                decimal donGia = hd.MaSan.HasValue ? dal.GetDonGiaGio(hd.MaSan.Value) : 0;
                hd.TienSan = Math.Round(soGio * donGia, 0);
            }

            hd.TienDichVu = dal.TongTienDichVu(maHD);
            hd.TongTien = hd.TienSan + hd.TienDichVu;
            return hd;
        }

        /// <summary>Câu cảnh báo nếu số tiền có vẻ bất thường (rỗng = bình thường).</summary>
        public static string CanhBao(HoaDonDTO hd)
        {
            if (!hd.MaPhieu.HasValue && hd.SoGio > GIO_CANH_BAO)
                return $"⚠ Hóa đơn đã mở từ {hd.GioVao:dd/MM/yyyy HH:mm} ({hd.SoGio:N0} giờ). " +
                       "Có thể hóa đơn bị quên đóng, hãy kiểm tra lại số tiền sân.";
            return "";
        }

        /// <summary>Chốt thanh toán với số tiền đã tính ở TinhTien (1 transaction).</summary>
        public HoaDonDTO ThanhToan(HoaDonDTO hd)
        {
            if (dal.ThanhToan(hd, hd.MaPhieu, hd.MaKH) == 0)
                throw new InvalidOperationException("Hóa đơn vừa được thanh toán ở máy khác.");

            hd.TrangThai = DA_THANH_TOAN;
            return hd;
        }

        public HoaDonDTO ThanhToan(int maHD) => ThanhToan(TinhTien(maHD));
    }
}
