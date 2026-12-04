namespace BilliardsClub.GUI
{
    partial class frmMain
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnQuanLyMenu = new System.Windows.Forms.Button();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpSoDo = new System.Windows.Forms.GroupBox();
            this.flpSoDoBan = new System.Windows.Forms.FlowLayoutPanel();
            this.grpNghiepVu = new System.Windows.Forms.GroupBox();
            this.lblTongDichVu = new System.Windows.Forms.Label();
            this.btnXoaMon = new System.Windows.Forms.Button();
            this.btnGiamMon = new System.Windows.Forms.Button();
            this.dgvChiTietHoaDon = new System.Windows.Forms.DataGridView();
            this.colMaDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoaiDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlOrder = new System.Windows.Forms.Panel();
            this.btnThemMon = new System.Windows.Forms.Button();
            this.numSoLuong = new System.Windows.Forms.NumericUpDown();
            this.lblSL = new System.Windows.Forms.Label();
            this.cboDichVu = new System.Windows.Forms.ComboBox();
            this.lblChonMon = new System.Windows.Forms.Label();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.btnThanhToan = new System.Windows.Forms.Button();
            this.btnChuyenBan = new System.Windows.Forms.Button();
            this.cboBanChuyenDen = new System.Windows.Forms.ComboBox();
            this.btnMoBan = new System.Windows.Forms.Button();
            this.lblTienGioTamTinh = new System.Windows.Forms.Label();
            this.lblThoiGianChoi = new System.Windows.Forms.Label();
            this.lblGioBatDau = new System.Windows.Forms.Label();
            this.lblTrangThaiBan = new System.Windows.Forms.Label();
            this.lblBanDangChon = new System.Windows.Forms.Label();
            this.timerDemGio = new System.Windows.Forms.Timer(this.components);
            this.pnlTop.SuspendLayout();
            this.grpSoDo.SuspendLayout();
            this.grpNghiepVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHoaDon)).BeginInit();
            this.pnlOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
            this.pnlInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.pnlTop.Controls.Add(this.btnQuanLyMenu);
            this.pnlTop.Controls.Add(this.btnThongKe);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlTop.Size = new System.Drawing.Size(1304, 55);
            this.pnlTop.TabIndex = 0;
            // 
            // btnQuanLyMenu
            // 
            this.btnQuanLyMenu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuanLyMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnQuanLyMenu.FlatAppearance.BorderSize = 0;
            this.btnQuanLyMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuanLyMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnQuanLyMenu.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyMenu.Location = new System.Drawing.Point(1105, 10);
            this.btnQuanLyMenu.Name = "btnQuanLyMenu";
            this.btnQuanLyMenu.Size = new System.Drawing.Size(175, 35);
            this.btnQuanLyMenu.TabIndex = 2;
            this.btnQuanLyMenu.Text = "Quản Lý Menu & Kho";
            this.btnQuanLyMenu.UseVisualStyleBackColor = false;
            this.btnQuanLyMenu.Click += new System.EventHandler(this.btnQuanLyMenu_Click);
            // 
            // btnThongKe
            // 
            this.btnThongKe.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(185)))), ((int)(((byte)(129)))));
            this.btnThongKe.FlatAppearance.BorderSize = 0;
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(920, 10);
            this.btnThongKe.Name = "btnThongKe";
            this.btnThongKe.Size = new System.Drawing.Size(175, 35);
            this.btnThongKe.TabIndex = 1;
            this.btnThongKe.Text = "Báo Cáo & Thống Kê";
            this.btnThongKe.UseVisualStyleBackColor = false;
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(446, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ CLB BIDA & DỊCH VỤ GIẢI TRÍ";
            // 
            // grpSoDo
            // 
            this.grpSoDo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.grpSoDo.Controls.Add(this.flpSoDoBan);
            this.grpSoDo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpSoDo.Location = new System.Drawing.Point(12, 65);
            this.grpSoDo.Name = "grpSoDo";
            this.grpSoDo.Size = new System.Drawing.Size(650, 645);
            this.grpSoDo.TabIndex = 1;
            this.grpSoDo.TabStop = false;
            this.grpSoDo.Text = "SƠ ĐỒ BÀN BIDA TRỰC QUAN (Xanh: Trống | Đỏ: Đang chơi | Xám: Bảo trì)";
            // 
            // flpSoDoBan
            // 
            this.flpSoDoBan.AutoScroll = true;
            this.flpSoDoBan.BackColor = System.Drawing.Color.White;
            this.flpSoDoBan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpSoDoBan.Location = new System.Drawing.Point(3, 22);
            this.flpSoDoBan.Name = "flpSoDoBan";
            this.flpSoDoBan.Padding = new System.Windows.Forms.Padding(10);
            this.flpSoDoBan.Size = new System.Drawing.Size(644, 620);
            this.flpSoDoBan.TabIndex = 0;
            // 
            // grpNghiepVu
            // 
            this.grpNghiepVu.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpNghiepVu.Controls.Add(this.lblTongDichVu);
            this.grpNghiepVu.Controls.Add(this.btnXoaMon);
            this.grpNghiepVu.Controls.Add(this.btnGiamMon);
            this.grpNghiepVu.Controls.Add(this.dgvChiTietHoaDon);
            this.grpNghiepVu.Controls.Add(this.pnlOrder);
            this.grpNghiepVu.Controls.Add(this.pnlInfo);
            this.grpNghiepVu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpNghiepVu.Location = new System.Drawing.Point(675, 65);
            this.grpNghiepVu.Name = "grpNghiepVu";
            this.grpNghiepVu.Size = new System.Drawing.Size(615, 645);
            this.grpNghiepVu.TabIndex = 2;
            this.grpNghiepVu.TabStop = false;
            this.grpNghiepVu.Text = "THÔNG TIN BÀN & GỌI DỊCH VỤ ĐI KÈM";
            // 
            // lblTongDichVu
            // 
            this.lblTongDichVu.AutoSize = true;
            this.lblTongDichVu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTongDichVu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblTongDichVu.Location = new System.Drawing.Point(340, 598);
            this.lblTongDichVu.Name = "lblTongDichVu";
            this.lblTongDichVu.Size = new System.Drawing.Size(173, 20);
            this.lblTongDichVu.TabIndex = 5;
            this.lblTongDichVu.Text = "Tổng tiền dịch vụ: 0 đ";
            // 
            // btnXoaMon
            // 
            this.btnXoaMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.btnXoaMon.Enabled = false;
            this.btnXoaMon.FlatAppearance.BorderSize = 0;
            this.btnXoaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXoaMon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnXoaMon.ForeColor = System.Drawing.Color.White;
            this.btnXoaMon.Location = new System.Drawing.Point(140, 592);
            this.btnXoaMon.Name = "btnXoaMon";
            this.btnXoaMon.Size = new System.Drawing.Size(110, 35);
            this.btnXoaMon.TabIndex = 4;
            this.btnXoaMon.Text = "Xóa Món";
            this.btnXoaMon.UseVisualStyleBackColor = false;
            this.btnXoaMon.Click += new System.EventHandler(this.BtnXoaMon_Click);
            // 
            // btnGiamMon
            // 
            this.btnGiamMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnGiamMon.Enabled = false;
            this.btnGiamMon.FlatAppearance.BorderSize = 0;
            this.btnGiamMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiamMon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnGiamMon.ForeColor = System.Drawing.Color.White;
            this.btnGiamMon.Location = new System.Drawing.Point(12, 592);
            this.btnGiamMon.Name = "btnGiamMon";
            this.btnGiamMon.Size = new System.Drawing.Size(120, 35);
            this.btnGiamMon.TabIndex = 3;
            this.btnGiamMon.Text = "- Giảm 1 SL";
            this.btnGiamMon.UseVisualStyleBackColor = false;
            this.btnGiamMon.Click += new System.EventHandler(this.BtnGiamMon_Click);
            // 
            // dgvChiTietHoaDon
            // 
            this.dgvChiTietHoaDon.AllowUserToAddRows = false;
            this.dgvChiTietHoaDon.AutoGenerateColumns = false;
            this.dgvChiTietHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTietHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChiTietHoaDon.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMaDV,
            this.colTenDV,
            this.colLoaiDV,
            this.colSoLuong,
            this.colDonGia,
            this.colThanhTien});
            this.dgvChiTietHoaDon.Location = new System.Drawing.Point(12, 276);
            this.dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            this.dgvChiTietHoaDon.ReadOnly = true;
            this.dgvChiTietHoaDon.RowHeadersVisible = false;
            this.dgvChiTietHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChiTietHoaDon.Size = new System.Drawing.Size(590, 305);
            this.dgvChiTietHoaDon.TabIndex = 2;
            // 
            // colMaDV
            // 
            this.colMaDV.DataPropertyName = "MaDV";
            this.colMaDV.FillWeight = 12F;
            this.colMaDV.HeaderText = "Mã DV";
            this.colMaDV.Name = "colMaDV";
            this.colMaDV.ReadOnly = true;
            // 
            // colTenDV
            // 
            this.colTenDV.DataPropertyName = "TenDV";
            this.colTenDV.FillWeight = 36F;
            this.colTenDV.HeaderText = "Tên Dịch Vụ";
            this.colTenDV.Name = "colTenDV";
            this.colTenDV.ReadOnly = true;
            // 
            // colLoaiDV
            // 
            this.colLoaiDV.DataPropertyName = "LoaiDV";
            this.colLoaiDV.FillWeight = 16F;
            this.colLoaiDV.HeaderText = "Loại";
            this.colLoaiDV.Name = "colLoaiDV";
            this.colLoaiDV.ReadOnly = true;
            // 
            // colSoLuong
            // 
            this.colSoLuong.DataPropertyName = "SoLuong";
            this.colSoLuong.FillWeight = 10F;
            this.colSoLuong.HeaderText = "SL";
            this.colSoLuong.Name = "colSoLuong";
            this.colSoLuong.ReadOnly = true;
            // 
            // colDonGia
            // 
            this.colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle1.Format = "N0";
            this.colDonGia.DefaultCellStyle = dataGridViewCellStyle1;
            this.colDonGia.FillWeight = 13F;
            this.colDonGia.HeaderText = "Đơn Giá";
            this.colDonGia.Name = "colDonGia";
            this.colDonGia.ReadOnly = true;
            // 
            // colThanhTien
            // 
            this.colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle2.Format = "N0";
            this.colThanhTien.DefaultCellStyle = dataGridViewCellStyle2;
            this.colThanhTien.FillWeight = 18F;
            this.colThanhTien.HeaderText = "Thành Tiền";
            this.colThanhTien.Name = "colThanhTien";
            this.colThanhTien.ReadOnly = true;
            // 
            // pnlOrder
            // 
            this.pnlOrder.BackColor = System.Drawing.Color.White;
            this.pnlOrder.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrder.Controls.Add(this.btnThemMon);
            this.pnlOrder.Controls.Add(this.numSoLuong);
            this.pnlOrder.Controls.Add(this.lblSL);
            this.pnlOrder.Controls.Add(this.cboDichVu);
            this.pnlOrder.Controls.Add(this.lblChonMon);
            this.pnlOrder.Location = new System.Drawing.Point(12, 182);
            this.pnlOrder.Name = "pnlOrder";
            this.pnlOrder.Size = new System.Drawing.Size(590, 85);
            this.pnlOrder.TabIndex = 1;
            // 
            // btnThemMon
            // 
            this.btnThemMon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnThemMon.Enabled = false;
            this.btnThemMon.FlatAppearance.BorderSize = 0;
            this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemMon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemMon.ForeColor = System.Drawing.Color.White;
            this.btnThemMon.Location = new System.Drawing.Point(450, 36);
            this.btnThemMon.Name = "btnThemMon";
            this.btnThemMon.Size = new System.Drawing.Size(125, 34);
            this.btnThemMon.TabIndex = 4;
            this.btnThemMon.Text = "+ Thêm Món";
            this.btnThemMon.UseVisualStyleBackColor = false;
            this.btnThemMon.Click += new System.EventHandler(this.BtnThemMon_Click);
            // 
            // numSoLuong
            // 
            this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSoLuong.Location = new System.Drawing.Point(362, 39);
            this.numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numSoLuong.Name = "numSoLuong";
            this.numSoLuong.Size = new System.Drawing.Size(75, 24);
            this.numSoLuong.TabIndex = 3;
            this.numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSL
            // 
            this.lblSL.AutoSize = true;
            this.lblSL.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSL.Location = new System.Drawing.Point(362, 12);
            this.lblSL.Name = "lblSL";
            this.lblSL.Size = new System.Drawing.Size(65, 17);
            this.lblSL.TabIndex = 2;
            this.lblSL.Text = "Số lượng:";
            // 
            // cboDichVu
            // 
            this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDichVu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDichVu.FormattingEnabled = true;
            this.cboDichVu.Location = new System.Drawing.Point(12, 38);
            this.cboDichVu.Name = "cboDichVu";
            this.cboDichVu.Size = new System.Drawing.Size(340, 24);
            this.cboDichVu.TabIndex = 1;
            // 
            // lblChonMon
            // 
            this.lblChonMon.AutoSize = true;
            this.lblChonMon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblChonMon.Location = new System.Drawing.Point(12, 12);
            this.lblChonMon.Name = "lblChonMon";
            this.lblChonMon.Size = new System.Drawing.Size(119, 17);
            this.lblChonMon.TabIndex = 0;
            this.lblChonMon.Text = "Dịch vụ / Đồ uống:";
            // 
            // pnlInfo
            // 
            this.pnlInfo.BackColor = System.Drawing.Color.White;
            this.pnlInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInfo.Controls.Add(this.btnThanhToan);
            this.pnlInfo.Controls.Add(this.btnChuyenBan);
            this.pnlInfo.Controls.Add(this.cboBanChuyenDen);
            this.pnlInfo.Controls.Add(this.btnMoBan);
            this.pnlInfo.Controls.Add(this.lblTienGioTamTinh);
            this.pnlInfo.Controls.Add(this.lblThoiGianChoi);
            this.pnlInfo.Controls.Add(this.lblGioBatDau);
            this.pnlInfo.Controls.Add(this.lblTrangThaiBan);
            this.pnlInfo.Controls.Add(this.lblBanDangChon);
            this.pnlInfo.Location = new System.Drawing.Point(12, 28);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(590, 145);
            this.pnlInfo.TabIndex = 0;
            // 
            // btnThanhToan
            // 
            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnThanhToan.Enabled = false;
            this.btnThanhToan.FlatAppearance.BorderSize = 0;
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(433, 98);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(145, 34);
            this.btnThanhToan.TabIndex = 8;
            this.btnThanhToan.Text = "Thanh Toán";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.BtnThanhToan_Click);
            // 
            // btnChuyenBan
            // 
            this.btnChuyenBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnChuyenBan.Enabled = false;
            this.btnChuyenBan.FlatAppearance.BorderSize = 0;
            this.btnChuyenBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChuyenBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnChuyenBan.ForeColor = System.Drawing.Color.White;
            this.btnChuyenBan.Location = new System.Drawing.Point(308, 98);
            this.btnChuyenBan.Name = "btnChuyenBan";
            this.btnChuyenBan.Size = new System.Drawing.Size(115, 34);
            this.btnChuyenBan.TabIndex = 7;
            this.btnChuyenBan.Text = "Chuyển Bàn";
            this.btnChuyenBan.UseVisualStyleBackColor = false;
            this.btnChuyenBan.Click += new System.EventHandler(this.BtnChuyenBan_Click);
            // 
            // cboBanChuyenDen
            // 
            this.cboBanChuyenDen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBanChuyenDen.Enabled = false;
            this.cboBanChuyenDen.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboBanChuyenDen.FormattingEnabled = true;
            this.cboBanChuyenDen.Location = new System.Drawing.Point(135, 101);
            this.cboBanChuyenDen.Name = "cboBanChuyenDen";
            this.cboBanChuyenDen.Size = new System.Drawing.Size(165, 24);
            this.cboBanChuyenDen.TabIndex = 6;
            // 
            // btnMoBan
            // 
            this.btnMoBan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnMoBan.Enabled = false;
            this.btnMoBan.FlatAppearance.BorderSize = 0;
            this.btnMoBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMoBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnMoBan.ForeColor = System.Drawing.Color.White;
            this.btnMoBan.Location = new System.Drawing.Point(12, 98);
            this.btnMoBan.Name = "btnMoBan";
            this.btnMoBan.Size = new System.Drawing.Size(110, 34);
            this.btnMoBan.TabIndex = 5;
            this.btnMoBan.Text = "Mở Bàn";
            this.btnMoBan.UseVisualStyleBackColor = false;
            this.btnMoBan.Click += new System.EventHandler(this.BtnMoBan_Click);
            // 
            // lblTienGioTamTinh
            // 
            this.lblTienGioTamTinh.AutoSize = true;
            this.lblTienGioTamTinh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTienGioTamTinh.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTienGioTamTinh.Location = new System.Drawing.Point(300, 63);
            this.lblTienGioTamTinh.Name = "lblTienGioTamTinh";
            this.lblTienGioTamTinh.Size = new System.Drawing.Size(145, 17);
            this.lblTienGioTamTinh.TabIndex = 4;
            this.lblTienGioTamTinh.Text = "Tiền giờ tạm tính: 0 đ";
            // 
            // lblThoiGianChoi
            // 
            this.lblThoiGianChoi.AutoSize = true;
            this.lblThoiGianChoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblThoiGianChoi.ForeColor = System.Drawing.Color.Crimson;
            this.lblThoiGianChoi.Location = new System.Drawing.Point(300, 38);
            this.lblThoiGianChoi.Name = "lblThoiGianChoi";
            this.lblThoiGianChoi.Size = new System.Drawing.Size(184, 17);
            this.lblThoiGianChoi.TabIndex = 3;
            this.lblThoiGianChoi.Text = "Thời gian đã chơi: 00:00:00";
            // 
            // lblGioBatDau
            // 
            this.lblGioBatDau.AutoSize = true;
            this.lblGioBatDau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGioBatDau.Location = new System.Drawing.Point(12, 63);
            this.lblGioBatDau.Name = "lblGioBatDau";
            this.lblGioBatDau.Size = new System.Drawing.Size(102, 17);
            this.lblGioBatDau.TabIndex = 2;
            this.lblGioBatDau.Text = "Giờ bắt đầu: ---";
            // 
            // lblTrangThaiBan
            // 
            this.lblTrangThaiBan.AutoSize = true;
            this.lblTrangThaiBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblTrangThaiBan.Location = new System.Drawing.Point(12, 38);
            this.lblTrangThaiBan.Name = "lblTrangThaiBan";
            this.lblTrangThaiBan.Size = new System.Drawing.Size(92, 17);
            this.lblTrangThaiBan.TabIndex = 1;
            this.lblTrangThaiBan.Text = "Trạng thái: ---";
            // 
            // lblBanDangChon
            // 
            this.lblBanDangChon.AutoSize = true;
            this.lblBanDangChon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBanDangChon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblBanDangChon.Location = new System.Drawing.Point(12, 10);
            this.lblBanDangChon.Name = "lblBanDangChon";
            this.lblBanDangChon.Size = new System.Drawing.Size(230, 20);
            this.lblBanDangChon.TabIndex = 0;
            this.lblBanDangChon.Text = "Bàn đang chọn: Chưa chọn bàn";
            // 
            // timerDemGio
            // 
            this.timerDemGio.Enabled = true;
            this.timerDemGio.Interval = 1000;
            this.timerDemGio.Tick += new System.EventHandler(this.TimerDemGio_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1304, 721);
            this.Controls.Add(this.grpNghiepVu);
            this.Controls.Add(this.grpSoDo);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Billiards Club Management System - Quản Lý Bàn & Dịch Vụ";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.grpSoDo.ResumeLayout(false);
            this.grpNghiepVu.ResumeLayout(false);
            this.grpNghiepVu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHoaDon)).EndInit();
            this.pnlOrder.ResumeLayout(false);
            this.pnlOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Button btnQuanLyMenu;
        private System.Windows.Forms.GroupBox grpSoDo;
        private System.Windows.Forms.FlowLayoutPanel flpSoDoBan;
        private System.Windows.Forms.GroupBox grpNghiepVu;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblBanDangChon;
        private System.Windows.Forms.Label lblTrangThaiBan;
        private System.Windows.Forms.Label lblGioBatDau;
        private System.Windows.Forms.Label lblThoiGianChoi;
        private System.Windows.Forms.Label lblTienGioTamTinh;
        private System.Windows.Forms.Button btnMoBan;
        private System.Windows.Forms.ComboBox cboBanChuyenDen;
        private System.Windows.Forms.Button btnChuyenBan;
        private System.Windows.Forms.Button btnThanhToan;
        private System.Windows.Forms.Panel pnlOrder;
        private System.Windows.Forms.Label lblChonMon;
        private System.Windows.Forms.ComboBox cboDichVu;
        private System.Windows.Forms.Label lblSL;
        private System.Windows.Forms.NumericUpDown numSoLuong;
        private System.Windows.Forms.Button btnThemMon;
        private System.Windows.Forms.DataGridView dgvChiTietHoaDon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiDV;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
        private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
        private System.Windows.Forms.Button btnGiamMon;
        private System.Windows.Forms.Button btnXoaMon;
        private System.Windows.Forms.Label lblTongDichVu;
        private System.Windows.Forms.Timer timerDemGio;
    }
}