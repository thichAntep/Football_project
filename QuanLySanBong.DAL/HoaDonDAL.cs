using System;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySanBong.DTO;

namespace QuanLySanBong.DAL
{
    public class HoaDonDAL
    {
        // Danh sách hóa đơn (có lọc) - hiển thị lên dgvHoaDon
        public DataTable TimHoaDon(DateTime tu, DateTime den, string trangThai, string tuKhoa)
        {
            string query = @"
                SELECT h.MaHD, s.TenSan, k.TenKH, h.GioVao, h.GioRa,
                       ISNULL(h.TongTien, 0) AS TongTien, h.TrangThai
                FROM HoaDon h
                LEFT JOIN SanBong s   ON h.MaSan = s.MaSan
                LEFT JOIN KhachHang k ON h.MaKH  = k.MaKH
                WHERE h.GioVao >= @Tu AND h.GioVao < @Den
                  AND (@TrangThai = N'' OR h.TrangThai = @TrangThai)
                  AND (@TuKhoa = N'%%' OR s.TenSan LIKE @TuKhoa OR k.TenKH LIKE @TuKhoa
                       OR CAST(h.MaHD AS nvarchar(20)) LIKE @TuKhoa)
                ORDER BY h.GioVao DESC";

            return DataProvider.Instance.ExecuteQuery(query, new SqlParameter[]
            {
                new SqlParameter("@Tu", SqlDbType.DateTime) { Value = tu.Date },
                new SqlParameter("@Den", SqlDbType.DateTime) { Value = den.Date.AddDays(1) },
                new SqlParameter("@TrangThai", SqlDbType.NVarChar, 30) { Value = trangThai ?? "" },
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 120) { Value = "%" + (tuKhoa ?? "") + "%" }
            });
        }

        // Chi tiết dịch vụ của 1 hóa đơn - hiển thị lên dgvChiTiet
        public DataTable GetChiTietDichVu(int maHD)
        {
            string query = @"
                SELECT d.TenDV, d.DVT, c.SoLuong, c.DonGia, c.ThanhTien
                FROM ChiTietDichVu c
                JOIN DichVu d ON c.MaDV = d.MaDV
                WHERE c.MaHD = @MaHD";

            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter[] { new SqlParameter("@MaHD", SqlDbType.Int) { Value = maHD } });
        }

        // Lấy 1 hóa đơn theo mã (kèm tên sân, tên khách để hiển thị / in)
        public HoaDonDTO? GetById(int maHD)
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery(@"
                SELECT h.MaHD, h.MaSan, h.MaKH, h.MaTK, h.GioVao, h.GioRa,
                       h.TienSan, h.TienDichVu, h.TongTien, h.TrangThai,
                       s.TenSan, k.TenKH
                FROM HoaDon h
                LEFT JOIN SanBong s   ON s.MaSan = h.MaSan
                LEFT JOIN KhachHang k ON k.MaKH  = h.MaKH
                WHERE h.MaHD = @MaHD",
                new SqlParameter[] { new SqlParameter("@MaHD", SqlDbType.Int) { Value = maHD } });

            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];

            return new HoaDonDTO
            {
                MaHD = Convert.ToInt32(r["MaHD"]),
                MaSan = r["MaSan"] == DBNull.Value ? null : Convert.ToInt32(r["MaSan"]),
                MaKH = r["MaKH"] == DBNull.Value ? null : Convert.ToInt32(r["MaKH"]),
                MaTK = r["MaTK"] == DBNull.Value ? null : Convert.ToInt32(r["MaTK"]),
                GioVao = Convert.ToDateTime(r["GioVao"]),
                GioRa = r["GioRa"] == DBNull.Value ? null : Convert.ToDateTime(r["GioRa"]),
                TienSan = r["TienSan"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TienSan"]),
                TienDichVu = r["TienDichVu"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TienDichVu"]),
                TongTien = r["TongTien"] == DBNull.Value ? 0 : Convert.ToDecimal(r["TongTien"]),
                TrangThai = r["TrangThai"] == DBNull.Value ? "" : r["TrangThai"].ToString()!,
                TenSan = r["TenSan"] == DBNull.Value ? "" : r["TenSan"].ToString()!,
                TenKH = r["TenKH"] == DBNull.Value ? "Khách vãng lai" : r["TenKH"].ToString()!
            };
        }

        /// <summary>Mã hóa đơn chưa thanh toán đang mở của sân (null nếu không có).</summary>
        public int? LayHoaDonDangMo(int maSan)
        {
            object? v = DataProvider.Instance.ExecuteScalar(@"
                SELECT TOP 1 MaHD FROM HoaDon
                WHERE MaSan = @MaSan AND TrangThai = @ChuaTT
                ORDER BY MaHD DESC",
                new SqlParameter[]
                {
                    new SqlParameter("@MaSan", SqlDbType.Int) { Value = maSan },
                    new SqlParameter("@ChuaTT", SqlDbType.NVarChar, 30) { Value = HangSo.HD_CHUA_THANH_TOAN }
                });
            return v == null || v == DBNull.Value ? null : Convert.ToInt32(v);
        }

        // Đơn giá giờ của sân (SanBong -> LoaiSan), dùng cho khách vãng lai
        public decimal GetDonGiaGio(int maSan)
        {
            object? v = DataProvider.Instance.ExecuteScalar(@"
                SELECT l.DonGiaGio FROM SanBong s
                JOIN LoaiSan l ON s.MaLoai = l.MaLoai
                WHERE s.MaSan = @MaSan",
                new SqlParameter[] { new SqlParameter("@MaSan", SqlDbType.Int) { Value = maSan } });

            return v == null || v == DBNull.Value ? 0 : Convert.ToDecimal(v);
        }

        public decimal TongTienDichVu(int maHD)
        {
            object? v = DataProvider.Instance.ExecuteScalar(
                "SELECT ISNULL(SUM(ThanhTien), 0) FROM ChiTietDichVu WHERE MaHD = @MaHD",
                new SqlParameter[] { new SqlParameter("@MaHD", SqlDbType.Int) { Value = maHD } });

            return Convert.ToDecimal(v);
        }

        /// <summary>
        /// Tìm phiếu đặt sân ứng với hóa đơn: cùng sân, cùng ngày, còn "Đã đặt",
        /// giờ bắt đầu gần giờ vào nhất (lệch tối đa 2 tiếng). Null = khách vãng lai.
        /// </summary>
        public PhieuDatSanDTO? TimPhieuCuaHoaDon(int maSan, DateTime gioVao)
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery(@"
                SELECT TOP 1 MaPhieu, MaKH, DonGia, ISNULL(TienCoc, 0) AS TienCoc
                FROM PHIEUDATSAN
                WHERE MaSan = @MaSan
                  AND NgayDat = CAST(@GioVao AS date)
                  AND TrangThai = @DaDat
                  AND ABS(DATEDIFF(MINUTE, GioBatDau, CAST(@GioVao AS time))) <= 120
                ORDER BY ABS(DATEDIFF(MINUTE, GioBatDau, CAST(@GioVao AS time)))",
                new SqlParameter[]
                {
                    new SqlParameter("@MaSan", SqlDbType.Int) { Value = maSan },
                    new SqlParameter("@GioVao", SqlDbType.DateTime) { Value = gioVao },
                    new SqlParameter("@DaDat", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_DAT }
                });

            if (dt.Rows.Count == 0) return null;
            DataRow r = dt.Rows[0];
            return new PhieuDatSanDTO
            {
                MaPhieu = Convert.ToInt32(r["MaPhieu"]),
                MaKH = Convert.ToInt32(r["MaKH"]),
                DonGia = Convert.ToDecimal(r["DonGia"]),
                TienCoc = Convert.ToDecimal(r["TienCoc"])
            };
        }

        /// <summary>
        /// Chốt thanh toán trong 1 transaction: cập nhật hóa đơn, trả sân về "Trống",
        /// đánh dấu phiếu đặt "Hoàn thành". Trả về 0 nếu hóa đơn đã được thanh toán trước đó.
        /// </summary>
        public int ThanhToan(HoaDonDTO hd, int? maPhieu, int? maKH)
        {
            const string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                UPDATE HoaDon
                SET GioRa = @GioRa, TienSan = @TienSan, TienDichVu = @TienDV,
                    TongTien = @TongTien, TrangThai = @DaTT,
                    MaKH = ISNULL(MaKH, @MaKH), MaTK = ISNULL(MaTK, @MaTK)
                WHERE MaHD = @MaHD AND (TrangThai IS NULL OR TrangThai <> @DaTT);

                DECLARE @SoDong int = @@ROWCOUNT;

                IF @SoDong > 0
                BEGIN
                    UPDATE SanBong SET TrangThai = @SanTrong
                    WHERE MaSan = @MaSan AND TrangThai = @SanDangSD;

                    IF @MaPhieu IS NOT NULL
                        UPDATE PHIEUDATSAN SET TrangThai = @HoanThanh
                        WHERE MaPhieu = @MaPhieu AND TrangThai = @DaDat;
                END

                COMMIT TRANSACTION;
                SELECT @SoDong;";

            object? kq = DataProvider.Instance.ExecuteScalar(query, new SqlParameter[]
            {
                new SqlParameter("@GioRa", SqlDbType.DateTime) { Value = hd.GioRa ?? DateTime.Now },
                new SqlParameter("@TienSan", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TienSan },
                new SqlParameter("@TienDV", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TienDichVu },
                new SqlParameter("@TongTien", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = hd.TongTien },
                new SqlParameter("@MaKH", SqlDbType.Int) { Value = (object?)maKH ?? DBNull.Value },
                new SqlParameter("@MaTK", SqlDbType.Int) { Value = PhienDangNhap.MaTK > 0 ? (object)PhienDangNhap.MaTK : DBNull.Value },
                new SqlParameter("@MaHD", SqlDbType.Int) { Value = hd.MaHD },
                new SqlParameter("@MaSan", SqlDbType.Int) { Value = (object?)hd.MaSan ?? DBNull.Value },
                new SqlParameter("@MaPhieu", SqlDbType.Int) { Value = (object?)maPhieu ?? DBNull.Value },
                new SqlParameter("@DaTT", SqlDbType.NVarChar, 30) { Value = HangSo.HD_DA_THANH_TOAN },
                new SqlParameter("@SanTrong", SqlDbType.NVarChar, 30) { Value = HangSo.SAN_TRONG },
                new SqlParameter("@SanDangSD", SqlDbType.NVarChar, 30) { Value = HangSo.SAN_DANG_SU_DUNG },
                new SqlParameter("@HoanThanh", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_HOAN_THANH },
                new SqlParameter("@DaDat", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_DAT }
            });
            return Convert.ToInt32(kq);
        }
    }
}
