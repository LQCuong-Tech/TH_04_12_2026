using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BilliardsClub.BUS;

namespace BilliardsClub.GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _thongKeBUS = new ThongKeBUS();

        public frmStatistics()
        {
            InitializeComponent();
            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today;
            cboLoaiBan.SelectedIndex = 0;
            LoadAllStatistics();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            LoadAllStatistics();
        }

        private void btnXuatHieuSuat_Click(object sender, EventArgs e)
        {
            XuatCSV(dgvHieuSuatBan.DataSource as DataTable, "BaoCao_HieuSuatBan.csv");
        }

        private void btnXuatNhapKho_Click(object sender, EventArgs e)
        {
            XuatCSV(dgvCanhBaoTonKho.DataSource as DataTable, "Phieu_Nhap_Kho_Khan_Cap.csv");
        }

        private void LoadAllStatistics()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;
            string loaiBan = cboLoaiBan.SelectedItem?.ToString() ?? "Tất cả bàn";

            // 1. Doanh thu theo ngày & KPI
            DataTable dtNgay = _thongKeBUS.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);
            decimal tongDT = 0, tongGio = 0, tongDV = 0;
            int tongLuot = 0;

            chartDoanhThuNgay.Series.Clear();
            Series sGio = new Series("Tiền giờ chơi") { ChartType = SeriesChartType.StackedColumn, Color = Color.FromArgb(37, 99, 235) };
            Series sDV = new Series("Tiền dịch vụ & đồ uống") { ChartType = SeriesChartType.StackedColumn, Color = Color.FromArgb(249, 115, 22) };

            foreach (DataRow r in dtNgay.Rows)
            {
                DateTime ngay = Convert.ToDateTime(r["Ngay"]);
                decimal gio = Convert.ToDecimal(r["TienGio"]);
                decimal dv = Convert.ToDecimal(r["TienDichVu"]);
                decimal dt = Convert.ToDecimal(r["TongDoanhThu"]);
                int soHD = Convert.ToInt32(r["SoHoaDon"]);

                tongGio += gio;
                tongDV += dv;
                tongDT += dt;
                tongLuot += soHD;

                sGio.Points.AddXY(ngay.ToString("dd/MM"), gio);
                sDV.Points.AddXY(ngay.ToString("dd/MM"), dv);
            }
            chartDoanhThuNgay.Series.Add(sGio);
            chartDoanhThuNgay.Series.Add(sDV);

            lblTongDoanhThu.Text = $"{tongDT:N0} đ";
            lblDoanhThuGio.Text = $"{tongGio:N0} đ";
            lblDoanhThuDV.Text = $"{tongDV:N0} đ";
            lblTongLuotKhach.Text = $"{tongLuot} Hóa đơn";

            // 2. Tỷ trọng theo loại bàn (Pie Chart)
            DataTable dtLoai = _thongKeBUS.GetTyTrongTheoLoaiBan(tuNgay, denNgay);
            chartTyTrongLoaiBan.Series.Clear();
            Series sPie = new Series("LoaiBan") { ChartType = SeriesChartType.Pie, IsValueShownAsLabel = true, LabelFormat = "#,##0đ" };
            foreach (DataRow r in dtLoai.Rows)
            {
                sPie.Points.AddXY($"{r["LoaiBan"]} ({r["SoBan"]} bàn)", Convert.ToDecimal(r["DoanhThu"]));
            }
            chartTyTrongLoaiBan.Series.Add(sPie);

            // 3. Bảng hiệu suất từng bàn
            dgvHieuSuatBan.DataSource = _thongKeBUS.GetHieuSuatTungBan(tuNgay, denNgay, loaiBan);

            // 4. Top 5 dịch vụ bán chạy
            DataTable dtTop5 = _thongKeBUS.GetTop5DichVu(tuNgay, denNgay);
            chartTop5DichVu.Series.Clear();
            Series sBar = new Series("Số lượng bán") { ChartType = SeriesChartType.Bar, Color = Color.FromArgb(220, 53, 69), IsValueShownAsLabel = true };
            foreach (DataRow r in dtTop5.Rows)
            {
                sBar.Points.AddXY(r["TenDV"].ToString(), Convert.ToInt32(r["TongSoLuong"]));
            }
            chartTop5DichVu.Series.Add(sBar);

            // 5. Phân bố khung giờ vàng
            DataTable dtKhungGio = _thongKeBUS.GetKhungGioVang(tuNgay, denNgay);
            chartKhungGio.Series.Clear();
            Series sHour = new Series("Số lượt mở bàn") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(245, 158, 11), IsValueShownAsLabel = true };
            foreach (DataRow r in dtKhungGio.Rows)
            {
                sHour.Points.AddXY(r["KhungGio"].ToString(), Convert.ToInt32(r["SoLuotMo"]));
            }
            chartKhungGio.Series.Add(sHour);

            // 6. Cảnh báo tồn kho <= 10
            dgvCanhBaoTonKho.DataSource = _thongKeBUS.GetCanhBaoTonKho();
        }

        private void DgvCanhBaoTonKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCanhBaoTonKho.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
            {
                int tonKho = Convert.ToInt32(drv["TonKho"]);
                if (tonKho <= 10)
                {
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }
        }

        private void XuatCSV(DataTable dt, string defaultFileName)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV File (*.csv)|*.csv", FileName = defaultFileName })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _thongKeBUS.XuatDataTableRaCSV(dt, sfd.FileName);
                    MessageBox.Show("Xuất báo cáo CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}