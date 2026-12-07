using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySanBong.DTO;

namespace QuanLySanBong.DAL
{
    public class SanBongDAL
    {
        private static readonly SanBongDAL instance = new SanBongDAL();
        public static SanBongDAL Instance => instance;

        private SanBongDAL() { }

        // 1. Danh sách sân + loại sân
        public DataTable GetAll()
        {
            return DataProvider.Instance.ExecuteQuery(@"
                SELECT s.MaSan, s.TenSan, s.MaLoai, l.TenLoai, s.TrangThai
                FROM SanBong s
                INNER JOIN LoaiSan l ON s.MaLoai = l.MaLoai
                ORDER BY s.MaSan");
        }

        // 2. Danh sách sân kèm các khung giờ và giá tiền (hiển thị trong FormThemSan)
        public DataTable GetAllWithKhungGio()
        {
            return DataProvider.Instance.ExecuteQuery(@"
                SELECT s.MaSan, s.TenSan AS [Tên sân], s.MaLoai, l.TenLoai AS [Loại sân],
                       s.TrangThai AS [Trạng thái], kg.MaKhungGio,
                       CONVERT(VARCHAR(5), kg.GioBatDau, 108) + ' - ' + CONVERT(VARCHAR(5), kg.GioKetThuc, 108) AS [Khung giờ],
                       sbk.GiaTien AS [Giá tiền]
                FROM SanBong s
                INNER JOIN LoaiSan l ON s.MaLoai = l.MaLoai
                LEFT JOIN SanBong_KhungGio sbk ON s.MaSan = sbk.MaSan
                LEFT JOIN KhungGio kg ON sbk.MaKhungGio = kg.MaKhungGio
                ORDER BY s.MaSan, kg.GioBatDau");
        }

        /// <summary>
        /// Thêm sân và các khung giờ của sân trong 1 transaction.
        /// Trả về MaSan mới; -1 nếu tên sân đã tồn tại.
        /// </summary>
        public int ThemSanKemKhungGio(string tenSan, int maLoai, List<int> dsMaKhungGio, decimal giaTien)
        {
            const string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                IF EXISTS (SELECT 1 FROM SanBong WITH (UPDLOCK, HOLDLOCK) WHERE TenSan = @TenSan)
                BEGIN
                    COMMIT TRANSACTION;   -- chưa ghi gì nên COMMIT = không đổi dữ liệu
                    SELECT -1;
                    RETURN;
                END

                INSERT INTO SanBong (TenSan, MaLoai, TrangThai) VALUES (@TenSan, @MaLoai, @TrangThai);
                DECLARE @MaSan int = CAST(SCOPE_IDENTITY() AS int);

                INSERT INTO SanBong_KhungGio (MaSan, MaKhungGio, GiaTien)
                SELECT @MaSan, k.MaKhungGio, @GiaTien
                FROM KhungGio k
                WHERE k.MaKhungGio IN (SELECT TRY_CAST(value AS int) FROM STRING_SPLIT(@DsKhungGio, ','));

                COMMIT TRANSACTION;
                SELECT @MaSan;";

            object? kq = DataProvider.Instance.ExecuteScalar(query, new[]
            {
                new SqlParameter("@TenSan", SqlDbType.NVarChar, 50) { Value = tenSan },
                new SqlParameter("@MaLoai", SqlDbType.Int) { Value = maLoai },
                new SqlParameter("@TrangThai", SqlDbType.NVarChar, 30) { Value = HangSo.SAN_TRONG },
                new SqlParameter("@DsKhungGio", SqlDbType.VarChar, 1000) { Value = string.Join(",", dsMaKhungGio) },
                new SqlParameter("@GiaTien", SqlDbType.Decimal) { Precision = 18, Scale = 0, Value = giaTien }
            });
            return Convert.ToInt32(kq);
        }

        /// <summary>
        /// Xóa 1 dòng SanBong_KhungGio (theo MaID). Nếu đó là khung giờ cuối cùng và sân chưa có
        /// lịch sử đặt / hóa đơn thì xóa luôn sân.
        /// Kết quả: 0 = đã xóa khung giờ, 1 = xóa luôn sân, 2 = sân hết khung giờ nhưng được giữ lại
        /// vì có lịch sử, -1 = không tìm thấy, -2 = khung giờ còn phiếu đặt sắp tới.
        /// </summary>
        public int XoaKhungGio(int maID)
        {
            const string query = @"
                SET XACT_ABORT ON;
                BEGIN TRANSACTION;

                DECLARE @MaSan int, @GioBatDau time;
                SELECT @MaSan = sbk.MaSan, @GioBatDau = kg.GioBatDau
                FROM SanBong_KhungGio sbk WITH (UPDLOCK)
                JOIN KhungGio kg ON kg.MaKhungGio = sbk.MaKhungGio
                WHERE sbk.MaID = @MaID;

                IF @MaSan IS NULL
                BEGIN
                    COMMIT TRANSACTION;   -- chưa ghi gì nên COMMIT = không đổi dữ liệu
                    SELECT -1;
                    RETURN;
                END

                IF EXISTS (SELECT 1 FROM PHIEUDATSAN
                           WHERE MaSan = @MaSan AND GioBatDau = @GioBatDau
                             AND NgayDat >= CAST(@Now AS date) AND TrangThai = @DaDat)
                BEGIN
                    COMMIT TRANSACTION;   -- chưa ghi gì nên COMMIT = không đổi dữ liệu
                    SELECT -2;
                    RETURN;
                END

                DELETE FROM SanBong_KhungGio WHERE MaID = @MaID;

                DECLARE @KetQua int = 0;
                IF NOT EXISTS (SELECT 1 FROM SanBong_KhungGio WHERE MaSan = @MaSan)
                BEGIN
                    IF NOT EXISTS (SELECT 1 FROM PHIEUDATSAN WHERE MaSan = @MaSan)
                       AND NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaSan = @MaSan)
                       AND NOT EXISTS (SELECT 1 FROM DatSan WHERE SanBongID = @MaSan)
                    BEGIN
                        DELETE FROM SanBong WHERE MaSan = @MaSan;
                        SET @KetQua = 1;
                    END
                    ELSE
                        SET @KetQua = 2;
                END

                COMMIT TRANSACTION;
                SELECT @KetQua;";

            object? kq = DataProvider.Instance.ExecuteScalar(query, new[]
            {
                new SqlParameter("@MaID", SqlDbType.Int) { Value = maID },
                new SqlParameter("@Now", SqlDbType.DateTime) { Value = DateTime.Now },
                new SqlParameter("@DaDat", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_DAT }
            });
            return Convert.ToInt32(kq);
        }
    }
}
