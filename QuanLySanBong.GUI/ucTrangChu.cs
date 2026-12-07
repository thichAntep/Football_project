using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySanBong.BUS;
using QuanLySanBong.DTO;
using Timer = System.Windows.Forms.Timer;

namespace QuanLySanBong.GUI
{
    public partial class ucTrangChu : UserControl
    {
        private const int SO_KHUNG_HIEN = 5;   // hôm nay: chỉ hiện tối đa 5 khung giờ sắp tới

        private readonly LichSanBUS lichBus = new LichSanBUS();
        private readonly Timer timerLamMoi = new Timer { Interval = 60000 };
        private readonly CultureInfo vi = new CultureInfo("vi-VN");
        private Font? fontDam;
        private bool daTaiLanDau;
        private bool dangTai;

        public ucTrangChu()
        {
            InitializeComponent();
            TienIch.BatDoubleBuffer(dgvLich);
            fontDam = new Font(dgvLich.Font, FontStyle.Bold);
            btnThemSan.Visible = PhienDangNhap.LaAdmin;     // chỉ Admin được quản lý sân

            Load += async (s, e) => { if (!DesignMode) await TaiDuLieu(false); };
            dtpNgay.ValueChanged += async (s, e) => await TaiDuLieu(false);
            timerLamMoi.Tick += async (s, e) => await TaiDuLieu(true);

            // Chỉ tự làm mới khi màn hình đang hiển thị; quay lại màn hình thì tải số liệu mới
            ParentChanged += async (s, e) =>
            {
                timerLamMoi.Enabled = Parent != null;
                if (Parent != null && daTaiLanDau) await TaiDuLieu(false);
            };
            Disposed += (s, e) => { timerLamMoi.Dispose(); fontDam?.Dispose(); };
        }

        // ================== TẢI DỮ LIỆU ==================

        /// <param name="tuDong">true khi do timer gọi: lỗi thì tắt timer, không làm phiền liên tục.</param>
        private async Task TaiDuLieu(bool tuDong)
        {
            if (dangTai) return;
            dangTai = true;
            try
            {
                DateTime ngay = dtpNgay.Value.Date;
                var (thongKe, lich) = await TienIch.TaiAsync(this, () =>
                    (BaoCaoBUS.Instance.LayThongKeHomNay(), lichBus.GetLichTheoNgay(ngay)));

                HienThongKe(thongKe);
                VeLich(lich, ngay);
                daTaiLanDau = true;
            }
            catch (Exception ex)
            {
                timerLamMoi.Enabled = false;
                ThongBao.Loi(ex, tuDong ? "Tự động làm mới trang chủ thất bại." : "Không tải được dữ liệu trang chủ.");
            }
            finally
            {
                dangTai = false;
            }
        }

        private void HienThongKe(ThongKeHomNayDTO tk)
        {
            lblSanDaDat.Text = tk.LuotDatHomNay.ToString();
            lblDoanhThu.Text = tk.DoanhThuHomNay.ToString("N0", vi) + " đ";
            lblKhachMoi.Text = tk.LuotSapToi.ToString();
            lblSanTrong.Text = $"{tk.SanTrongLucNay} / {tk.TongSoSan}";
        }

        // ================== VẼ LỊCH SÂN ==================

        /// <summary>Vẽ lưới lịch: mỗi hàng 1 sân, mỗi cột 1 khung giờ.</summary>
        private void VeLich(DataTable dt, DateTime ngay)
        {
            dgvLich.SuspendLayout();   // tạm ngừng vẽ cho đỡ nháy
            dgvLich.Rows.Clear();
            dgvLich.Columns.Clear();

            TaoCacCot(LayKhungGioCanHien(dt, ngay), ngay);
            TaoCacHang(dt, ngay);

            dgvLich.ResumeLayout();
            dgvLich.ClearSelection();
        }

        /// <summary>Các khung giờ sẽ làm cột: không trùng nhau, xếp từ sớm đến muộn.</summary>
        private List<KhungGioDTO> LayKhungGioCanHien(DataTable dt, DateTime ngay)
        {
            var ds = new List<KhungGioDTO>();
            var daCo = new List<int>();

            foreach (DataRow dong in dt.Rows)
            {
                var khung = new KhungGioDTO
                {
                    MaKhungGio = (int)dong["MaKhungGio"],
                    GioBatDau = (TimeSpan)dong["GioBatDau"],
                    GioKetThuc = (TimeSpan)dong["GioKetThuc"]
                };

                if (daCo.Contains(khung.MaKhungGio)) continue;   // khung này lấy rồi
                daCo.Add(khung.MaKhungGio);

                // hôm nay thì bỏ khung đã đá xong
                if (ngay == DateTime.Today && khung.GioKetThuc <= DateTime.Now.TimeOfDay) continue;

                ds.Add(khung);
            }

            ds.Sort((x, y) => x.GioBatDau.CompareTo(y.GioBatDau));

            // hôm nay: chỉ giữ vài khung gần nhất
            if (ngay == DateTime.Today && ds.Count > SO_KHUNG_HIEN)
                ds.RemoveRange(SO_KHUNG_HIEN, ds.Count - SO_KHUNG_HIEN);
            /*// ngày nào cũng chỉ giữ 3 khung đầu
                if (ds.Count > SO_KHUNG_HIEN)
                    ds.RemoveRange(SO_KHUNG_HIEN, ds.Count - SO_KHUNG_HIEN);*/
            return ds;
        }

        /// <summary>Cột đầu là tên sân, sau đó mỗi khung giờ một cột.</summary>
        private void TaoCacCot(List<KhungGioDTO> dsKhungGio, DateTime ngay)
        {
            dgvLich.Columns.Add("colSan", "Sân");
            dgvLich.Columns[0].FillWeight = 70;

            foreach (KhungGioDTO khung in dsKhungGio)
            {
                int i = dgvLich.Columns.Add("kg" + khung.MaKhungGio, khung.TenKhungGio);
                dgvLich.Columns[i].Tag = khung.MaKhungGio;   // nhớ cột này là khung giờ nào
                dgvLich.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            // hôm nay: tô xanh tiêu đề của khung giờ gần nhất
            if (ngay == DateTime.Today && dsKhungGio.Count > 0)
            {
                dgvLich.Columns[1].HeaderCell.Style.BackColor = BangMau.Chinh;
                dgvLich.Columns[1].HeaderCell.Style.ForeColor = Color.White;
            }
        }

        /// <summary>Mỗi sân một hàng. dt đã được SQL sắp theo mã sân.</summary>
        private void TaoCacHang(DataTable dt, DateTime ngay)
        {
            var sanDaVe = new List<int>();

            foreach (DataRow dong in dt.Rows)
            {
                int maSan = (int)dong["MaSan"];           // muốn hiển thị bao nhiêu hàng thì saDaVe.Count == n ) bearak
                if (sanDaVe.Contains(maSan)) continue;   // sân này vẽ rồi
                sanDaVe.Add(maSan);

                bool baoTri = string.Equals(dong["TrangThaiSan"] as string, HangSo.SAN_BAO_TRI,
                                            StringComparison.OrdinalIgnoreCase);

                DataGridViewRow hang = dgvLich.Rows[dgvLich.Rows.Add()];
                hang.Cells[0].Value = dong["TenSan"].ToString();
                hang.Cells[0].Style.Font = fontDam;

                for (int cot = 1; cot < dgvLich.Columns.Count; cot++)
                {
                    int maKhungGio = (int)dgvLich.Columns[cot].Tag!;
                    ToO(hang.Cells[cot], TimDong(dt, maSan, maKhungGio), baoTri, ngay);
                }
            }
        }

        /// <summary>Tìm dòng dữ liệu của một sân trong một khung giờ (null = sân không có khung đó).</summary>
        private static DataRow? TimDong(DataTable dt, int maSan, int maKhungGio)
        {
            foreach (DataRow dong in dt.Rows)
            {
                if ((int)dong["MaSan"] == maSan && (int)dong["MaKhungGio"] == maKhungGio)
                    return dong;
            }
            return null;
        }

        /// <summary>Ghi chữ và tô màu cho một ô.</summary>
        private static void ToO(DataGridViewCell cell, DataRow? r, bool baoTri, DateTime ngay)
        {
            cell.Style.ForeColor = BangMau.Chu;

            if (r == null)
            {
                cell.Value = "—";                     // sân này không có khung giờ đó
                cell.Style.BackColor = BangMau.ODaQua;
                return;
            }
            if (baoTri)
            {
                cell.Value = "Bảo trì";
                cell.Style.BackColor = BangMau.OBaoTri;
                return;
            }

            bool laHomNay = ngay == DateTime.Today;
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan bd = r.Field<TimeSpan>("GioBatDau");
            TimeSpan kt = r.Field<TimeSpan>("GioKetThuc");
            bool coPhieu = !r.IsNull("TrangThai");
            bool dangDienRa = laHomNay && now >= bd && now < kt;
            bool daQua = (laHomNay && now >= kt) || ngay < DateTime.Today;

            if (!coPhieu)
            {
                cell.Value = daQua ? "—" : "Trống";
                cell.Style.BackColor = daQua ? BangMau.ODaQua : BangMau.OTrong;
                return;
            }

            string khach = $"{r.Field<string>("TenKH")}\n{r.Field<string>("SoDienThoai")}";
            if (daQua)
            {
                cell.Value = khach + "\nĐã kết thúc";
                cell.Style.BackColor = BangMau.ODaQua;
            }
            else if (dangDienRa)
            {
                cell.Value = khach + "\nĐang sử dụng";
                cell.Style.BackColor = BangMau.ODangDa;
                cell.Style.ForeColor = Color.White;
            }
            else
            {
                cell.Value = khach + "\nĐã đặt";
                cell.Style.BackColor = BangMau.ODaDat;
            }
        }

        private async void btnThemSan_Click(object sender, EventArgs e)
        {
            using (FormThemSan f = new FormThemSan())
                f.ShowDialog(this);
            await TaiDuLieu(false);
        }
    }
}
