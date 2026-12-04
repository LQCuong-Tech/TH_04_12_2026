using System;
using System.Data;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan) => _dal.GetHoaDonChuaThanhToan(maBan);

        public int MoBanMoi(int maBan) => _dal.MoBanMoi(maBan);

        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            if (maBanCu == maBanMoi)
                throw new Exception("Bàn chuyển đến phải khác bàn hiện tại!");
            return _dal.ChuyenBan(maHD, maBanCu, maBanMoi);
        }

        public DataTable GetChiTietHoaDonDisconnected(int maHD) => _dal.GetChiTietHoaDonDisconnected(maHD);

        public void DongBoChiTietHoaDon(DataTable dtChiTiet) => _dal.DongBoChiTietHoaDon(dtChiTiet);

        // Tính tiền giờ chơi làm tròn theo block 15 phút (tối thiểu 15 phút = 0.25 giờ)
        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, out double tongPhut, out decimal soGioLamTron)
        {
            tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut < 0) tongPhut = 0;

            int soBlock15Phut = (int)Math.Ceiling(tongPhut / 15.0);
            if (soBlock15Phut < 1) soBlock15Phut = 1;

            soGioLamTron = soBlock15Phut * 0.25m;
            return Math.Round(soGioLamTron * giaTheoGio, 0);
        }

        public decimal TinhTongTienDichVu(DataTable dtChiTiet)
        {
            decimal tong = 0;
            if (dtChiTiet == null) return 0;

            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                {
                    tong += Convert.ToDecimal(row["ThanhTien"]);
                }
            }
            return tong;
        }

        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (giamGia < 0)
                throw new Exception("Số tiền giảm giá không hợp lệ!");
            if (giamGia > (tienGioChoi + tienDichVu))
                throw new Exception("Tiền giảm giá không được lớn hơn tổng tiền hóa đơn!");

            return _dal.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
        }
    }
}