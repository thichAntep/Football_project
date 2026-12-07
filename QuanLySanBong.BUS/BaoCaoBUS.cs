using System;
using System.Collections.Generic;
using System.Data;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    public class BaoCaoBUS
    {
        private static readonly BaoCaoBUS instance = new BaoCaoBUS();
        public static BaoCaoBUS Instance => instance;

        private BaoCaoBUS() { }

        public DataTable GetDanhSachSanBong() => BaoCaoDAL.Instance.GetDanhSachSanBong();

        /// <summary>Hóa đơn từ đầu ngày tuNgay đến hết ngày denNgay.</summary>
        public List<BaoCaoHoaDonDTO> GetDanhSachHoaDon(DateTime tuNgay, DateTime denNgay, int maSan)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new ArgumentException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            DataTable data = BaoCaoDAL.Instance.GetDanhSachHoaDonBaoCao(tuNgay.Date, denNgay.Date.AddDays(1), maSan);

            var list = new List<BaoCaoHoaDonDTO>();
            foreach (DataRow item in data.Rows)
                list.Add(new BaoCaoHoaDonDTO(item));
            return list;
        }

        public ThongKeHomNayDTO LayThongKeHomNay() => BaoCaoDAL.Instance.LayThongKeHomNay(DateTime.Now);
    }
}
