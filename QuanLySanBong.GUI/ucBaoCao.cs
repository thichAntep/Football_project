using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySanBong.BUS;
using QuanLySanBong.DTO;

namespace QuanLySanBong.GUI
{
    public partial class ucBaoCao : UserControl
    {
        private readonly CultureInfo vi = CultureInfo.GetCultureInfo("vi-VN");
        private bool dangTai;

        public ucBaoCao()
        {
            InitializeComponent();
            TienIch.BatDoubleBuffer(dgvBaoCao);
        }

        private async void ucBaoCao_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            SetMacDinhNgayThang();
            await LoadDanhSachSanBong();
            await LoadBaoCao();
        }

        // Đổ danh sách sân vào ComboBox
        private async Task LoadDanhSachSanBong()
        {
            try
            {
                DataTable dt = await TienIch.TaiAsync(this, () => BaoCaoBUS.Instance.GetDanhSachSanBong());
                DataRow topRow = dt.NewRow();
                topRow["MaSan"] = 0;
                topRow["TenSan"] = "-- Tất cả các sân --";
                dt.Rows.InsertAt(topRow, 0);

                cboSanBong.DisplayMember = "TenSan";
                cboSanBong.ValueMember = "MaSan";
                cboSanBong.DataSource = dt;
                cboSanBong.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được danh sách sân.");
            }
        }

        private void SetMacDinhNgayThang()
        {
            DateTime now = DateTime.Today;
            dtpTuNgay.Value = new DateTime(now.Year, now.Month, 1);
            dtpDenNgay.Value = now;
        }

        // Lấy dữ liệu và hiển thị lên lưới + thẻ tổng kết
        private async Task LoadBaoCao()
        {
            if (dangTai) return;
            dangTai = true;
            btnThongKe.Enabled = false;
            try
            {
                DateTime tuNgay = dtpTuNgay.Value, denNgay = dtpDenNgay.Value;
                int maSan = cboSanBong.SelectedValue != null && int.TryParse(cboSanBong.SelectedValue.ToString(), out int v) ? v : 0;

                List<BaoCaoHoaDonDTO> list = await TienIch.TaiAsync(dgvBaoCao,
                    () => BaoCaoBUS.Instance.GetDanhSachHoaDon(tuNgay, denNgay, maSan));

                dgvBaoCao.DataSource = null;
                dgvBaoCao.DataSource = list;

                // Doanh thu chỉ tính hóa đơn đã thanh toán
                var daThu = list.Where(x => x.TrangThai == HangSo.HD_DA_THANH_TOAN).ToList();
                int chuaThu = list.Count - daThu.Count;
                lblTongDoanhThu.Text = daThu.Sum(x => x.TongTien).ToString("N0", vi) + " đ";
                lblTienSan.Text = daThu.Sum(x => x.TienSan).ToString("N0", vi) + " đ";
                lblTienDichVu.Text = daThu.Sum(x => x.TienDichVu).ToString("N0", vi) + " đ";
                lblTongHoaDon.Text = list.Count.ToString();
                lblTongHoaDonPhu.Text = chuaThu > 0 ? $"{daThu.Count} đã thu • {chuaThu} chưa thu" : "tất cả đã thanh toán";
            }
            catch (ArgumentException ex)
            {
                ThongBao.CanhBao(ex.Message);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không lấy được dữ liệu báo cáo.");
            }
            finally
            {
                dangTai = false;
                btnThongKe.Enabled = true;
            }
        }

        private async void btnThongKe_Click(object? sender, EventArgs e) => await LoadBaoCao();

        private async void btnHomNay_Click(object? sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
            await LoadBaoCao();
        }

        private async void btnThangNay_Click(object sender, EventArgs e)
        {
            SetMacDinhNgayThang();
            DateTime now = DateTime.Today;
            dtpDenNgay.Value = new DateTime(now.Year, now.Month, DateTime.DaysInMonth(now.Year, now.Month));
            await LoadBaoCao();
        }

        // Xuất CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt), không cần thư viện ngoài
        private void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (dgvBaoCao.Rows.Count == 0)
            {
                ThongBao.CanhBao("Không có dữ liệu để xuất!");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV mở bằng Excel (*.csv)|*.csv",
                FileName = $"BaoCaoDoanhThu_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var cot = dgvBaoCao.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
                static string Bao(string? s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";

                var sb = new StringBuilder();
                sb.AppendLine(string.Join(",", cot.Select(c => Bao(c.HeaderText))));
                foreach (DataGridViewRow row in dgvBaoCao.Rows)
                    sb.AppendLine(string.Join(",", cot.Select(c => Bao(row.Cells[c.Index].FormattedValue?.ToString()))));

                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                ThongBao.ThanhCong("Xuất báo cáo thành công!\n" + sfd.FileName);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không xuất được file.");
            }
        }
    }
}
