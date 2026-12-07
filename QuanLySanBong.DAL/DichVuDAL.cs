using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySanBong.DTO;

namespace QuanLySanBong.DAL
{
    public class DichVuDAL
    {
        // Câu SQL cập nhật lại tiền dịch vụ + tổng tiền của hóa đơn @MaHD (dùng lại trong các batch bên dưới)
        private const string SQL_DONG_BO_TIEN = @"
            DECLARE @TienDV decimal(18,0) = ISNULL((SELECT SUM(ThanhTien) FROM ChiTietDichVu WHERE MaHD = @MaHD), 0);
            UPDATE HoaDon SET TienDichVu = @TienDV, TongTien = ISNULL(TienSan, 0) + @TienDV WHERE MaHD = @MaHD;";

        private static SqlParameter TrangThai(string ten, string giaTri) =>
            new SqlParameter(ten, SqlDbType.NVarChar, 30) { Value = giaTri };

        // 1. Danh sách sân (trừ sân bảo trì), sân đang có hóa đơn mở xếp lên đầu
        public List<SanDangDaDTO> LayDSSan()
        {
            const string query = @"
                SELECT s.MaSan, s.TenSan, h.MaHD
                FROM SanBong s
                OUTER APPLY (SELECT TOP 1 MaHD FROM HoaDon
                             WHERE MaSan = s.MaSan AND TrangThai = @ChuaTT
                             ORDER BY MaHD DESC) h
                WHERE s.TrangThai IS NULL OR s.TrangThai <> @BaoTri
                ORDER BY CASE WHEN h.MaHD IS NULL THEN 1 ELSE 0 END, s.MaSan";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new[]
            {
                TrangThai("@ChuaTT", HangSo.HD_CHUA_THANH_TOAN),
                TrangThai("@BaoTri", HangSo.SAN_BAO_TRI)
            });

            var list = new List<SanDangDaDTO>();
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new SanDangDaDTO
                {
                    MaSan = Convert.ToInt32(r["MaSan"]),
                    TenSan = r["TenSan"].ToString()!,
                    MaHD = r["MaHD"] != DBNull.Value ? Convert.ToInt32(r["MaHD"]) : null
                });
            }
            return list;
        }

        // 2. Danh sách Đơn Vị Tính (dùng làm "loại" dịch vụ)
        public List<string> LayDSDonViTinh()
        {
            var list = new List<string>();
            DataTable dt = DataProvider.Instance.ExecuteQuery(
                "SELECT DISTINCT DVT FROM DichVu WHERE DVT IS NOT NULL AND DVT <> '' ORDER BY DVT");
            foreach (DataRow r in dt.Rows)
                list.Add(r["DVT"].ToString()!);
            return list;
        }

        // 3. Tất cả dịch vụ
        public List<DichVuDTO> LayTatCaDichVu()
        {
            var list = new List<DichVuDTO>();
            DataTable dt = DataProvider.Instance.ExecuteQuery(
                "SELECT MaDV, TenDV, DVT, DonGia, SoLuongTon FROM DichVu ORDER BY TenDV");
            foreach (DataRow r in dt.Rows)
            {
                list.Add(new DichVuDTO
                {
                    MaDV = Convert.ToInt32(r["MaDV"]),
                    TenDV = r["TenDV"].ToString()!,
                    DVT = r["DVT"] != DBNull.Value ? r["DVT"].ToString()! : "",
                    DonGia = Convert.ToDecimal(r["DonGia"]),
                    SoLuongTon = r["SoLuongTon"] != DBNull.Value ? Convert.ToInt32(r["SoLuongTon"]) : 0
                });
            }
            return list;
        }

        // 4. Chi tiết dịch vụ của 1 hóa đơn
        public List<ChiTietDichVuDTO> LayChiTietDichVu(int maHD)
        {
            var list = new List<ChiTietDichVuDTO>();
            DataTable dt = DataProvider.Instance.ExecuteQuery(@"
                SELECT ct.MaHD, ct.MaDV, dv.TenDV, ct.SoLuong, ct.DonGia
                FROM ChiTietDichVu ct
                JOIN DichVu dv ON ct.MaDV = dv.MaDV
                WHERE ct.MaHD = @MaHD",
                new[] { new SqlParameter("@MaHD", SqlDbType.Int) { Value = maHD } });

            foreach (DataRow r in dt.Rows)
            {
                list.Add(new ChiTietDichVuDTO
                {
                    MaHD = Convert.ToInt32(r["MaHD"]),
                    MaDV = Convert.ToInt32(r["MaDV"]),
                    TenDV = r["TenDV"].ToString()!,
                    SoLuong = Convert.ToInt32(r["SoLuong"]),
                    DonGia = Convert.ToDecimal(r["DonGia"])
                });
            }
            return list;
        }

        /// <summary>
        /// Thêm 1 món cho sân trong 1 transaction: trừ kho (chỉ khi còn hàng), mở hóa đơn nếu sân
        /// chưa có (gắn khách của phiếu đặt đang diễn ra, nếu có), cộng chi tiết, cập nhật tổng tiền.
        /// Trả về MaHD; trả -1 nếu món đã hết hàng.
        /// </summary>
        public int ThemMon(int maSan, int maDV, int maTK)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                UPDATE DichVu SET SoLuongTon = SoLuongTon - 1
                WHERE MaDV = @MaDV AND SoLuongTon > 0;

                IF @@ROWCOUNT = 0
                BEGIN
                    COMMIT TRANSACTION;   -- chưa ghi gì nên COMMIT = không đổi dữ liệu
                    SELECT -1;
                    RETURN;
                END

                DECLARE @MaHD int =
                    (SELECT TOP 1 MaHD FROM HoaDon WITH (UPDLOCK, HOLDLOCK)
                     WHERE MaSan = @MaSan AND TrangThai = @ChuaTT ORDER BY MaHD DESC);

                IF @MaHD IS NULL
                BEGIN
                    DECLARE @MaKH int =
                        (SELECT TOP 1 MaKH FROM PHIEUDATSAN
                         WHERE MaSan = @MaSan AND NgayDat = CAST(@Now AS date) AND TrangThai = @DaDat
                           AND ABS(DATEDIFF(MINUTE, GioBatDau, CAST(@Now AS time))) <= 120
                         ORDER BY ABS(DATEDIFF(MINUTE, GioBatDau, CAST(@Now AS time))));

                    INSERT INTO HoaDon (MaSan, MaKH, MaTK, GioVao, TienSan, TienDichVu, TongTien, TrangThai)
                    VALUES (@MaSan, @MaKH, @MaTK, @Now, 0, 0, 0, @ChuaTT);
                    SET @MaHD = CAST(SCOPE_IDENTITY() AS int);

                    UPDATE SanBong SET TrangThai = @DangSD
                    WHERE MaSan = @MaSan AND (TrangThai IS NULL OR TrangThai <> @BaoTri);
                END

                IF EXISTS (SELECT 1 FROM ChiTietDichVu WHERE MaHD = @MaHD AND MaDV = @MaDV)
                    UPDATE ChiTietDichVu
                    SET SoLuong = SoLuong + 1, ThanhTien = (SoLuong + 1) * DonGia
                    WHERE MaHD = @MaHD AND MaDV = @MaDV;
                ELSE
                    INSERT INTO ChiTietDichVu (MaHD, MaDV, SoLuong, DonGia, ThanhTien)
                    SELECT @MaHD, MaDV, 1, DonGia, DonGia FROM DichVu WHERE MaDV = @MaDV;
                " + SQL_DONG_BO_TIEN + @"
                COMMIT TRANSACTION;
                SELECT @MaHD;";

            object? kq = DataProvider.Instance.ExecuteScalar(query, new[]
            {
                new SqlParameter("@MaSan", SqlDbType.Int) { Value = maSan },
                new SqlParameter("@MaDV", SqlDbType.Int) { Value = maDV },
                new SqlParameter("@MaTK", SqlDbType.Int) { Value = maTK > 0 ? (object)maTK : DBNull.Value },
                new SqlParameter("@Now", SqlDbType.DateTime) { Value = DateTime.Now },
                TrangThai("@ChuaTT", HangSo.HD_CHUA_THANH_TOAN),
                TrangThai("@DaDat", HangSo.PHIEU_DA_DAT),
                TrangThai("@DangSD", HangSo.SAN_DANG_SU_DUNG),
                TrangThai("@BaoTri", HangSo.SAN_BAO_TRI)
            });
            return Convert.ToInt32(kq);
        }

        /// <summary>
        /// Giảm 1 (hoặc xóa hẳn) món khỏi hóa đơn chưa thanh toán, hoàn lại kho.
        /// Trả về false nếu không còn món đó hoặc hóa đơn đã thanh toán.
        /// </summary>
        public bool GiamMon(int maHD, int maDV, bool xoaHet)
        {
            string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                DECLARE @SL int =
                    (SELECT ct.SoLuong FROM ChiTietDichVu ct WITH (UPDLOCK)
                     JOIN HoaDon h ON h.MaHD = ct.MaHD
                     WHERE ct.MaHD = @MaHD AND ct.MaDV = @MaDV AND h.TrangThai = @ChuaTT);

                IF @SL IS NULL
                BEGIN
                    COMMIT TRANSACTION;
                    SELECT 0;
                    RETURN;
                END

                DECLARE @Tra int = CASE WHEN @XoaHet = 1 OR @SL <= 1 THEN @SL ELSE 1 END;

                IF @Tra = @SL
                    DELETE FROM ChiTietDichVu WHERE MaHD = @MaHD AND MaDV = @MaDV;
                ELSE
                    UPDATE ChiTietDichVu
                    SET SoLuong = SoLuong - 1, ThanhTien = (SoLuong - 1) * DonGia
                    WHERE MaHD = @MaHD AND MaDV = @MaDV;

                UPDATE DichVu SET SoLuongTon = ISNULL(SoLuongTon, 0) + @Tra WHERE MaDV = @MaDV;
                " + SQL_DONG_BO_TIEN + @"
                COMMIT TRANSACTION;
                SELECT 1;";

            object? kq = DataProvider.Instance.ExecuteScalar(query, new[]
            {
                new SqlParameter("@MaHD", SqlDbType.Int) { Value = maHD },
                new SqlParameter("@MaDV", SqlDbType.Int) { Value = maDV },
                new SqlParameter("@XoaHet", SqlDbType.Bit) { Value = xoaHet },
                TrangThai("@ChuaTT", HangSo.HD_CHUA_THANH_TOAN)
            });
            return Convert.ToInt32(kq) == 1;
        }
    }
}
