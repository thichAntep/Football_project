using System;
using System.Collections.Generic;
using System.Data;
using QuanLySanBong.DTO;

namespace QuanLySanBong.DAL
{
    public class LoaiSanDAL
    {
        public List<LoaiSanDTO> LayDanhSach()
        {
            DataTable dt = DataProvider.Instance.ExecuteQuery(
                "SELECT MaLoai, TenLoai, DonGiaGio FROM LoaiSan ORDER BY MaLoai");

            var ds = new List<LoaiSanDTO>();
            foreach (DataRow r in dt.Rows)
            {
                ds.Add(new LoaiSanDTO
                {
                    MaLoai = Convert.ToInt32(r["MaLoai"]),
                    TenLoai = r["TenLoai"].ToString()!,
                    DonGiaGio = r["DonGiaGio"] == DBNull.Value ? 0 : Convert.ToDecimal(r["DonGiaGio"])
                });
            }
            return ds;
        }
    }
}
