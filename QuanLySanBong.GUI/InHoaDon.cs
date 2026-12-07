using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using QuanLySanBong.DTO;

namespace QuanLySanBong.GUI
{
    /// <summary>In hóa đơn dạng phiếu tính tiền đơn giản (có xem trước trước khi in).</summary>
    internal static class InHoaDon
    {
        private static readonly CultureInfo vi = new CultureInfo("vi-VN");

        /// <param name="chiTiet">Bảng có các cột TenDV, SoLuong, DonGia, ThanhTien.</param>
        public static void XemTruoc(IWin32Window owner, HoaDonDTO hd, DataTable chiTiet)
        {
            using var doc = new PrintDocument { DocumentName = "HoaDon_" + hd.MaHD };
            doc.PrintPage += (s, e) => VeHoaDon(e.Graphics!, e.MarginBounds, hd, chiTiet);

            using var xem = new PrintPreviewDialog
            {
                Document = doc,
                Width = 900,
                Height = 1000,
                Text = "Xem trước hóa đơn #" + hd.MaHD,
                UseAntiAlias = true
            };
            xem.ShowDialog(owner);
        }

        private static string Tien(decimal v) => v.ToString("N0", vi) + " đ";

        /// <summary>Bảng tóm tắt số tiền để hiện trong hộp xác nhận / thông báo.</summary>
        public static string MoTaTien(HoaDonDTO hd)
        {
            string s = $"Hóa đơn #{hd.MaHD} - {hd.TenSan}\n" +
                       (hd.MaPhieu.HasValue ? "Tiền sân theo phiếu đặt sân\n\n" : $"Khách vãng lai: {hd.SoGio:N1} giờ\n\n") +
                       $"Tiền sân:        {Tien(hd.TienSan)}\n" +
                       $"Tiền dịch vụ:  {Tien(hd.TienDichVu)}\n" +
                       $"Tổng cộng:      {Tien(hd.TongTien)}\n";
            if (hd.TienCoc > 0)
                s += $"Đã đặt cọc:    -{Tien(hd.TienCoc)}\n";
            return s + $"\nCÒN PHẢI THU:  {Tien(hd.ConPhaiThu)}";
        }

        private static void VeHoaDon(Graphics g, Rectangle vung, HoaDonDTO hd, DataTable chiTiet)
        {
            using var fTieuDe = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var fDam = new Font("Segoe UI", 10f, FontStyle.Bold);
            using var fThuong = new Font("Segoe UI", 10f);
            using var fTong = new Font("Segoe UI", 12f, FontStyle.Bold);
            using var vien = new Pen(Color.Gray);

            float x = vung.Left, y = vung.Top, rong = vung.Width;
            float dong = fThuong.GetHeight(g) + 4;
            var giua = new StringFormat { Alignment = StringAlignment.Center };
            var phai = new StringFormat { Alignment = StringAlignment.Far };

            g.DrawString("SÂN BÓNG ĐÁ", fDam, Brushes.Black, new RectangleF(x, y, rong, dong), giua); y += dong;
            g.DrawString("HÓA ĐƠN THANH TOÁN", fTieuDe, Brushes.Black, new RectangleF(x, y, rong, 40), giua); y += 44;
            g.DrawString("Số: #" + hd.MaHD + (hd.TrangThai == HangSo.HD_DA_THANH_TOAN ? "" : "   (TẠM TÍNH)"),
                         fThuong, Brushes.Black, new RectangleF(x, y, rong, dong), giua);
            y += dong * 1.5f;

            void Dong(string nhan, string giaTri, Font? f = null)
            {
                g.DrawString(nhan, f ?? fThuong, Brushes.Black, x, y);
                g.DrawString(giaTri, f ?? fThuong, Brushes.Black, new RectangleF(x, y, rong, dong + 6), phai);
                y += (f ?? fThuong).GetHeight(g) + 4;
            }

            Dong("Sân:", hd.TenSan);
            Dong("Khách hàng:", hd.TenKH);
            Dong("Giờ vào:", hd.GioVao.ToString("dd/MM/yyyy HH:mm"));
            Dong("Giờ ra:", hd.GioRa?.ToString("dd/MM/yyyy HH:mm") ?? "--");
            y += 6;
            g.DrawLine(vien, x, y, x + rong, y); y += 8;

            // Bảng dịch vụ
            float c1 = x, c2 = x + rong * 0.50f, c3 = x + rong * 0.62f, c4 = x + rong;
            g.DrawString("Dịch vụ", fDam, Brushes.Black, c1, y);
            g.DrawString("SL", fDam, Brushes.Black, c2, y);
            g.DrawString("Đơn giá", fDam, Brushes.Black, c3, y);
            g.DrawString("Thành tiền", fDam, Brushes.Black, new RectangleF(x, y, rong, dong), phai);
            y += dong + 2;

            if (chiTiet.Rows.Count == 0)
            {
                g.DrawString("(Không dùng dịch vụ)", fThuong, Brushes.Gray, c1, y);
                y += dong;
            }
            foreach (DataRow r in chiTiet.Rows)
            {
                g.DrawString(r["TenDV"].ToString(), fThuong, Brushes.Black, c1, y);
                g.DrawString(r["SoLuong"].ToString(), fThuong, Brushes.Black, c2, y);
                g.DrawString(Convert.ToDecimal(r["DonGia"]).ToString("N0", vi), fThuong, Brushes.Black, c3, y);
                g.DrawString(Convert.ToDecimal(r["ThanhTien"]).ToString("N0", vi), fThuong, Brushes.Black,
                             new RectangleF(x, y, c4 - x, dong), phai);
                y += dong;
            }

            y += 6;
            g.DrawLine(vien, x, y, x + rong, y); y += 8;
            Dong("Tiền sân:", Tien(hd.TienSan));
            Dong("Tiền dịch vụ:", Tien(hd.TienDichVu));
            Dong("Tổng cộng:", Tien(hd.TongTien), fDam);
            if (hd.TienCoc > 0)
                Dong("Đã đặt cọc:", "- " + Tien(hd.TienCoc));
            y += 4;
            Dong("CÒN PHẢI THU:", Tien(hd.ConPhaiThu), fTong);

            y += dong * 2;
            g.DrawString("Cảm ơn quý khách và hẹn gặp lại!", fThuong, Brushes.Black, new RectangleF(x, y, rong, dong), giua);
            y += dong;
            g.DrawString("In lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " • NV: " + PhienDangNhap.HoTen,
                         fThuong, Brushes.Gray, new RectangleF(x, y, rong, dong), giua);
        }
    }
}
