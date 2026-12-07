using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLySanBong.BUS;

namespace QuanLySanBong.GUI
{
    // Bố cục / màu nằm trong ucKhachHang.Designer.cs (kéo thả được). File này chỉ chứa logic.
    public partial class ucKhachHang : UserControl
    {
        private readonly KhachHangBUS bus = new KhachHangBUS();
        private int maKHDangChon;     // 0 = chưa chọn khách nào
        private int lanTai;           // để bỏ kết quả của lần tìm cũ khi gõ nhanh
        private bool daTaiLanDau;

        public ucKhachHang()
        {
            InitializeComponent();
            dgvKhach.AutoGenerateColumns = false;
            TienIch.BatDoubleBuffer(dgvKhach);

            Load += async (s, e) => { if (!DesignMode) await TaiDanhSach(); };
            ParentChanged += async (s, e) => { if (Parent != null && daTaiLanDau) await TaiDanhSach(); };

            txtTim.TextChanged += async (s, e) => await TaiDanhSach();
            dgvKhach.CellClick += dgvKhach_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
        }

        // ================== TẢI DỮ LIỆU ==================

        private async Task TaiDanhSach()
        {
            int lanNay = ++lanTai;
            string tuKhoa = txtTim.Text;
            try
            {
                DataTable ds = await TienIch.TaiAsync(this, () => bus.LayDanhSach(tuKhoa));
                if (lanNay != lanTai) return;

                dgvKhach.DataSource = ds;
                daTaiLanDau = true;
                BoChon();
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không tải được danh sách khách hàng.");
            }
        }

        private void BoChon()
        {
            maKHDangChon = 0;
            txtTen.Clear();
            txtSdt.Clear();
            dgvKhach.ClearSelection();
        }

        // Bấm vào một dòng thì đưa thông tin sang các ô nhập
        private void dgvKhach_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;     // bấm vào tiêu đề cột

            var dong = (DataRowView)dgvKhach.Rows[e.RowIndex].DataBoundItem!;
            maKHDangChon = Convert.ToInt32(dong["MaKH"]);
            txtTen.Text = dong["TenKH"].ToString();
            txtSdt.Text = dong["SoDienThoai"].ToString();
        }

        // ================== THÊM / SỬA / XÓA ==================

        private async void btnThem_Click(object? sender, EventArgs e)
        {
            string ten = txtTen.Text, sdt = txtSdt.Text;
            await ThucHien(() => bus.Them(ten, sdt), "Đã thêm khách hàng.");
        }

        private async void btnSua_Click(object? sender, EventArgs e)
        {
            int ma = maKHDangChon;
            string ten = txtTen.Text, sdt = txtSdt.Text;
            await ThucHien(() => bus.Sua(ma, ten, sdt), "Đã cập nhật khách hàng.");
        }

        private async void btnXoa_Click(object? sender, EventArgs e)
        {
            int ma = maKHDangChon;
            if (ma == 0) { ThongBao.CanhBao("Hãy chọn một khách hàng."); return; }
            if (!ThongBao.XacNhan($"Xóa khách hàng \"{txtTen.Text}\"?")) return;
            await ThucHien(() => bus.Xoa(ma), "Đã xóa khách hàng.");
        }

        private async void btnLamMoi_Click(object? sender, EventArgs e)
        {
            BoChon();
            if (txtTim.TextLength > 0) txtTim.Clear();     // TextChanged sẽ tự tải lại
            else await TaiDanhSach();
        }

        /// <summary>Chạy một thao tác ghi DB ở luồng nền, báo kết quả rồi tải lại lưới.</summary>
        private async Task ThucHien(Action viec, string thongBaoThanhCong)
        {
            tblNut.Enabled = false;     // tránh bấm 2 lần
            try
            {
                await TienIch.TaiAsync(this, viec);
                ThongBao.ThanhCong(thongBaoThanhCong);
                await TaiDanhSach();
            }
            catch (ArgumentException ex) { ThongBao.CanhBao(ex.Message); }
            catch (InvalidOperationException ex) { ThongBao.CanhBao(ex.Message); }
            catch (Exception ex) { ThongBao.Loi(ex, "Không lưu được khách hàng."); }
            finally { tblNut.Enabled = true; }
        }
    }
}
