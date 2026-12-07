
using System;
using System.Windows.Forms;

namespace QuanLySanBong.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Lưới an toàn: lỗi nào lọt qua các try/catch thì hiện thông báo thay vì làm sập chương trình
            Application.ThreadException += (s, e) => ThongBao.Loi(e.Exception, "Đã xảy ra lỗi ngoài dự kiến.");
            Application.Run(new FormDangNhap());
        }
    }
}