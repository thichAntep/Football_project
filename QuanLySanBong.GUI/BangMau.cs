using System;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySanBong.GUI
{
    /// <summary>Bảng màu dùng chung, khớp với giá trị trong các Designer. Dùng cho các ô vẽ lúc chạy (ô sân, thẻ dịch vụ, ô lịch).</summary>
    internal static class BangMau
    {
        // ===== Bảng màu (khớp với giá trị đang dùng trong các Designer) =====
        public static readonly Color Chinh = Color.FromArgb(37, 99, 235);        // xanh dương chủ đạo
        public static readonly Color ChinhDam = Color.FromArgb(29, 78, 216);
        public static readonly Color ChinhNhat = Color.FromArgb(219, 234, 254);
        public static readonly Color Sidebar = Color.FromArgb(15, 35, 75);
        public static readonly Color SidebarHover = Color.FromArgb(30, 58, 110);
        public static readonly Color Nen = Color.FromArgb(243, 246, 250);
        public static readonly Color The = Color.White;
        public static readonly Color Vien = Color.FromArgb(226, 232, 240);
        public static readonly Color TieuDeLuoi = Color.FromArgb(241, 245, 249);
        public static readonly Color Chu = Color.FromArgb(30, 41, 59);
        public static readonly Color ChuPhu = Color.FromArgb(100, 116, 139);

        // Màu trạng thái ô sân (dùng chung cho Trang Chủ và Đặt Sân)
        public static readonly Color OTrong = Color.FromArgb(220, 252, 231);
        public static readonly Color ODaDat = Color.FromArgb(254, 243, 199);
        public static readonly Color ODangDa = Color.FromArgb(59, 130, 246);
        public static readonly Color OBaoTri = Color.FromArgb(203, 213, 225);
        public static readonly Color ODaQua = Color.FromArgb(241, 245, 249);
    }
}
