using System.Collections.Generic;
using QuanLySanBong.DAL;
using QuanLySanBong.DTO;

namespace QuanLySanBong.BUS
{
    public class LoaiSanBUS
    {
        private readonly LoaiSanDAL dal = new LoaiSanDAL();

        public List<LoaiSanDTO> LayDanhSach() => dal.LayDanhSach();
    }
}
