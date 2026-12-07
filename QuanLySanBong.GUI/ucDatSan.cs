using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySanBong.BUS;
using QuanLySanBong.DTO;

namespace QuanLySanBong.GUI
{
    // Bố cục, màu, chú thích màu nằm trong ucDatSan.Designer.cs (kéo thả được).
    // File này chỉ chứa logic và phần vẽ các ô khung giờ (dữ liệu động từ DB).
    public partial class ucDatSan : UserControl
    {
        private readonly DatSanBUS bus = new DatSanBUS();
        private DateTime ngayDangXem = DateTime.Today;  // ngày của lần Tìm Kiếm gần nhất
        private OSanDTO? oDangChon;
        private Button? nutDangChon;
        private bool dangTai;

        private Font? fontO;     // chữ trong ô khung giờ
        private Font? fontTen;   // chữ tên sân (đậm)

        public ucDatSan()
        {
            InitializeComponent();
            // Quay lại màn hình thì tải lại sơ đồ (máy khác / màn khác có thể đã đặt, hủy, thanh toán)
            ParentChanged += async (s, e) => { if (Parent != null && cboLoaiSan.DataSource != null) await TimKiem(); };
            btnTimKiem.Click += async (s, e) => await TimKiem();
            btnLamMoi.Click += (s, e) => LamMoiPhieu();
            Disposed += (s, e) => { fontO?.Dispose(); fontTen?.Dispose(); };
        }

        // ================== LOAD ==================

        private async void ucDatSan_Load(object? sender, EventArgs e)
        {
            if (DesignMode) return;

            fontO = new Font(Font.FontFamily, Font.SizeInPoints * 0.8f);
            fontTen = new Font(Font.FontFamily, Font.SizeInPoints * 0.9f, FontStyle.Bold);
            dtpNgay.Value = DateTime.Today;
            LamMoiPhieu();

            try
            {
                var dsLoai = await TienIch.TaiAsync(this, () => bus.LayLoaiSan());
                dsLoai.Insert(0, new LoaiSanDTO { MaLoai = 0, TenLoai = "Tất cả loại sân" });
                cboLoaiSan.DisplayMember = "TenLoai";
                cboLoaiSan.ValueMember = "MaLoai";
                cboLoaiSan.DataSource = dsLoai;
                cboLoaiSan.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được danh sách loại sân.");
                return;
            }
            await TimKiem();
        }

        // ================== SƠ ĐỒ ==================

        private async Task TimKiem()
        {
            if (dangTai) return;
            dangTai = true;
            btnTimKiem.Enabled = false;
            try
            {
                int maLoai = cboLoaiSan.SelectedValue is int v ? v : 0;
                DateTime ngay = dtpNgay.Value.Date;
                List<OSanDTO> ds = await TienIch.TaiAsync(fplSoDoSan, () => bus.LaySoDo(ngay, maLoai));

                ngayDangXem = ngay;
                LamMoiPhieu();
                VeSoDo(ds);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được sơ đồ sân.");
            }
            finally
            {
                dangTai = false;
                btnTimKiem.Enabled = true;
            }
        }

        private void VeSoDo(List<OSanDTO> ds)
        {
            fplSoDoSan.SuspendLayout();
            foreach (Control c in fplSoDoSan.Controls.Cast<Control>().ToList())
                c.Dispose();
            fplSoDoSan.Controls.Clear();

            if (ds.Count == 0)
            {
                fplSoDoSan.Controls.Add(new Label
                {
                    Text = "Không có sân phù hợp.",
                    AutoSize = true,
                    Font = fontO,
                    ForeColor = BangMau.ChuPhu,
                    Margin = new Padding(10)
                });
                fplSoDoSan.ResumeLayout();
                return;
            }

            var nhomSan = ds.GroupBy(x => x.MaSan).ToList();
            int soKhung = Math.Max(1, nhomSan.Max(g => g.Count()));

            // kích thước tự tính theo cỡ chữ và bề rộng vùng sơ đồ, nên không bị lệch khi màn hình scale
            int rongNhan = Math.Max(80, nhomSan.Max(g => TextRenderer.MeasureText(g.First().TenSan, fontTen).Width) + 16);
            int khaDung = fplSoDoSan.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - rongNhan - 24;
            int rongO = Math.Max(110, khaDung / soKhung - 8);
            int caoO = fontO!.Height * 3 + 16;

            foreach (var nhom in nhomSan)
            {
                var hang = new FlowLayoutPanel
                {
                    AutoSize = true,
                    WrapContents = false,
                    FlowDirection = FlowDirection.LeftToRight,
                    Margin = new Padding(3, 3, 3, 8)
                };
                hang.Controls.Add(new Label
                {
                    Text = nhom.First().TenSan,
                    Width = rongNhan,
                    Height = caoO,
                    Font = fontTen,
                    ForeColor = BangMau.Chu,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Margin = new Padding(3)
                });
                foreach (var o in nhom)
                    hang.Controls.Add(TaoNutO(o, rongO, caoO));
                fplSoDoSan.Controls.Add(hang);
            }
            fplSoDoSan.ResumeLayout();
        }

        private Button TaoNutO(OSanDTO o, int rong, int cao)
        {
            var btn = new Button
            {
                Width = rong,
                Height = cao,
                Margin = new Padding(3),
                Font = fontO,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                BackColor = MauO(o.TrangThai),
                ForeColor = o.TrangThai == TrangThaiO.DangDa ? Color.White : BangMau.Chu,
                Text = o.TenKhungGio + Environment.NewLine + MoTa(o),
                Cursor = Cursors.Hand,
                Tag = o
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = BangMau.Vien;
            btn.Click += NutO_Click;
            return btn;
        }

        private static Color MauO(TrangThaiO t) => t switch
        {
            TrangThaiO.Trong => BangMau.OTrong,
            TrangThaiO.DaDat => BangMau.ODaDat,
            TrangThaiO.DangDa => BangMau.ODangDa,
            _ => BangMau.OBaoTri
        };

        private static string MoTa(OSanDTO o) => o.TrangThai switch
        {
            TrangThaiO.Trong => "Trống - " + o.DonGia.ToString("N0") + "đ",
            TrangThaiO.DaDat => "Đã đặt: " + o.TenKhachDat,
            TrangThaiO.DangDa => "Đang đá: " + o.TenKhachDat,
            _ => "Bảo trì"
        };

        private async void NutO_Click(object? sender, EventArgs e)
        {
            var btn = (Button)sender!;
            var o = (OSanDTO)btn.Tag!;

            BoVienChon();
            nutDangChon = btn;
            btn.FlatAppearance.BorderSize = 3;
            btn.FlatAppearance.BorderColor = BangMau.ChinhDam;
            oDangChon = o;

            switch (o.TrangThai)
            {
                case TrangThaiO.Trong:
                    HienPhieuMoi(o);
                    break;
                case TrangThaiO.DaDat:
                case TrangThaiO.DangDa:
                    await HienPhieuCu(o);
                    break;
                default:
                    ThongBao.CanhBao("Sân đang bảo trì, không thể đặt.");
                    LamMoiPhieu();
                    break;
            }
        }

        private void BoVienChon()
        {
            if (nutDangChon != null && !nutDangChon.IsDisposed)
            {
                nutDangChon.FlatAppearance.BorderSize = 1;
                nutDangChon.FlatAppearance.BorderColor = BangMau.Vien;
            }
            nutDangChon = null;
        }

        // ================== PHIẾU ĐẶT ==================

        private void BatNhap(bool cho)
        {
            txtSDT.ReadOnly = !cho;
            txtTenKH.ReadOnly = !cho;
            txtGhiChu.ReadOnly = !cho;
            numTienCoc.Enabled = cho;
        }

        private void LamMoiPhieu()
        {
            BoVienChon();
            oDangChon = null;
            txtSan.Clear();
            txtNgay.Clear();
            txtKhunGio.Clear();
            txtDonGia.Clear();
            txtSDT.Clear();
            txtTenKH.Clear();
            txtGhiChu.Clear();
            numTienCoc.Maximum = 1000000000m;
            numTienCoc.Value = 0;
            BatNhap(false);
            btnDatSan.Enabled = false;
            btnHuyPhieu.Enabled = false;
        }

        private void HienPhieuMoi(OSanDTO o)
        {
            txtSan.Text = o.TenSan;
            txtNgay.Text = ngayDangXem.ToString("dd/MM/yyyy");
            txtKhunGio.Text = o.TenKhungGio;
            txtDonGia.Text = o.DonGia.ToString("N0") + " đ";
            txtSDT.Clear();
            txtTenKH.Clear();
            txtGhiChu.Clear();
            numTienCoc.Value = 0;
            numTienCoc.Maximum = o.DonGia;
            BatNhap(true);
            btnDatSan.Enabled = true;
            btnHuyPhieu.Enabled = false;
            txtSDT.Focus();
        }

        private async Task HienPhieuCu(OSanDTO o)
        {
            try
            {
                var p = await TienIch.TaiAsync(this, () => bus.LayPhieu(o.MaPhieu!.Value));
                if (p == null)
                {
                    ThongBao.CanhBao("Không tìm thấy phiếu đặt (có thể đã bị hủy ở máy khác).");
                    return;
                }
                txtSan.Text = o.TenSan;
                txtNgay.Text = p.NgayDat.ToString("dd/MM/yyyy");
                txtKhunGio.Text = o.TenKhungGio;
                txtDonGia.Text = p.DonGia.ToString("N0") + " đ";
                txtSDT.Text = p.SoDienThoai;
                txtTenKH.Text = p.TenKH;
                txtGhiChu.Text = p.GhiChu;
                numTienCoc.Maximum = 1000000000m;
                numTienCoc.Value = p.TienCoc;
                BatNhap(false);
                btnDatSan.Enabled = false;
                btnHuyPhieu.Enabled = o.TrangThai == TrangThaiO.DaDat;  // đang đá thì không cho hủy
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được phiếu đặt.");
            }
        }

        // Rời ô SĐT: nếu là khách cũ thì tự điền tên
        private async void txtSDT_Leave(object? sender, EventArgs e)
        {
            if (oDangChon == null || oDangChon.TrangThai != TrangThaiO.Trong) return;
            string sdt = txtSDT.Text;
            try
            {
                var kh = await Task.Run(() => bus.TimKhach(sdt));
                if (kh != null) txtTenKH.Text = kh.TenKH;
            }
            catch (Exception ex)
            {
                // Không chặn việc đặt sân: chỉ báo để nhân viên tự nhập tên khách
                ThongBao.CanhBao("Không tra cứu được khách theo SĐT, vui lòng nhập tên thủ công.\n" + ThongBao.MoTaLoi(ex));
            }
        }

        private async void btnDatSan_Click(object? sender, EventArgs e)
        {
            if (oDangChon == null) return;
            var o = oDangChon;
            DateTime ngay = ngayDangXem;
            string sdt = txtSDT.Text, ten = txtTenKH.Text, ghiChu = txtGhiChu.Text;
            decimal tienCoc = numTienCoc.Value;

            btnDatSan.Enabled = false;
            try
            {
                string loi = "";
                bool ok = await TienIch.TaiAsync(this, () => bus.DatSan(o, ngay, sdt, ten, tienCoc, ghiChu, out loi));
                if (!ok)
                {
                    ThongBao.CanhBao(loi);
                    btnDatSan.Enabled = true;
                    return;
                }
                ThongBao.ThanhCong($"Đặt sân thành công!\n{o.TenSan} • {o.TenKhungGio} • {ngay:dd/MM/yyyy}");
                await TimKiem();   // tải lại sơ đồ để thấy cả phiếu của máy khác
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không đặt được sân.");
                btnDatSan.Enabled = true;
            }
        }

        private async void btnHuyPhieu_Click(object? sender, EventArgs e)
        {
            if (oDangChon == null || !oDangChon.MaPhieu.HasValue) return;
            if (!ThongBao.XacNhan($"Hủy phiếu đặt của khách {txtTenKH.Text}?", "Hủy phiếu")) return;

            int maPhieu = oDangChon.MaPhieu.Value;
            try
            {
                bool daHuy = await TienIch.TaiAsync(this, () => bus.HuyPhieu(maPhieu));
                if (daHuy)
                {
                    ThongBao.ThanhCong("Đã hủy phiếu.");
                    await TimKiem();
                }
                else
                {
                    ThongBao.CanhBao("Không hủy được phiếu (có thể đã bị hủy trước đó).");
                }
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không hủy được phiếu.");
            }
        }
    }
}
