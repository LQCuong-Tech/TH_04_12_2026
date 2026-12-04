using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmMain : Form
    {
        private readonly BanBidaBUS _banBUS = new BanBidaBUS();
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();
        private readonly HoaDonBUS _hoaDonBUS = new HoaDonBUS();

        private List<BanBidaDTO> _danhSachBan = new List<BanBidaDTO>();
        private List<MenuDichVuDTO> _danhSachMenu = new List<MenuDichVuDTO>();
        private BanBidaDTO _banDangChon;
        private HoaDonDTO _hoaDonHienTai;
        private DataTable _dtChiTietHoaDon;

        public frmMain()
        {
            InitializeComponent();
            LoadDanhSachMenu();
            LoadSoDoBan();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            new frmStatistics().ShowDialog();
        }

        private void btnQuanLyMenu_Click(object sender, EventArgs e)
        {
            new frmQuanLyMenu().ShowDialog();
            LoadDanhSachMenu();
        }

        private void LoadDanhSachMenu()
        {
            _danhSachMenu = _menuBUS.GetDanhSachMenu();
            cboDichVu.DataSource = null;
            cboDichVu.DataSource = _danhSachMenu;
            cboDichVu.DisplayMember = "HienThiCombo";
            cboDichVu.ValueMember = "MaDV";
        }

        private void LoadSoDoBan()
        {
            _danhSachBan = _banBUS.GetDanhSachBan();
            flpSoDoBan.Controls.Clear();

            var banTrongList = _danhSachBan.Where(b => b.TrangThai == "Trống").ToList();
            cboBanChuyenDen.DataSource = banTrongList;
            cboBanChuyenDen.DisplayMember = "TenBan";
            cboBanChuyenDen.ValueMember = "MaBan";

            foreach (var ban in _danhSachBan)
            {
                Button btnBan = new Button
                {
                    Size = new Size(145, 115),
                    Margin = new Padding(8),
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    Tag = ban,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                btnBan.FlatAppearance.BorderSize = (_banDangChon != null && _banDangChon.MaBan == ban.MaBan) ? 3 : 0;
                btnBan.FlatAppearance.BorderColor = Color.Gold;

                if (ban.TrangThai == "Trống")
                {
                    btnBan.BackColor = ColorTranslator.FromHtml("#28A745");
                    btnBan.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n{ban.GiaTheoGio:N0}đ/h\n[TRỐNG]";
                }
                else if (ban.TrangThai == "Đang chơi")
                {
                    btnBan.BackColor = ColorTranslator.FromHtml("#DC3545");
                    HoaDonDTO hd = _hoaDonBUS.GetHoaDonChuaThanhToan(ban.MaBan);
                    string elapsed = hd != null ? (DateTime.Now - hd.GioBatDau).ToString(@"hh\:mm\:ss") : "00:00:00";
                    btnBan.Text = $"{ban.TenBan}\n({ban.LoaiBan})\nĐANG CHƠI\n{elapsed}";
                }
                else
                {
                    btnBan.BackColor = ColorTranslator.FromHtml("#6C757D");
                    btnBan.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n[BẢO TRÌ]";
                }

                btnBan.Click += BtnBan_Click;
                flpSoDoBan.Controls.Add(btnBan);
            }
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            _banDangChon = btn?.Tag as BanBidaDTO;
            if (_banDangChon == null) return;
            HienThiThongTinBanDangChon();
        }

        private void HienThiThongTinBanDangChon()
        {
            if (_banDangChon == null) return;

            lblBanDangChon.Text = $"Bàn đang chọn: {_banDangChon.TenBan} ({_banDangChon.LoaiBan} - {_banDangChon.GiaTheoGio:N0}đ/giờ)";
            lblTrangThaiBan.Text = $"Trạng thái: {_banDangChon.TrangThai}";

            if (_banDangChon.TrangThai == "Trống")
            {
                _hoaDonHienTai = null;
                _dtChiTietHoaDon = null;
                dgvChiTietHoaDon.DataSource = null;

                lblGioBatDau.Text = "Giờ bắt đầu: ---";
                lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";
                lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";
                lblTongDichVu.Text = "Tổng tiền dịch vụ: 0 đ";

                btnMoBan.Enabled = true;
                btnChuyenBan.Enabled = false;
                cboBanChuyenDen.Enabled = false;
                btnThanhToan.Enabled = false;
                btnThemMon.Enabled = false;
                btnGiamMon.Enabled = false;
                btnXoaMon.Enabled = false;
            }
            else if (_banDangChon.TrangThai == "Đang chơi")
            {
                _hoaDonHienTai = _hoaDonBUS.GetHoaDonChuaThanhToan(_banDangChon.MaBan);
                if (_hoaDonHienTai != null)
                {
                    lblGioBatDau.Text = $"Giờ bắt đầu: {_hoaDonHienTai.GioBatDau:HH:mm:ss dd/MM/yyyy}";
                    CapNhatDongHoBanDangChon();

                    _dtChiTietHoaDon = _hoaDonBUS.GetChiTietHoaDonDisconnected(_hoaDonHienTai.MaHD);
                    dgvChiTietHoaDon.DataSource = _dtChiTietHoaDon;
                    CapNhatTongTienDichVu();
                }

                btnMoBan.Enabled = false;
                btnChuyenBan.Enabled = cboBanChuyenDen.Items.Count > 0;
                cboBanChuyenDen.Enabled = cboBanChuyenDen.Items.Count > 0;
                btnThanhToan.Enabled = true;
                btnThemMon.Enabled = true;
                btnGiamMon.Enabled = true;
                btnXoaMon.Enabled = true;
            }
            else
            {
                _hoaDonHienTai = null;
                _dtChiTietHoaDon = null;
                dgvChiTietHoaDon.DataSource = null;

                lblGioBatDau.Text = "Giờ bắt đầu: Bàn đang bảo trì";
                lblThoiGianChoi.Text = "Thời gian đã chơi: ---";
                lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";
                lblTongDichVu.Text = "Tổng tiền dịch vụ: 0 đ";

                btnMoBan.Enabled = false;
                btnChuyenBan.Enabled = false;
                cboBanChuyenDen.Enabled = false;
                btnThanhToan.Enabled = false;
                btnThemMon.Enabled = false;
                btnGiamMon.Enabled = false;
                btnXoaMon.Enabled = false;
            }
        }

        private void TimerDemGio_Tick(object sender, EventArgs e)
        {
            foreach (Control ctrl in flpSoDoBan.Controls)
            {
                if (ctrl is Button btn && btn.Tag is BanBidaDTO ban && ban.TrangThai == "Đang chơi")
                {
                    HoaDonDTO hd = _hoaDonBUS.GetHoaDonChuaThanhToan(ban.MaBan);
                    if (hd != null)
                    {
                        TimeSpan ts = DateTime.Now - hd.GioBatDau;
                        btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\nĐANG CHƠI\n{ts:hh\\:mm\\:ss}";
                    }
                }
            }
            CapNhatDongHoBanDangChon();
        }

        private void CapNhatDongHoBanDangChon()
        {
            if (_banDangChon != null && _banDangChon.TrangThai == "Đang chơi" && _hoaDonHienTai != null)
            {
                TimeSpan ts = DateTime.Now - _hoaDonHienTai.GioBatDau;
                lblThoiGianChoi.Text = $"Thời gian đã chơi: {ts:hh\\:mm\\:ss}";

                decimal tienGio = _hoaDonBUS.TinhTienGioChoi(_hoaDonHienTai.GioBatDau, DateTime.Now, _banDangChon.GiaTheoGio, out _, out _);
                lblTienGioTamTinh.Text = $"Tiền giờ tạm tính: {tienGio:N0} đ";
            }
        }

        private void BtnMoBan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _banDangChon.TrangThai != "Trống") return;

            try
            {
                _hoaDonBUS.MoBanMoi(_banDangChon.MaBan);
                _banDangChon.TrangThai = "Đang chơi";
                LoadSoDoBan();
                HienThiThongTinBanDangChon();
                MessageBox.Show($"Đã mở {_banDangChon.TenBan} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnChuyenBan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _hoaDonHienTai == null || cboBanChuyenDen.SelectedItem == null) return;

            BanBidaDTO banMoi = cboBanChuyenDen.SelectedItem as BanBidaDTO;
            if (banMoi == null) return;

            if (MessageBox.Show($"Chuyển khách từ {_banDangChon.TenBan} sang {banMoi.TenBan}?", "Xác nhận chuyển bàn",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    _hoaDonBUS.ChuyenBan(_hoaDonHienTai.MaHD, _banDangChon.MaBan, banMoi.MaBan);
                    _banDangChon = banMoi;
                    _banDangChon.TrangThai = "Đang chơi";
                    LoadSoDoBan();
                    HienThiThongTinBanDangChon();
                    MessageBox.Show("Chuyển bàn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi chuyển bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnThemMon_Click(object sender, EventArgs e)
        {
            if (_hoaDonHienTai == null || _dtChiTietHoaDon == null || cboDichVu.SelectedItem == null) return;

            MenuDichVuDTO dv = cboDichVu.SelectedItem as MenuDichVuDTO;
            int soLuongThem = (int)numSoLuong.Value;

            DataRow existingRow = _dtChiTietHoaDon.AsEnumerable()
                .FirstOrDefault(r => r.RowState != DataRowState.Deleted && Convert.ToInt32(r["MaDV"]) == dv.MaDV);

            int soLuongHienTai = existingRow != null ? Convert.ToInt32(existingRow["SoLuong"]) : 0;
            int tongSoLuongDuKien = soLuongHienTai + soLuongThem;

            if (!dv.LoaiDV.Equals("Phụ kiện", StringComparison.OrdinalIgnoreCase) && tongSoLuongDuKien > dv.TonKho)
            {
                MessageBox.Show($"Mặt hàng '{dv.TenDV}' chỉ còn {dv.TonKho} trong kho (đã gọi {soLuongHienTai}). Không đủ số lượng!",
                    "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (existingRow != null)
                {
                    existingRow["SoLuong"] = tongSoLuongDuKien;
                    existingRow["ThanhTien"] = tongSoLuongDuKien * dv.DonGia;
                }
                else
                {
                    DataRow newRow = _dtChiTietHoaDon.NewRow();
                    newRow["MaHD"] = _hoaDonHienTai.MaHD;
                    newRow["MaDV"] = dv.MaDV;
                    newRow["TenDV"] = dv.TenDV;
                    newRow["LoaiDV"] = dv.LoaiDV;
                    newRow["SoLuong"] = soLuongThem;
                    newRow["DonGia"] = dv.DonGia;
                    newRow["ThanhTien"] = soLuongThem * dv.DonGia;
                    _dtChiTietHoaDon.Rows.Add(newRow);
                }

                _hoaDonBUS.DongBoChiTietHoaDon(_dtChiTietHoaDon);
                CapNhatTongTienDichVu();
                numSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm dịch vụ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGiamMon_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow == null || _dtChiTietHoaDon == null) return;

            DataRowView drv = dgvChiTietHoaDon.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            try
            {
                int sl = Convert.ToInt32(drv.Row["SoLuong"]);
                decimal donGia = Convert.ToDecimal(drv.Row["DonGia"]);

                if (sl > 1)
                {
                    drv.Row["SoLuong"] = sl - 1;
                    drv.Row["ThanhTien"] = (sl - 1) * donGia;
                }
                else
                {
                    drv.Row.Delete();
                }

                _hoaDonBUS.DongBoChiTietHoaDon(_dtChiTietHoaDon);
                CapNhatTongTienDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi giảm số lượng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoaMon_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow == null || _dtChiTietHoaDon == null) return;

            DataRowView drv = dgvChiTietHoaDon.CurrentRow.DataBoundItem as DataRowView;
            if (drv == null) return;

            try
            {
                drv.Row.Delete();
                _hoaDonBUS.DongBoChiTietHoaDon(_dtChiTietHoaDon);
                CapNhatTongTienDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatTongTienDichVu()
        {
            decimal tongDV = _hoaDonBUS.TinhTongTienDichVu(_dtChiTietHoaDon);
            lblTongDichVu.Text = $"Tổng tiền dịch vụ: {tongDV:N0} đ";
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _hoaDonHienTai == null) return;

            decimal tienDichVu = _hoaDonBUS.TinhTongTienDichVu(_dtChiTietHoaDon);
            frmThanhToan f = new frmThanhToan(_banDangChon, _hoaDonHienTai, tienDichVu);

            if (f.ShowDialog() == DialogResult.OK)
            {
                _banDangChon.TrangThai = "Trống";
                LoadDanhSachMenu();
                LoadSoDoBan();
                HienThiThongTinBanDangChon();
            }
        }
    }
}