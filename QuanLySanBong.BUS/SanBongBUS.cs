using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    /// <summary>Nghiệp vụ quản lý sân (thêm sân, xóa khung giờ) cho FormThemSan.</summary>
    public class SanBongBUS
    {
        public DataTable LayDanhSachSan() => SanBongDAL.Instance.GetAll();
        public DataTable LayDanhSachSanKemKhungGio() => SanBongDAL.Instance.GetAllWithKhungGio();
        public DataTable LayKhungGioCuaSan(int maSan) => LichSanDAL.Instance.GetByMaSan(maSan);

        /// <summary>Thêm sân mới cùng các khung giờ. Ném ArgumentException khi dữ liệu không hợp lệ.</summary>
        public int ThemSan(string tenSan, int maLoai, List<int> dsMaKhungGio, decimal giaTien)
        {
            // Gộp khoảng trắng thừa và đưa chữ có dấu về cùng một dạng Unicode,
            // để "Sân  1" hoặc "Sân 1" gõ kiểu tổ hợp vẫn bị coi là trùng với "Sân 1".
            tenSan = string.Join(" ", (tenSan ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
                           .Normalize();
            if (tenSan.Length == 0) throw new ArgumentException("Vui lòng nhập tên sân.");
            if (tenSan.Length > 50) throw new ArgumentException("Tên sân tối đa 50 ký tự.");
            if (maLoai <= 0) throw new ArgumentException("Vui lòng chọn loại sân.");
            if (dsMaKhungGio == null || dsMaKhungGio.Count == 0) throw new ArgumentException("Bạn phải chọn ít nhất một khung giờ.");
            if (giaTien <= 0) throw new ArgumentException("Giá tiền phải lớn hơn 0.");

            int maSan = SanBongDAL.Instance.ThemSanKemKhungGio(tenSan, maLoai, dsMaKhungGio.Distinct().ToList(), giaTien);
            if (maSan == -1) throw new ArgumentException($"Tên sân \"{tenSan}\" đã tồn tại. Vui lòng nhập tên khác.");
            return maSan;
        }

        /// <summary>Xóa 1 khung giờ của sân. Trả về câu thông báo kết quả cho người dùng.</summary>
        public string XoaKhungGio(int maID, string tenSan)
        {
            switch (SanBongDAL.Instance.XoaKhungGio(maID))
            {
                case 0: return "Đã xóa khung giờ thành công.";
                case 1: return $"Đã xóa khung giờ cuối cùng và xóa luôn {tenSan}.";
                case 2: return $"Đã xóa khung giờ. {tenSan} không còn khung giờ nào nhưng được giữ lại vì đã có lịch sử đặt sân / hóa đơn.";
                case -2: throw new InvalidOperationException("Khung giờ này đang có phiếu đặt sắp tới. Hãy hủy các phiếu đó trước.");
                default: throw new InvalidOperationException("Không tìm thấy khung giờ (có thể đã bị xóa ở máy khác).");
            }
        }
    }
}
