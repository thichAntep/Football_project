using System.Data;
using Microsoft.Data.SqlClient;

namespace QuanLySanBong.DAL
{
    public class KhachHangDAL
    {
        /// <summary>Tìm theo tên hoặc số điện thoại (từ khóa rỗng = lấy tất cả).</summary>
        public DataTable LayDanhSach(string tuKhoa)
        {
            return DataProvider.Instance.ExecuteQuery(
                @"SELECT MaKH, TenKH, SoDienThoai FROM KhachHang
                  WHERE TenKH LIKE @Tim OR SoDienThoai LIKE @Tim
                  ORDER BY MaKH DESC",
                new[] { new SqlParameter("@Tim", SqlDbType.NVarChar, 102) { Value = "%" + tuKhoa + "%" } });
        }

        /// <summary>Số khách KHÁC đang dùng số điện thoại này.</summary>
        public int DemTrungSDT(string sdt, int maKH)
        {
            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
                "SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = @Sdt AND MaKH <> @Ma",
                new[]
                {
                    new SqlParameter("@Sdt", SqlDbType.NVarChar, 20) { Value = sdt },
                    new SqlParameter("@Ma", SqlDbType.Int) { Value = maKH }
                }));
        }

        public int Sua(int maKH, string ten, string sdt)
        {
            return DataProvider.Instance.ExecuteNonQuery(
                "UPDATE KhachHang SET TenKH = @Ten, SoDienThoai = @Sdt WHERE MaKH = @Ma",
                new[]
                {
                    new SqlParameter("@Ten", SqlDbType.NVarChar, 100) { Value = ten },
                    new SqlParameter("@Sdt", SqlDbType.NVarChar, 20) { Value = sdt },
                    new SqlParameter("@Ma", SqlDbType.Int) { Value = maKH }
                });
        }

        /// <summary>Chỉ xóa khách chưa có phiếu đặt và hóa đơn. Trả 0 nếu không xóa được.</summary>
        public int Xoa(int maKH)
        {
            return DataProvider.Instance.ExecuteNonQuery(
                @"DELETE FROM KhachHang WHERE MaKH = @Ma
                    AND NOT EXISTS (SELECT 1 FROM PHIEUDATSAN WHERE MaKH = @Ma)
                    AND NOT EXISTS (SELECT 1 FROM HoaDon WHERE MaKH = @Ma)",
                new[] { new SqlParameter("@Ma", SqlDbType.Int) { Value = maKH } });
        }
    }
}
