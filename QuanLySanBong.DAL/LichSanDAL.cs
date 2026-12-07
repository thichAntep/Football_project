using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using QuanLySanBong.DTO;

namespace QuanLySanBong.DAL
{
    public class LichSanDAL
    {
        private static readonly LichSanDAL instance = new LichSanDAL();
        public static LichSanDAL Instance => instance;

        private LichSanDAL() { }
        public DataTable GetLichTheoNgay0(DateTime ngay)
        {
            const string query = @"
                SELECT s.MaSan, s.TenSan, s.TrangThai AS TrangThaiSan,
                       kg.MaKhungGio, kg.GioBatDau, kg.GioKetThuc,
                       p.TrangThai, k.TenKH, k.SoDienThoai
                FROM SanBong_KhungGio sbk
                INNER JOIN SanBong s   ON sbk.MaSan = s.MaSan
                INNER JOIN KhungGio kg ON sbk.MaKhungGio = kg.MaKhungGio
                LEFT JOIN PHIEUDATSAN p
                       ON p.MaSan = sbk.MaSan
                      AND p.GioBatDau = kg.GioBatDau
                      AND p.NgayDat = @Ngay
                      AND p.TrangThai <> @DaHuy
                LEFT JOIN KhachHang k ON k.MaKH = p.MaKH
                WHERE kg.TrangThai = 1
                ORDER BY s.MaSan, kg.GioBatDau";

            return DataProvider.Instance.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngay.Date },
                new SqlParameter("@DaHuy", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_HUY }
            });
        }

        // 1. Tất cả khung giờ đang hoạt động
        public List<KhungGioDTO> GetAllKhungGio()
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery(@"
                SELECT MaKhungGio, GioBatDau, GioKetThuc
                FROM KhungGio
                WHERE TrangThai = 1
                ORDER BY GioBatDau");

            var ds = new List<KhungGioDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new KhungGioDTO
                {
                    MaKhungGio = Convert.ToInt32(r["MaKhungGio"]),
                    GioBatDau = (TimeSpan)r["GioBatDau"],
                    GioKetThuc = (TimeSpan)r["GioKetThuc"]
                });
            }
            return ds;
        }

        // 2. Khung giờ của một sân (MaID là khóa của bảng SanBong_KhungGio, dùng khi xóa)
        public DataTable GetByMaSan(int maSan)
        {
            return DataProvider.Instance.ExecuteQuery(@"
                SELECT sbk.MaID, s.MaSan, s.TenSan, l.TenLoai, kg.MaKhungGio,
                       CONVERT(VARCHAR(5), kg.GioBatDau, 108) + ' - ' + CONVERT(VARCHAR(5), kg.GioKetThuc, 108) AS TenKhungGio,
                       sbk.GiaTien
                FROM SanBong_KhungGio sbk
                INNER JOIN SanBong s  ON sbk.MaSan = s.MaSan
                INNER JOIN LoaiSan l  ON s.MaLoai = l.MaLoai
                INNER JOIN KhungGio kg ON sbk.MaKhungGio = kg.MaKhungGio
                WHERE s.MaSan = @MaSan
                ORDER BY kg.GioBatDau",
                new[] { new SqlParameter("@MaSan", SqlDbType.Int) { Value = maSan } });
        }

        // 3. Lịch sân theo ngày: mỗi dòng = 1 (sân, khung giờ), kèm phiếu đặt nếu có.
        //    Khớp phiếu theo GioBatDau giống màn Đặt Sân.
        public DataTable GetLichTheoNgay(DateTime ngay)
        {
            const string query = @"
                SELECT s.MaSan, s.TenSan, s.TrangThai AS TrangThaiSan,
                       kg.MaKhungGio, kg.GioBatDau, kg.GioKetThuc,
                       p.TrangThai, k.TenKH, k.SoDienThoai
                FROM SanBong_KhungGio sbk
                INNER JOIN SanBong s   ON sbk.MaSan = s.MaSan
                INNER JOIN KhungGio kg ON sbk.MaKhungGio = kg.MaKhungGio
                LEFT JOIN PHIEUDATSAN p
                       ON p.MaSan = sbk.MaSan
                      AND p.GioBatDau = kg.GioBatDau
                      AND p.NgayDat = @Ngay
                      AND p.TrangThai <> @DaHuy
                LEFT JOIN KhachHang k ON k.MaKH = p.MaKH
                WHERE kg.TrangThai = 1
                ORDER BY s.MaSan, kg.GioBatDau";

            return DataProvider.Instance.ExecuteQuery(query, new[]
            {
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngay.Date },
                new SqlParameter("@DaHuy", SqlDbType.NVarChar, 20) { Value = HangSo.PHIEU_DA_HUY }
            });
        }
    }
}
