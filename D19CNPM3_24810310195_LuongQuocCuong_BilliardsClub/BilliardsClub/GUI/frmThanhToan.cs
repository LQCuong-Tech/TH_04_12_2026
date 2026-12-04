using System;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();
        private readonly BanBidaDTO _ban;
        private readonly HoaDonDTO _hoaDon;
        private readonly DateTime _gioKetThuc;
        private readonly decimal _tienGioChoi;
        private readonly decimal _tienDichVu;

        // Constructor mặc định bắt buộc để Visual Studio Designer mở được giao diện
        public frmThanhToan()
        {
            InitializeComponent();
        }

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, decimal tienDichVu) : this()
        {
            _ban = ban;
            _hoaDon = hoaDon;
            _gioKetThuc = DateTime.Now;
            _tienDichVu = tienDichVu;

            _tienGioChoi = _hoaDonBUS.TinhTienGioChoi(
                _hoaDon.GioBatDau, _gioKetThuc, _ban.GiaTheoGio,
                out double tongPhut, out decimal soGioLamTron);

            lblHeader.Text = $"HÓA ĐƠN THANH TOÁN - {_ban.TenBan.ToUpper()}";
            lblThoiGian.Text = $"Giờ vào: {_hoaDon.GioBatDau:HH:mm}  |  Giờ ra: {_gioKetThuc:HH:mm}\n" +
                               $"Thực chơi: {tongPhut:N0} phút  (Làm tròn block 15p: {soGioLamTron:0.##} giờ)";
            lblTienGio.Text = $"1. Tiền giờ chơi ({soGioLamTron:0.##}h x {_ban.GiaTheoGio:N0}đ):   {_tienGioChoi:N0} đ";
            lblTienDV.Text = $"2. Tiền dịch vụ & đồ uống:                  {_tienDichVu:N0} đ";
            numGiamGia.Maximum = _tienGioChoi + _tienDichVu;

            CapNhatTongCong();
        }

        private void numGiamGia_ValueChanged(object sender, EventArgs e)
        {
            CapNhatTongCong();
        }

        private void CapNhatTongCong()
        {
            decimal tong = _tienGioChoi + _tienDichVu - numGiamGia.Value;
            lblTongThanhToan.Text = $"TỔNG CỘNG: {tong:N0} VNĐ";
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                bool ok = _hoaDonBUS.ThanhToanHoaDon(
                    _hoaDon.MaHD, _ban.MaBan, _gioKetThuc,
                    _tienGioChoi, _tienDichVu, numGiamGia.Value);

                if (ok)
                {
                    MessageBox.Show("Thanh toán thành công! Đã cập nhật kho hàng và trả bàn Trống.",
                        "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giao dịch thất bại (Đã Rollback an toàn):\n" + ex.Message,
                    "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}