using System;
using System.Windows.Forms;
using QuanLySanBong.BUS;

namespace QuanLySanBong.GUI
{
    public partial class FormDangNhap : Form
    {
        private readonly TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();

        public FormDangNhap()
        {
            InitializeComponent();
        }

        private async void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDangNhap.Text.Trim();
            string matKhau = txtMatKhau.Text;

            btnDangNhap.Enabled = false;
            try
            {
                bool thanhCong = await TienIch.TaiAsync(this, () => taiKhoanBUS.DangNhap(tenDangNhap, matKhau));
                if (!thanhCong)
                {
                    ThongBao.CanhBao("Tên đăng nhập hoặc mật khẩu không đúng.");
                    txtMatKhau.SelectAll();
                    txtMatKhau.Focus();
                    return;
                }
                MoManHinhChinh();
            }
            catch (ArgumentException ex)
            {
                ThongBao.CanhBao(ex.Message);
            }
            catch (Exception ex)
            {
                ThongBao.Loi(ex, "Không đăng nhập được.");
            }
            finally
            {
                if (!IsDisposed) btnDangNhap.Enabled = true;
            }
        }

        /// <summary>Ẩn form đăng nhập trong lúc dùng phần mềm; đăng xuất thì hiện lại.</summary>
        private void MoManHinhChinh()
        {
            Hide();
            bool daDangXuat;
            using (var formMain = new Form_Main())
            {
                formMain.ShowDialog();
                daDangXuat = formMain.DaDangXuat;
            }

            if (daDangXuat)
            {
                txtMatKhau.Clear();
                Show();
                txtMatKhau.Focus();
            }
            else
            {
                Close();
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            using (FormDangKy form = new FormDangKy())
                form.ShowDialog(this);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
