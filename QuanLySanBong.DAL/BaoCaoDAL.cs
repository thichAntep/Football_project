using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySanBong.DTO;

namespace QuanLySanBong.DAL
{
    public class BaoCaoDAL
    {
        private static readonly BaoCaoDAL instance = new BaoCaoDAL();
        public static BaoCaoDAL Instance => instance;

        private BaoCaoDAL() { }

        // 1. Danh sách sân cho ComboBox lọc
        public DataTable GetDanhSachSanBong()
        {
            return DataProvider.Instance.ExecuteQuery("SELECT MaSan, TenSan FROM SanBong ORDER BY MaSan");
        }

        // 2. Hóa đơn trong khoảng [tuNgay, denNgay) theo giờ ra (hoặc giờ vào nếu chưa ra), lọc theo sân
        public DataTable GetDanhSachHoaDonBaoCao(DateTime tuNgay, DateTime denNgay, int maSan = 0)
        {
            const string query = @"
                SELECT hd.MaHD, sb.TenSan,
                       ISNULL(kh.TenKH, N'Khách vãng lai') AS TenKH,
                       tk.HoTen AS NhanVien,
                       hd.GioVao, hd.GioRa,
                       ISNULL(hd.TienSan, 0) AS TienSan,
                       ISNULL(hd.TienDichVu, 0) AS TienDichVu,
                       ISNULL(hd.TongTien, 0) AS TongTien,
                       hd.TrangThai
                FROM HoaDon hd
                LEFT JOIN SanBong sb   ON hd.MaSan = sb.MaSan
                LEFT JOIN KhachHang kh ON hd.MaKH = kh.MaKH
                LEFT JOIN TaiKhoan tk  ON hd.MaTK = tk.MaTK
                WHERE ISNULL(hd.GioRa, hd.GioVao) >= @TuNgay
                  AND ISNULL(hd.GioRa, hd.GioVao) <  @DenNgay
                  AND (@MaSan = 0 OR hd.MaSan = @MaSan)
                ORDER BY ISNULL(hd.GioRa, hd.GioVao) DESC";

            return DataProvider.Instance.ExecuteQuery(query, new[]
            {
                new SqlParameter("@TuNgay", SqlDbType.DateTime) { Value = tuNgay },
                new SqlParameter("@DenNgay", SqlDbType.DateTime) { Value = denNgay },
                new SqlParameter("@MaSan", SqlDbType.Int) { Value = maSan }
            });
        }

        // 3. Số liệu cho 4 thẻ trên Trang Chủ (1 lần gọi DB). Giờ hiện tại lấy từ máy
        //    vì Azure SQL chạy giờ UTC.
        public ThongKeHomNayDTO LayThongKeHomNay(DateTime now)
        {
            const string query = @"
                DECLARE @Nay date = CAST(@Now AS date), @Gio time = CAST(@Now AS time);
                SELECT
                    (SELECT COUNT(*) FROM PHIEUDATSAN
                        WHERE NgayDat = @Nay AND TrangThai <> @DaHuy) AS LuotDatHomNay,
                    (SELECT COUNT(*) FROM PHIEUDATSAN
                     WHERE NgayDat = @Nay AND TrangThai = @DaDat AND GioBatDau > @Gio) AS LuotSapToi,
                    (SELECT COUNT(*) FROM SanBong) AS TongSoSan,
                    (SELECT COUNT(*) FROM SanBong s
                     WHERE ISNULL(s.TrangThai, N'') <> @BaoTri
                       AND NOT EXISTS (SELECT 1 FROM HoaDon h WHERE h.MaSan = s.MaSan AND h.TrangThai = @ChuaTT)
                       AND NOT EXISTS (SELECT 1 FROM PHIEUDATSAN p
                                       WHERE p.MaSan = s.MaSan AND p.NgayDat = @Nay AND p.TrangThai <> @DaHuy
                                         AND p.GioBatDau <= @Gio AND p.GioKetThuc > @Gio)) AS SanTrongLucNay,
                      (SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon
                            WHERE TrangThai = @DaTT
                                AND GioRa >= @Nay
                                AND GioRa <  DATEADD(DAY,1,CAST(@Nay AS datetime))) AS DoanhThuHomNay";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Now", SqlDbType.DateTime) { Value = now },
                new SqlParameter("@DaHuy", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_HUY },
                new SqlParameter("@DaDat", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_DAT },
                new SqlParameter("@BaoTri", SqlDbType.NVarChar, 30) { Value = HangSo.SAN_BAO_TRI },
                new SqlParameter("@ChuaTT", SqlDbType.NVarChar, 30) { Value = HangSo.HD_CHUA_THANH_TOAN },
                new SqlParameter("@DaTT", SqlDbType.NVarChar, 30) { Value = HangSo.HD_DA_THANH_TOAN }
            });
            //Đổi thành đếm cả tháng 
            /*
             * SELECT COUNT(*) FORM PHIEUDATSAN
             * WHERE MONTH(NgayDat) = MONTH(@Ngay)
             * AND YEAR(NgayDat) = YEAR(@Nay)
             * AND TrangThai <> @DaHuy) AS LuotDatHomNay, 
             */
            DataRow r = dt.Rows[0];
            return new ThongKeHomNayDTO
            {
                LuotDatHomNay = Convert.ToInt32(r["LuotDatHomNay"]),
                LuotSapToi = Convert.ToInt32(r["LuotSapToi"]),
                TongSoSan = Convert.ToInt32(r["TongSoSan"]),
                SanTrongLucNay = Convert.ToInt32(r["SanTrongLucNay"]),
                DoanhThuHomNay = Convert.ToDecimal(r["DoanhThuHomNay"])
            };
        }
    }
}
/*                DECLARE @Nay date = CAST(@Now AS date), @Gio time = CAST(@Now AS time);
                SELECT
                    (SELECT COUNT(*) FROM PHIEUDATSAN
                     WHERE NgayDat = @Nay AND TrangThai <> @DaHuy) AS LuotDatHomNay,
                    (SELECT COUNT(*) FROM PHIEUDATSAN
                     WHERE NgayDat = @Nay AND TrangThai = @DaDat AND GioBatDau > @Gio) AS LuotSapToi,
                    (SELECT COUNT(*) FROM SanBong) AS TongSoSan,
                    (SELECT COUNT(*) FROM SanBong s
                     WHERE ISNULL(s.TrangThai, N'') <> @BaoTri
                       AND NOT EXISTS (SELECT 1 FROM HoaDon h WHERE h.MaSan = s.MaSan AND h.TrangThai = @ChuaTT)
                       AND NOT EXISTS (SELECT 1 FROM PHIEUDATSAN p
                                       WHERE p.MaSan = s.MaSan AND p.NgayDat = @Nay AND p.TrangThai <> @DaHuy
                                         AND p.GioBatDau <= @Gio AND p.GioKetThuc > @Gio)) AS SanTrongLucNay,
                    (SELECT ISNULL(SUM(TongTien), 0) FROM HoaDon
                     WHERE TrangThai = @DaTT AND GioRa >= @Nay AND GioRa < DATEADD(DAY, 1, CAST(@Nay AS datetime))) AS DoanhThuHomNay"; */