using System;
using System.Windows.Forms;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _menuBUS = new MenuDichVuBUS();

        public frmQuanLyMenu()
        {
            InitializeComponent();
            cboLoaiDV.SelectedIndex = 0;
            LoadData();
        }

        private void LoadData()
        {
            dgvMenu.DataSource = _menuBUS.GetDanhSachMenu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                _menuBUS.ThemDichVu(new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.Text,
                    DonGia = numDonGia.Value,
                    TonKho = (int)numTonKho.Value
                });
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDV.Text)) return;
            try
            {
                _menuBUS.CapNhatDichVu(new MenuDichVuDTO
                {
                    MaDV = int.Parse(txtMaDV.Text),
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.Text,
                    DonGia = numDonGia.Value,
                    TonKho = (int)numTonKho.Value
                });
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaDV.Text)) return;
            try
            {
                _menuBUS.XoaDichVu(int.Parse(txtMaDV.Text));
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa dịch vụ đã phát sinh hóa đơn: " + ex.Message); }
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow?.DataBoundItem is MenuDichVuDTO dv)
            {
                txtMaDV.Text = dv.MaDV.ToString();
                txtTenDV.Text = dv.TenDV;
                cboLoaiDV.SelectedItem = dv.LoaiDV;
                numDonGia.Value = dv.DonGia;
                numTonKho.Value = dv.TonKho;
            }
        }
    }
}