using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySanBong.GUI
{
    /// <summary>Hàm hỗ trợ lúc chạy: chạy DB nền kèm nhãn "Đang tải...", double buffer cho lưới.</summary>
    internal static class TienIch
    {
        /// <summary>Bật double buffering cho DataGridView để cuộn / vẽ lại mượt (không có trong Designer).</summary>
        public static void BatDoubleBuffer(DataGridView dgv)
        {
            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?
                .SetValue(dgv, true);
        }

        // ================== ĐANG TẢI ==================

        /// <summary>
        /// Chạy truy vấn DB ở luồng nền để giao diện không bị đơ. Nếu chạy lâu hơn 200ms thì
        /// hiện nhãn "Đang tải..." giữa vùng chỉ định. Lỗi được ném lại cho nơi gọi xử lý.
        /// </summary>
        public static async Task<T> TaiAsync<T>(Control vung, Func<T> truyVan)
        {
            // Bắt lỗi ngay trong luồng nền rồi ném lại ở luồng giao diện. Nếu để lỗi "thoát" khỏi Task.Run,
            // Visual Studio sẽ dừng chương trình (user-unhandled) dù nơi gọi đã có catch, vd: nhập trùng tên sân.
            Task<(T? KetQua, ExceptionDispatchInfo? Loi)> viec = Task.Run<(T?, ExceptionDispatchInfo?)>(() =>
            {
                try { return (truyVan(), null); }
                catch (Exception ex) { return (default, ExceptionDispatchInfo.Capture(ex)); }
            });
            Label? nhan = null;

            if (await Task.WhenAny(viec, Task.Delay(200)) != viec)
                nhan = HienDangTai(vung);

            try
            {
                var (ketQua, loi) = await viec;
                loi?.Throw();          // giữ nguyên loại lỗi và stack trace cho nơi gọi
                return ketQua!;
            }
            finally
            {
                if (nhan != null)
                {
                    vung.UseWaitCursor = false;
                    vung.Controls.Remove(nhan);
                    nhan.Dispose();
                }
            }
        }

        public static Task TaiAsync(Control vung, Action viec) =>
            TaiAsync(vung, () => { viec(); return true; });

        private static Label HienDangTai(Control vung)
        {
            var nhan = new Label
            {
                Text = "⏳  Đang tải dữ liệu...",
                AutoSize = true,
                BackColor = BangMau.Sidebar,
                ForeColor = Color.White,
                Font = new Font("Segoe UI Semibold", 11f),
                Padding = new Padding(vung.LogicalToDeviceUnits(18), vung.LogicalToDeviceUnits(10),
                                      vung.LogicalToDeviceUnits(18), vung.LogicalToDeviceUnits(10)),
                Anchor = AnchorStyles.None
            };
            vung.Controls.Add(nhan);
            nhan.Location = new Point(Math.Max(0, (vung.ClientSize.Width - nhan.PreferredWidth) / 2),
                                      Math.Max(0, (vung.ClientSize.Height - nhan.PreferredHeight) / 2));
            nhan.BringToFront();
            vung.UseWaitCursor = true;
            return nhan;
        }
    }
}
