using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySanBong.BUS;
using QuanLySanBong.DTO;

namespace QuanLySanBong.GUI
{
    // Bố cục, màu, các cột của lưới phiếu nằm trong ucDichVu.Designer.cs (kéo thả được).
    // File này chỉ chứa logic và phần vẽ các thẻ dịch vụ (dữ liệu động từ DB).
    public partial class ucDichVu : UserControl
    {
        private readonly DichVuBUS bus = new DichVuBUS();
        private readonly HoaDonBUS hoaDonBus = new HoaDonBUS();
        private readonly CultureInfo vi = new CultureInfo("vi-VN");
        private List<DichVuDTO> dsDichVuHienTai = new List<DichVuDTO>();
        private int? maHDDangMo;        // hóa đơn chưa thanh toán của sân đang chọn
        private bool dangTaiSan;        // chặn SelectedIndexChanged khi đang gán DataSource
        private bool dangXuLy;          // chặn bấm liên tục khi đang ghi DB
        private bool daTaiLanDau;

        private Font? fontO;
        private Font? fontTen;

        public ucDichVu()
        {
            InitializeComponent();
            TienIch.BatDoubleBuffer(dgvPhieu);
            // Quay lại màn hình thì tải lại (hóa đơn có thể đã được thanh toán ở màn Hóa Đơn)
            ParentChanged += async (s, e) => { if (Parent != null && daTaiLanDau && !dangXuLy) await TaiDuLieu(); };
            txtTimKiem.TextChanged += (s, e) => LocDichVu();
            cboLoaiDV.SelectedIndexChanged += (s, e) => LocDichVu();
            cboSanDangDa.SelectedIndexChanged += async (s, e) => { if (!dangTaiSan) await TaiChiTietPhieu(); };
            Disposed += (s, e) => { fontO?.Dispose(); fontTen?.Dispose(); };
        }

        private int? MaSanDangChon => cboSanDangDa.SelectedValue is int v ? v : null;

        // ================== LOAD ==================

        private async void ucDichVu_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;
            fontO = new Font(Font.FontFamily, Font.SizeInPoints * 0.85f);
            fontTen = new Font(Font.FontFamily, Font.SizeInPoints * 0.95f, FontStyle.Bold);
            await TaiDuLieu();
            daTaiLanDau = true;
        }

        private async Task TaiDuLieu()
        {
            try
            {
                var (dsSan, dsDVT, dsMon) = await TienIch.TaiAsync(this, () =>
                    (bus.LayDanhSachSan(), bus.LayDanhSachDVT(), bus.LayDanhSachDichVu()));

                int? sanCu = MaSanDangChon;
                dangTaiSan = true;
                cboSanDangDa.DisplayMember = nameof(SanDangDaDTO.TenHienThi);
                cboSanDangDa.ValueMember = nameof(SanDangDaDTO.MaSan);
                cboSanDangDa.DataSource = dsSan;
                if (sanCu.HasValue && dsSan.Any(x => x.MaSan == sanCu)) cboSanDangDa.SelectedValue = sanCu.Value;
                dangTaiSan = false;

                string loaiCu = cboLoaiDV.SelectedIndex > 0 ? cboLoaiDV.Text : "";
                dsDVT.Insert(0, "-- Tất cả loại dịch vụ --");
                cboLoaiDV.DataSource = dsDVT;
                if (loaiCu.Length > 0 && dsDVT.Contains(loaiCu)) cboLoaiDV.SelectedItem = loaiCu;

                dsDichVuHienTai = dsMon;
                LocDichVu();
                await TaiChiTietPhieu();
            }
            catch (Exception ex)
            {
                dangTaiSan = false;
                ThongBao.Loi(ex, "Không tải được dữ liệu dịch vụ.");
            }
        }

        // ================== THẺ DỊCH VỤ ==================

        private void LocDichVu()
        {
            string tuKhoa = (txtTimKiem.Text ?? "").Trim().ToLower();
            string dvtChon = cboLoaiDV.SelectedIndex > 0 ? cboLoaiDV.SelectedItem!.ToString()! : "";

            var dsLoc = dsDichVuHienTai.Where(x =>
                (dvtChon.Length == 0 || x.DVT == dvtChon) &&
                (tuKhoa.Length == 0 || x.TenDV.ToLower().Contains(tuKhoa))).ToList();

            HienThiDichVu(dsLoc);
        }

        private void HienThiDichVu(List<DichVuDTO> list)
        {
            fplDichVu.SuspendLayout();
            foreach (Control c in fplDichVu.Controls.Cast<Control>().ToList())
                c.Dispose();
            fplDichVu.Controls.Clear();

            if (list.Count == 0)
            {
                fplDichVu.Controls.Add(new Label { Text = "Không có dịch vụ nào phù hợp.", AutoSize = true, Font = fontO, ForeColor = BangMau.ChuPhu, Margin = new Padding(15) });
                fplDichVu.ResumeLayout();
                return;
            }

            foreach (var dv in list)
            {
                bool conHang = dv.SoLuongTon > 0;
                var btn = new Button
                {
                    Width = LogicalToDeviceUnits(170),
                    Height = LogicalToDeviceUnits(100),
                    Margin = new Padding(LogicalToDeviceUnits(6)),
                    Font = fontO,
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    BackColor = conHang ? BangMau.The : BangMau.TieuDeLuoi,
                    ForeColor = conHang ? BangMau.Chu : BangMau.ChuPhu,
                    Enabled = conHang,
                    Cursor = conHang ? Cursors.Hand : Cursors.No,
                    Text = $"{dv.TenDV}\n\n{dv.DonGia:N0} đ / {dv.DVT}\n" + (conHang ? $"Còn: {dv.SoLuongTon}" : "HẾT HÀNG"),
                    Tag = dv
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = conHang ? BangMau.Chinh : BangMau.Vien;
                btn.FlatAppearance.MouseOverBackColor = BangMau.ChinhNhat;
                btn.Click += NutDichVu_Click;
                fplDichVu.Controls.Add(btn);
            }
            fplDichVu.ResumeLayout();
        }

        private async void NutDichVu_Click(object? sender, EventArgs e)
        {
            if (dangXuLy) return;
            if (MaSanDangChon is not int maSan)
            {
                ThongBao.CanhBao("Vui lòng chọn sân trước khi gọi dịch vụ!");
                return;
            }

            var btn = (Button)sender!;
            var dv = (DichVuDTO)btn.Tag!;
            dangXuLy = true;
            try
            {
                string thongBao = "";
                bool ok = await TienIch.TaiAsync(this, () => bus.ThemDichVu(maSan, dv, out thongBao));
                if (!ok) ThongBao.CanhBao(thongBao);
                else
                {
                    // Cập nhật tồn kho ngay trên thẻ, không cần tải lại cả danh sách món
                    dv.SoLuongTon--;
                    if (dv.SoLuongTon <= 0) LocDichVu();
                    else btn.Text = $"{dv.TenDV}\n\n{dv.DonGia:N0} đ / {dv.DVT}\nCòn: {dv.SoLuongTon}";
                }

                bool laMonDauTien = !maHDDangMo.HasValue;
                await TaiChiTietPhieu();
                if (laMonDauTien && maHDDangMo.HasValue) await TaiDuLieu();   // sân vừa mở hóa đơn -> cập nhật tên trong ComboBox
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không thêm được dịch vụ.");
            }
            finally
            {
                dangXuLy = false;
            }
        }

        private async Task TaiChiTietPhieu()
        {
            if (MaSanDangChon is not int maSan)
            {
                HienChiTiet(null, new List<ChiTietDichVuDTO>());
                return;
            }
            try
            {
                int? maHD = null;
                var ds = await TienIch.TaiAsync(dgvPhieu, () => bus.LayChiTiet(maSan, out maHD));
                HienChiTiet(maHD, ds);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được chi tiết hóa đơn.");
            }
        }

        private void HienChiTiet(int? maHD, List<ChiTietDichVuDTO> ds)
        {
            maHDDangMo = maHD;
            dgvPhieu.DataSource = ds;
            decimal tong = ds.Sum(x => x.ThanhTien);
            btnThanhToan.Text = maHD.HasValue ? $"Thanh toán HĐ #{maHD}  ({tong:N0} đ DV)" : "Thanh toán";
            btnThanhToan.Enabled = maHD.HasValue;
            btnInHoaDon.Enabled = maHD.HasValue;
        }

        // ================== XÓA / GIẢM MÓN ==================

        private async void dgvPhieu_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dangXuLy || e.RowIndex < 0 || dgvPhieu.Columns[e.ColumnIndex].Name != "colXoa") return;
            if (!maHDDangMo.HasValue) return;

            var item = (ChiTietDichVuDTO)dgvPhieu.Rows[e.RowIndex].DataBoundItem;
            DialogResult chon = item.SoLuong > 1
                ? MessageBox.Show($"Món '{item.TenDV}' (SL: {item.SoLuong})\n\n• Yes: Giảm 1 phần\n• No: Xóa hẳn món khỏi hóa đơn",
                                  "Bớt món", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question)
                : (ThongBao.XacNhan($"Xóa món '{item.TenDV}' khỏi hóa đơn?") ? DialogResult.No : DialogResult.Cancel);
            if (chon == DialogResult.Cancel) return;

            int maHD = maHDDangMo.Value;
            bool xoaHet = chon == DialogResult.No;
            dangXuLy = true;
            try
            {
                await TienIch.TaiAsync(this, () => bus.XoaDichVu(maHD, item.MaDV, xoaHet));
                int traLai = xoaHet ? item.SoLuong : 1;
                var mon = dsDichVuHienTai.FirstOrDefault(x => x.MaDV == item.MaDV);
                if (mon != null) mon.SoLuongTon += traLai;
                LocDichVu();
                await TaiChiTietPhieu();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không bớt được món.");
            }
            finally
            {
                dangXuLy = false;
            }
        }

        // ================== THANH TOÁN & IN ==================

        private async void btnThanhToan_Click(object? sender, EventArgs e)
        {
            if (dangXuLy || !maHDDangMo.HasValue) return;
            int maHD = maHDDangMo.Value;

            dangXuLy = true;
            try
            {
                // Tính tiền trước, cho người dùng xem lại rồi mới chốt
                HoaDonDTO hd = await TienIch.TaiAsync(this, () => hoaDonBus.TinhTien(maHD));
                string canhBao = HoaDonBUS.CanhBao(hd);
                if (!ThongBao.XacNhan(InHoaDon.MoTaTien(hd) + (canhBao.Length > 0 ? "\n\n" + canhBao : "") +
                                      "\n\nXác nhận thanh toán?", "Thanh toán"))
                    return;

                hd = await TienIch.TaiAsync(this, () => hoaDonBus.ThanhToan(hd));
                bool inLuon = ThongBao.XacNhan($"Đã thanh toán hóa đơn #{hd.MaHD}.\nCòn phải thu: {hd.ConPhaiThu.ToString("N0", vi)} đ\n\nIn hóa đơn?",
                                               "Thanh toán thành công");
                if (inLuon)
                {
                    var chiTiet = await TienIch.TaiAsync(this, () => hoaDonBus.GetChiTietDichVu(maHD));
                    InHoaDon.XemTruoc(this, hd, chiTiet);
                }
                await TaiDuLieu();
            }
            catch (InvalidOperationException ex)
            {
                ThongBao.CanhBao(ex.Message);
                await TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không thanh toán được.");
            }
            finally
            {
                dangXuLy = false;
            }
        }

        private async void btnInHoaDon_Click(object? sender, EventArgs e)
        {
            if (!maHDDangMo.HasValue)
            {
                ThongBao.CanhBao("Sân này chưa có hóa đơn để in.");
                return;
            }
            int maHD = maHDDangMo.Value;
            try
            {
                var (hd, chiTiet) = await TienIch.TaiAsync(this, () => (hoaDonBus.GetById(maHD), hoaDonBus.GetChiTietDichVu(maHD)));
                if (hd == null) { ThongBao.CanhBao("Không tìm thấy hóa đơn."); return; }
                InHoaDon.XemTruoc(this, hd, chiTiet);   // hóa đơn chưa thanh toán sẽ in chữ "TẠM TÍNH"
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không in được hóa đơn.");
            }
        }
    }
}
