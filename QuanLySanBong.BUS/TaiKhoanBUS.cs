using System;
using System.Data;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    public class TaiKhoanBUS
    {
        private readonly TaiKhoanDAL taiKhoanDAL = new TaiKhoanDAL();

        /// <summary>
        /// Đăng nhập. Thành công: lưu tài khoản vào PhienDangNhap và trả về true.
        /// </summary>
        public bool DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                throw new ArgumentException("Vui lòng nhập tên đăng nhập và mật khẩu.");

            DataTable data = taiKhoanDAL.DangNhap(tenDangNhap.Trim(), matKhau);
            if (data.Rows.Count == 0)
                return false;

            DataRow r = data.Rows[0];
            PhienDangNhap.MaTK = Convert.ToInt32(r["MaTK"]);
            PhienDangNhap.HoTen = r["HoTen"].ToString()!;
            PhienDangNhap.VaiTro = r["VaiTro"].ToString()!;
            return true;
        }

        /// <summary>Đăng ký tài khoản nhân viên mới. Ném ArgumentException khi dữ liệu không hợp lệ.</summary>
        public void DangKy(string tenDangNhap, string matKhau, string nhapLai, string hoTen)
        {
            tenDangNhap = (tenDangNhap ?? "").Trim();
            hoTen = (hoTen ?? "").Trim();

            if (tenDangNhap.Length == 0 || string.IsNullOrEmpty(matKhau) || hoTen.Length == 0)
                throw new ArgumentException("Vui lòng nhập đầy đủ thông tin.");
            if (tenDangNhap.Length > 50 || hoTen.Length > 100)
                throw new ArgumentException("Tên đăng nhập tối đa 50 ký tự, họ tên tối đa 100 ký tự.");
            if (matKhau.Length < 4)
                throw new ArgumentException("Mật khẩu phải có ít nhất 4 ký tự.");
            if (matKhau.Length > 100)
                throw new ArgumentException("Mật khẩu tối đa 100 ký tự.");
            if (matKhau != nhapLai)
                throw new ArgumentException("Mật khẩu nhập lại không khớp.");
            if (taiKhoanDAL.KiemTraTenDangNhap(tenDangNhap))
                throw new ArgumentException("Tên đăng nhập đã tồn tại.");

            taiKhoanDAL.DangKy(tenDangNhap, matKhau, hoTen, HangSo.VAI_TRO_NHAN_VIEN);
        }
    }
}
