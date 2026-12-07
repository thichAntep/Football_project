using System;
using System.Drawing;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace QuanLySanBong.GUI
{
    /// <summary>Hộp thông báo thống nhất cho toàn chương trình.</summary>
    internal static class ThongBao
    {
        public static void ThanhCong(string noiDung) =>
            MessageBox.Show(noiDung, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void CanhBao(string noiDung) =>
            MessageBox.Show(noiDung, "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Loi(Exception ex, string viecDangLam = "") =>
            MessageBox.Show((viecDangLam.Length > 0 ? viecDangLam + "\n\n" : "") + MoTaLoi(ex),
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool XacNhan(string noiDung, string tieuDe = "Xác nhận") =>
            MessageBox.Show(noiDung, tieuDe, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>Đổi lỗi kỹ thuật thành câu dễ hiểu cho người dùng.</summary>
        public static string MoTaLoi(Exception ex)
        {
            if (ex is AggregateException ag && ag.InnerException != null)
                ex = ag.InnerException;

            if (ex is SqlException sql)
            {
                switch (sql.Number)
                {
                    case -2:
                        return "Máy chủ cơ sở dữ liệu phản hồi quá lâu. Vui lòng thử lại.";
                    case 547:
                        return "Dữ liệu này đang được dùng ở nơi khác (hóa đơn, phiếu đặt...) nên không thể thay đổi.";
                    case 2627:
                    case 2601:
                        return "Dữ liệu bị trùng với một bản ghi đã có.";
                    case 40613:
                    case 4060:
                    case 53:
                    case 0:
                        return "Không kết nối được tới cơ sở dữ liệu. Kiểm tra kết nối Internet rồi thử lại.\n(" + sql.Message + ")";
                }
                return "Lỗi cơ sở dữ liệu: " + sql.Message;
            }
            return ex.Message;
        }
    }
}
