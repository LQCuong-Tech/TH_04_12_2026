namespace BilliardsClub.GUI
{
    partial class frmStatistics
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Title title4 = new System.Windows.Forms.DataVisualization.Charting.Title();
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.btnXuatHieuSuat = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.cboLoaiBan = new System.Windows.Forms.ComboBox();
            this.lblLoai = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDen = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblTu = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabDoanhThu = new System.Windows.Forms.TabPage();
            this.dgvHieuSuatBan = new System.Windows.Forms.DataGridView();
            this.lblGrid1 = new System.Windows.Forms.Label();
            this.chartTyTrongLoaiBan = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartDoanhThuNgay = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblTongLuotKhach = new System.Windows.Forms.Label();
            this.lblKpiTitle4 = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblDoanhThuDV = new System.Windows.Forms.Label();
            this.lblKpiTitle3 = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblDoanhThuGio = new System.Windows.Forms.Label();
            this.lblKpiTitle2 = new System.Windows.Forms.Label();
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblTongDoanhThu = new System.Windows.Forms.Label();
            this.lblKpiTitle1 = new System.Windows.Forms.Label();
            this.tabDichVu = new System.Windows.Forms.TabPage();
            this.dgvCanhBaoTonKho = new System.Windows.Forms.DataGridView();
            this.btnXuatNhapKho = new System.Windows.Forms.Button();
            this.lblGrid2 = new System.Windows.Forms.Label();
            this.chartKhungGio = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTop5DichVu = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlFilter.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTyTrongLoaiBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).BeginInit();
            this.pnlKpi4.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi1.SuspendLayout();
            this.tabDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoTonKho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTop5DichVu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFilter
            // 
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.Controls.Add(this.btnXuatHieuSuat);
            this.pnlFilter.Controls.Add(this.btnThongKe);
            this.pnlFilter.Controls.Add(this.cboLoaiBan);
            this.pnlFilter.Controls.Add(this.lblLoai);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.lblDen);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblTu);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Location = new System.Drawing.Point(0, 0);
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlFilter.Size = new System.Drawing.Size(1324, 55);
            this.pnlFilter.TabIndex = 0;
            // 
            // btnXuatHieuSuat
            // 
            this.btnXuatHieuSuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnXuatHieuSuat.FlatAppearance.BorderSize = 0;
            this.btnXuatHieuSuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatHieuSuat.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuatHieuSuat.ForeColor = System.Drawing.Color.White;
            this.btnXuatHieuSuat.Location = new System.Drawing.Point(795, 10);
            this.btnXuatHieuSuat.Name = "btnXuatHieuSuat";
            this.btnXuatHieuSuat.Size = new System.Drawing.Size(165, 32);
            this.btnXuatHieuSuat.TabIndex = 7;
            this.btnXuatHieuSuat.Text = "Xuất Hiệu Suất (CSV)";
            this.btnXuatHieuSuat.UseVisualStyleBackColor = false;
            this.btnXuatHieuSuat.Click += new System.EventHandler(this.btnXuatHieuSuat_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(665, 10);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(120, 32);
            this.btnThongKe.TabIndex = 6;
            this.btnThongKe.Text = "Thống Kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // cboLoaiBan
            // 
            this.cboLoaiBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoaiBan.FormattingEnabled = true;
            this.cboLoaiBan.Items.AddRange(new object[] {
            "Tất cả bàn",
            "Pool (Lỗ)",
            "Carom (Phăng)",
            "Snooker"});
            this.cboLoaiBan.Location = new System.Drawing.Point(490, 12);
            this.cboLoaiBan.Name = "cboLoaiBan";
            this.cboLoaiBan.Size = new System.Drawing.Size(155, 24);
            this.cboLoaiBan.TabIndex = 5;
            // 
            // lblLoai
            // 
            this.lblLoai.AutoSize = true;
            this.lblLoai.Location = new System.Drawing.Point(425, 16);
            this.lblLoai.Name = "lblLoai";
            this.lblLoai.Size = new System.Drawing.Size(60, 17);
            this.lblLoai.TabIndex = 4;
            this.lblLoai.Text = "Loại bàn:";
            // 
            // dtpDenNgay
            // 
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(285, 12);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(120, 24);
            this.dtpDenNgay.TabIndex = 3;
            // 
            // lblDen
            // 
            this.lblDen.AutoSize = true;
            this.lblDen.Location = new System.Drawing.Point(215, 16);
            this.lblDen.Name = "lblDen";
            this.lblDen.Size = new System.Drawing.Size(65, 17);
            this.lblDen.TabIndex = 2;
            this.lblDen.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(78, 12);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(120, 24);
            this.dtpTuNgay.TabIndex = 1;
            // 
            // lblTu
            // 
            this.lblTu.AutoSize = true;
            this.lblTu.Location = new System.Drawing.Point(15, 16);
            this.lblTu.Name = "lblTu";
            this.lblTu.Size = new System.Drawing.Size(57, 17);
            this.lblTu.TabIndex = 0;
            this.lblTu.Text = "Từ ngày:";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabDoanhThu);
            this.tabMain.Controls.Add(this.tabDichVu);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabMain.Location = new System.Drawing.Point(0, 55);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1324, 726);
            this.tabMain.TabIndex = 1;
            // 
            // tabDoanhThu
            // 
            this.tabDoanhThu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabDoanhThu.Controls.Add(this.dgvHieuSuatBan);
            this.tabDoanhThu.Controls.Add(this.lblGrid1);
            this.tabDoanhThu.Controls.Add(this.chartTyTrongLoaiBan);
            this.tabDoanhThu.Controls.Add(this.chartDoanhThuNgay);
            this.tabDoanhThu.Controls.Add(this.pnlKpi4);
            this.tabDoanhThu.Controls.Add(this.pnlKpi3);
            this.tabDoanhThu.Controls.Add(this.pnlKpi2);
            this.tabDoanhThu.Controls.Add(this.pnlKpi1);
            this.tabDoanhThu.Location = new System.Drawing.Point(4, 26);
            this.tabDoanhThu.Name = "tabDoanhThu";
            this.tabDoanhThu.Padding = new System.Windows.Forms.Padding(10);
            this.tabDoanhThu.Size = new System.Drawing.Size(1316, 696);
            this.tabDoanhThu.TabIndex = 0;
            this.tabDoanhThu.Text = "1. Cơ Cấu Doanh Thu & Hiệu Suất Bàn";
            // 
            // dgvHieuSuatBan
            // 
            this.dgvHieuSuatBan.AllowUserToAddRows = false;
            this.dgvHieuSuatBan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHieuSuatBan.BackgroundColor = System.Drawing.Color.White;
            this.dgvHieuSuatBan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHieuSuatBan.Location = new System.Drawing.Point(15, 442);
            this.dgvHieuSuatBan.Name = "dgvHieuSuatBan";
            this.dgvHieuSuatBan.ReadOnly = true;
            this.dgvHieuSuatBan.RowHeadersVisible = false;
            this.dgvHieuSuatBan.Size = new System.Drawing.Size(1280, 240);
            this.dgvHieuSuatBan.TabIndex = 7;
            // 
            // lblGrid1
            // 
            this.lblGrid1.AutoSize = true;
            this.lblGrid1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGrid1.Location = new System.Drawing.Point(15, 415);
            this.lblGrid1.Name = "lblGrid1";
            this.lblGrid1.Size = new System.Drawing.Size(316, 19);
            this.lblGrid1.TabIndex = 6;
            this.lblGrid1.Text = "CHI TIẾT HIỆU SUẤT KHAI THÁC TỪNG BÀN BIDA";
            // 
            // chartTyTrongLoaiBan
            // 
            this.chartTyTrongLoaiBan.BackColor = System.Drawing.Color.White;
            chartArea2.Name = "PieArea";
            this.chartTyTrongLoaiBan.ChartAreas.Add(chartArea2);
            legend2.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
            legend2.Name = "Legend";
            this.chartTyTrongLoaiBan.Legends.Add(legend2);
            this.chartTyTrongLoaiBan.Location = new System.Drawing.Point(850, 115);
            this.chartTyTrongLoaiBan.Name = "chartTyTrongLoaiBan";
            this.chartTyTrongLoaiBan.Size = new System.Drawing.Size(445, 290);
            this.chartTyTrongLoaiBan.TabIndex = 5;
            title2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title2.Name = "Title1";
            title2.Text = "TỶ TRỌNG DOANH THU THEO LOẠI BÀN";
            this.chartTyTrongLoaiBan.Titles.Add(title2);
            // 
            // chartDoanhThuNgay
            // 
            this.chartDoanhThuNgay.BackColor = System.Drawing.Color.White;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.Name = "MainArea";
            this.chartDoanhThuNgay.ChartAreas.Add(chartArea1);
            legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Top;
            legend1.Name = "Legend";
            this.chartDoanhThuNgay.Legends.Add(legend1);
            this.chartDoanhThuNgay.Location = new System.Drawing.Point(15, 115);
            this.chartDoanhThuNgay.Name = "chartDoanhThuNgay";
            this.chartDoanhThuNgay.Size = new System.Drawing.Size(820, 290);
            this.chartDoanhThuNgay.TabIndex = 4;
            title1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title1.Name = "Title1";
            title1.Text = "BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)";
            this.chartDoanhThuNgay.Titles.Add(title1);
            // 
            // pnlKpi4
            // 
            this.pnlKpi4.BackColor = System.Drawing.Color.White;
            this.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi4.Controls.Add(this.lblTongLuotKhach);
            this.pnlKpi4.Controls.Add(this.lblKpiTitle4);
            this.pnlKpi4.Location = new System.Drawing.Point(990, 12);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(305, 90);
            this.pnlKpi4.TabIndex = 3;
            // 
            // lblTongLuotKhach
            // 
            this.lblTongLuotKhach.AutoSize = true;
            this.lblTongLuotKhach.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTongLuotKhach.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblTongLuotKhach.Location = new System.Drawing.Point(12, 38);
            this.lblTongLuotKhach.Name = "lblTongLuotKhach";
            this.lblTongLuotKhach.Size = new System.Drawing.Size(113, 30);
            this.lblTongLuotKhach.TabIndex = 1;
            this.lblTongLuotKhach.Text = "0 Hóa đơn";
            // 
            // lblKpiTitle4
            // 
            this.lblKpiTitle4.AutoSize = true;
            this.lblKpiTitle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle4.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTitle4.Location = new System.Drawing.Point(12, 10);
            this.lblKpiTitle4.Name = "lblKpiTitle4";
            this.lblKpiTitle4.Size = new System.Drawing.Size(124, 15);
            this.lblKpiTitle4.TabIndex = 0;
            this.lblKpiTitle4.Text = "TỔNG LƯỢT KHÁCH";
            // 
            // pnlKpi3
            // 
            this.pnlKpi3.BackColor = System.Drawing.Color.White;
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi3.Controls.Add(this.lblDoanhThuDV);
            this.pnlKpi3.Controls.Add(this.lblKpiTitle3);
            this.pnlKpi3.Location = new System.Drawing.Point(665, 12);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(305, 90);
            this.pnlKpi3.TabIndex = 2;
            // 
            // lblDoanhThuDV
            // 
            this.lblDoanhThuDV.AutoSize = true;
            this.lblDoanhThuDV.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuDV.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblDoanhThuDV.Location = new System.Drawing.Point(12, 38);
            this.lblDoanhThuDV.Name = "lblDoanhThuDV";
            this.lblDoanhThuDV.Size = new System.Drawing.Size(44, 30);
            this.lblDoanhThuDV.TabIndex = 1;
            this.lblDoanhThuDV.Text = "0 đ";
            // 
            // lblKpiTitle3
            // 
            this.lblKpiTitle3.AutoSize = true;
            this.lblKpiTitle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle3.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTitle3.Location = new System.Drawing.Point(12, 10);
            this.lblKpiTitle3.Name = "lblKpiTitle3";
            this.lblKpiTitle3.Size = new System.Drawing.Size(132, 15);
            this.lblKpiTitle3.TabIndex = 0;
            this.lblKpiTitle3.Text = "DOANH THU DỊCH VỤ";
            // 
            // pnlKpi2
            // 
            this.pnlKpi2.BackColor = System.Drawing.Color.White;
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi2.Controls.Add(this.lblDoanhThuGio);
            this.pnlKpi2.Controls.Add(this.lblKpiTitle2);
            this.pnlKpi2.Location = new System.Drawing.Point(340, 12);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(305, 90);
            this.pnlKpi2.TabIndex = 1;
            // 
            // lblDoanhThuGio
            // 
            this.lblDoanhThuGio.AutoSize = true;
            this.lblDoanhThuGio.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblDoanhThuGio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.lblDoanhThuGio.Location = new System.Drawing.Point(12, 38);
            this.lblDoanhThuGio.Name = "lblDoanhThuGio";
            this.lblDoanhThuGio.Size = new System.Drawing.Size(44, 30);
            this.lblDoanhThuGio.TabIndex = 1;
            this.lblDoanhThuGio.Text = "0 đ";
            // 
            // lblKpiTitle2
            // 
            this.lblKpiTitle2.AutoSize = true;
            this.lblKpiTitle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle2.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTitle2.Location = new System.Drawing.Point(12, 10);
            this.lblKpiTitle2.Name = "lblKpiTitle2";
            this.lblKpiTitle2.Size = new System.Drawing.Size(134, 15);
            this.lblKpiTitle2.TabIndex = 0;
            this.lblKpiTitle2.Text = "DOANH THU TIỀN GIỜ";
            // 
            // pnlKpi1
            // 
            this.pnlKpi1.BackColor = System.Drawing.Color.White;
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpi1.Controls.Add(this.lblTongDoanhThu);
            this.pnlKpi1.Controls.Add(this.lblKpiTitle1);
            this.pnlKpi1.Location = new System.Drawing.Point(15, 12);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(305, 90);
            this.pnlKpi1.TabIndex = 0;
            // 
            // lblTongDoanhThu
            // 
            this.lblTongDoanhThu.AutoSize = true;
            this.lblTongDoanhThu.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTongDoanhThu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblTongDoanhThu.Location = new System.Drawing.Point(12, 38);
            this.lblTongDoanhThu.Name = "lblTongDoanhThu";
            this.lblTongDoanhThu.Size = new System.Drawing.Size(44, 30);
            this.lblTongDoanhThu.TabIndex = 1;
            this.lblTongDoanhThu.Text = "0 đ";
            // 
            // lblKpiTitle1
            // 
            this.lblKpiTitle1.AutoSize = true;
            this.lblKpiTitle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKpiTitle1.ForeColor = System.Drawing.Color.DimGray;
            this.lblKpiTitle1.Location = new System.Drawing.Point(12, 10);
            this.lblKpiTitle1.Name = "lblKpiTitle1";
            this.lblKpiTitle1.Size = new System.Drawing.Size(113, 15);
            this.lblKpiTitle1.TabIndex = 0;
            this.lblKpiTitle1.Text = "TỔNG DOANH THU";
            // 
            // tabDichVu
            // 
            this.tabDichVu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.tabDichVu.Controls.Add(this.dgvCanhBaoTonKho);
            this.tabDichVu.Controls.Add(this.btnXuatNhapKho);
            this.tabDichVu.Controls.Add(this.lblGrid2);
            this.tabDichVu.Controls.Add(this.chartKhungGio);
            this.tabDichVu.Controls.Add(this.chartTop5DichVu);
            this.tabDichVu.Location = new System.Drawing.Point(4, 26);
            this.tabDichVu.Name = "tabDichVu";
            this.tabDichVu.Padding = new System.Windows.Forms.Padding(10);
            this.tabDichVu.Size = new System.Drawing.Size(1316, 696);
            this.tabDichVu.TabIndex = 1;
            this.tabDichVu.Text = "2. Top Dịch Vụ, Khung Giờ Vàng & Cảnh Báo Tồn Kho";
            // 
            // dgvCanhBaoTonKho
            // 
            this.dgvCanhBaoTonKho.AllowUserToAddRows = false;
            this.dgvCanhBaoTonKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCanhBaoTonKho.BackgroundColor = System.Drawing.Color.White;
            this.dgvCanhBaoTonKho.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCanhBaoTonKho.Location = new System.Drawing.Point(15, 385);
            this.dgvCanhBaoTonKho.Name = "dgvCanhBaoTonKho";
            this.dgvCanhBaoTonKho.ReadOnly = true;
            this.dgvCanhBaoTonKho.RowHeadersVisible = false;
            this.dgvCanhBaoTonKho.Size = new System.Drawing.Size(1280, 295);
            this.dgvCanhBaoTonKho.TabIndex = 4;
            this.dgvCanhBaoTonKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCanhBaoTonKho_CellFormatting);
            // 
            // btnXuatNhapKho
            // 
            this.btnXuatNhapKho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnXuatNhapKho.FlatAppearance.BorderSize = 0;
            this.btnXuatNhapKho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatNhapKho.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnXuatNhapKho.ForeColor = System.Drawing.Color.White;
            this.btnXuatNhapKho.Location = new System.Drawing.Point(1085, 345);
            this.btnXuatNhapKho.Name = "btnXuatNhapKho";
            this.btnXuatNhapKho.Size = new System.Drawing.Size(210, 32);
            this.btnXuatNhapKho.TabIndex = 3;
            this.btnXuatNhapKho.Text = "Xuất Phiếu Nhập Kho (CSV)";
            this.btnXuatNhapKho.UseVisualStyleBackColor = false;
            this.btnXuatNhapKho.Click += new System.EventHandler(this.btnXuatNhapKho_Click);
            // 
            // lblGrid2
            // 
            this.lblGrid2.AutoSize = true;
            this.lblGrid2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblGrid2.ForeColor = System.Drawing.Color.Crimson;
            this.lblGrid2.Location = new System.Drawing.Point(15, 352);
            this.lblGrid2.Name = "lblGrid2";
            this.lblGrid2.Size = new System.Drawing.Size(556, 19);
            this.lblGrid2.TabIndex = 2;
            this.lblGrid2.Text = "DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (Đồ ăn & Đồ uống có TonKho <= 10)";
            // 
            // chartKhungGio
            // 
            this.chartKhungGio.BackColor = System.Drawing.Color.White;
            chartArea4.Name = "HourArea";
            this.chartKhungGio.ChartAreas.Add(chartArea4);
            this.chartKhungGio.Location = new System.Drawing.Point(665, 15);
            this.chartKhungGio.Name = "chartKhungGio";
            this.chartKhungGio.Size = new System.Drawing.Size(630, 320);
            this.chartKhungGio.TabIndex = 1;
            title4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title4.Name = "Title1";
            title4.Text = "PHÂN BỐ LƯỢT KHÁCH THEO KHUNG GIỜ TRONG NGÀY";
            this.chartKhungGio.Titles.Add(title4);
            // 
            // chartTop5DichVu
            // 
            this.chartTop5DichVu.BackColor = System.Drawing.Color.White;
            chartArea3.Name = "BarArea";
            this.chartTop5DichVu.ChartAreas.Add(chartArea3);
            this.chartTop5DichVu.Location = new System.Drawing.Point(15, 15);
            this.chartTop5DichVu.Name = "chartTop5DichVu";
            this.chartTop5DichVu.Size = new System.Drawing.Size(630, 320);
            this.chartTop5DichVu.TabIndex = 0;
            title3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            title3.Name = "Title1";
            title3.Text = "TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT";
            this.chartTop5DichVu.Titles.Add(title3);
            // 
            // frmStatistics
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1324, 781);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlFilter);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billiards Club Management System - Báo Cáo & Thống Kê Kinh Doanh (frmStatistics)";
            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabDoanhThu.ResumeLayout(false);
            this.tabDoanhThu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTyTrongLoaiBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThuNgay)).EndInit();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.tabDichVu.ResumeLayout(false);
            this.tabDichVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoTonKho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartKhungGio)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTop5DichVu)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTu;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDen;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblLoai;
        private System.Windows.Forms.ComboBox cboLoaiBan;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnXuatHieuSuat;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabDoanhThu;
        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpiTitle1;
        private System.Windows.Forms.Label lblTongDoanhThu;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpiTitle2;
        private System.Windows.Forms.Label lblDoanhThuGio;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpiTitle3;
        private System.Windows.Forms.Label lblDoanhThuDV;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpiTitle4;
        private System.Windows.Forms.Label lblTongLuotKhach;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDoanhThuNgay;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTyTrongLoaiBan;
        private System.Windows.Forms.Label lblGrid1;
        private System.Windows.Forms.DataGridView dgvHieuSuatBan;
        private System.Windows.Forms.TabPage tabDichVu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTop5DichVu;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKhungGio;
        private System.Windows.Forms.Label lblGrid2;
        private System.Windows.Forms.Button btnXuatNhapKho;
        private System.Windows.Forms.DataGridView dgvCanhBaoTonKho;
    }
}