using System;
using System.Data;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySanBong.BUS;
using QuanLySanBong.DTO;

namespace QuanLySanBong.GUI
{
    public partial class ucHoaDon : UserControl
    {
        private readonly HoaDonBUS bus = new HoaDonBUS();
        private readonly CultureInfo vi = new CultureInfo("vi-VN");
        private int maHDDangChon = -1;
        private int lanChonCuoi;   // bỏ kết quả cũ nếu người dùng đã chọn sang dòng khác
        private bool dangTai;

        public ucHoaDon()
        {
            InitializeComponent();
            TienIch.BatDoubleBuffer(dgvHoaDon);
            // Quay lại màn hình thì tải lại danh sách (có thể vừa thanh toán / gọi món ở màn Dịch Vụ)
            ParentChanged += async (s, e) => { if (Parent != null && cboTrangThai.Items.Count > 0) await LoadHoaDon(); };
            btnTim.Click += async (s, e) => await LoadHoaDon();
            btnLamMoi.Click += async (s, e) => { txtTim.Clear(); cboTrangThai.SelectedIndex = 0; await LoadHoaDon(); };
            dgvHoaDon.SelectionChanged += async (s, e) => await HienDongDangChon();
            txtTim.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                await LoadHoaDon();
            };
        }

        private async void ucHoaDon_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            dtpTuNgay.Value = DateTime.Today.AddDays(-30);
            dtpDenNgay.Value = DateTime.Today;
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", HoaDonBUS.CHUA_THANH_TOAN, HoaDonBUS.DA_THANH_TOAN });
            cboTrangThai.SelectedIndex = 0;

            XoaChiTiet();
            await LoadHoaDon();
        }

        private async Task LoadHoaDon()
        {
            if (dangTai) return;
            dangTai = true;
            try
            {
                string tt = cboTrangThai.SelectedIndex <= 0 ? "" : cboTrangThai.Text;
                DateTime tu = dtpTuNgay.Value, den = dtpDenNgay.Value;
                string tuKhoa = txtTim.Text.Trim();

                DataTable dt = await TienIch.TaiAsync(dgvHoaDon, () => bus.TimHoaDon(tu, den, tt, tuKhoa));
                dgvHoaDon.DataSource = dt;
                if (dt.Rows.Count == 0) XoaChiTiet();
            }
            catch (ArgumentException ex)
            {
                ThongBao.CanhBao(ex.Message);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được danh sách hóa đơn.");
            }
            finally
            {
                dangTai = false;
            }
        }

        private async Task HienDongDangChon()
        {
            if (dgvHoaDon.CurrentRow == null || dgvHoaDon.CurrentRow.Cells["MaHD"].Value is not int maHD)
                return;
            maHDDangChon = maHD;
            int lan = ++lanChonCuoi;

            try
            {
                var (hd, chiTiet) = await TienIch.TaiAsync(dgvChiTiet, () => (bus.GetById(maHD), bus.GetChiTietDichVu(maHD)));
                if (lan != lanChonCuoi) return;      // đã chọn sang dòng khác trong lúc chờ
                if (hd == null) { XoaChiTiet(); return; }
                HienChiTiet(hd, chiTiet);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được chi tiết hóa đơn.");
            }
        }

        private void HienChiTiet(HoaDonDTO hd, DataTable chiTiet)
        {
            lblMaHD.Text = "Hóa đơn #" + hd.MaHD;
            lblSan.Text = "Sân: " + hd.TenSan;
            lblKhach.Text = "Khách: " + hd.TenKH;
            lblGioVao.Text = "Giờ vào: " + hd.GioVao.ToString("dd/MM/yyyy HH:mm");
            lblGioRa.Text = "Giờ ra: " + (hd.GioRa.HasValue ? hd.GioRa.Value.ToString("dd/MM/yyyy HH:mm") : "--");
            lblTienSan.Text = "Tiền sân: " + hd.TienSan.ToString("N0", vi) + " đ";
            lblTienDV.Text = "Tiền dịch vụ: " + hd.TienDichVu.ToString("N0", vi) + " đ";
            lblTongTien.Text = "TỔNG: " + hd.TongTien.ToString("N0", vi) + " đ";

            dgvChiTiet.DataSource = chiTiet;

            btnThanhToan.Enabled = hd.TrangThai != HoaDonBUS.DA_THANH_TOAN;
        }

        private void XoaChiTiet()
        {
            maHDDangChon = -1;
            lblMaHD.Text = "Chưa chọn hóa đơn";
            lblSan.Text = lblKhach.Text = lblGioVao.Text = lblGioRa.Text = "";
            lblTienSan.Text = lblTienDV.Text = lblTongTien.Text = "";
            dgvChiTiet.DataSource = null;
            btnThanhToan.Enabled = false;
        }

        private async void btnThanhToan_Click(object? sender, EventArgs e)
        {
            if (maHDDangChon < 0) return;
            int maHD = maHDDangChon;

            btnThanhToan.Enabled = false;
            try
            {
                // Tính tiền trước, cho người dùng xem lại rồi mới chốt
                HoaDonDTO hd = await TienIch.TaiAsync(this, () => bus.TinhTien(maHD));
                string canhBao = HoaDonBUS.CanhBao(hd);
                if (!ThongBao.XacNhan(InHoaDon.MoTaTien(hd) + (canhBao.Length > 0 ? "\n\n" + canhBao : "") +
                                      "\n\nXác nhận thanh toán?", "Thanh toán"))
                {
                    btnThanhToan.Enabled = true;
                    return;
                }

                hd = await TienIch.TaiAsync(this, () => bus.ThanhToan(hd));
                ThongBao.ThanhCong($"Thanh toán thành công hóa đơn #{hd.MaHD}!\nCòn phải thu: {hd.ConPhaiThu.ToString("N0", vi)} đ");

                // Chỉ cập nhật dòng vừa thanh toán thay vì tải lại toàn bộ danh sách
                if (dgvHoaDon.CurrentRow?.DataBoundItem is DataRowView dong && Convert.ToInt32(dong["MaHD"]) == maHD)
                {
                    dong["GioRa"] = (object?)hd.GioRa ?? DBNull.Value;
                    dong["TongTien"] = hd.TongTien;
                    dong["TrangThai"] = hd.TrangThai;
                }
                await HienDongDangChon();
            }
            catch (InvalidOperationException ex)
            {
                ThongBao.CanhBao(ex.Message);
                await LoadHoaDon();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không thanh toán được.");
                btnThanhToan.Enabled = true;
            }
        }
    }
}
