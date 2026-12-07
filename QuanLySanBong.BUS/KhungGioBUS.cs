using System.Collections.Generic;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    public class KhungGioBUS
    {
        public List<KhungGioDTO> LayDanhSach() => LichSanDAL.Instance.GetAllKhungGio();
    }
}
