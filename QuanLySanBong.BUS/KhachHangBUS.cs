using System;
using System.Data;
using System.Text.RegularExpressions;
using QuanLySanBong.DAL;

namespace QuanLySanBong.BUS
{
    public class KhachHangBUS
    {
        private readonly KhachHangDAL dal = new KhachHangDAL();
        private readonly DatSanDAL datSanDal = new DatSanDAL();   // dùng lại hàm thêm khách có sẵn

        public DataTable LayDanhSach(string tuKhoa) => dal.LayDanhSach((tuKhoa ?? "").Trim());

        public void Them(string ten, string sdt)
        {
            KiemTra(ref ten, ref sdt, 0);
            datSanDal.ThemKhach(ten, sdt);
        }

        public void Sua(int maKH, string ten, string sdt)
        {
            if (maKH <= 0) throw new ArgumentException("Hãy chọn một khách hàng.");
            KiemTra(ref ten, ref sdt, maKH);
            if (dal.Sua(maKH, ten, sdt) == 0)
                throw new InvalidOperationException("Khách hàng này không còn tồn tại.");
        }

        public void Xoa(int maKH)
        {
            if (maKH <= 0) throw new ArgumentException("Hãy chọn một khách hàng.");
            if (dal.Xoa(maKH) == 0)
                throw new InvalidOperationException("Khách đã có phiếu đặt hoặc hóa đơn nên không xóa được.");
        }

        /// <summary>Cắt khoảng trắng và kiểm tra dữ liệu nhập; maKH = 0 là thêm mới.</summary>
        private void KiemTra(ref string ten, ref string sdt, int maKH)
        {
            ten = (ten ?? "").Trim();
            sdt = (sdt ?? "").Trim();

            if (ten.Length == 0) throw new ArgumentException("Vui lòng nhập tên khách hàng.");
            if (ten.Length > 100) throw new ArgumentException("Tên khách hàng tối đa 100 ký tự.");
            if (!Regex.IsMatch(sdt, @"^\d{9,11}$")) throw new ArgumentException("Số điện thoại phải gồm 9-11 chữ số.");
            if (dal.DemTrungSDT(sdt, maKH) > 0)
                throw new InvalidOperationException("Số điện thoại này đã có khách khác dùng.");
        }
    }
}
