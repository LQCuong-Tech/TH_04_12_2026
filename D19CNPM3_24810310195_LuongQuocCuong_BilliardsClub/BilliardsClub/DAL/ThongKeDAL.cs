using System;
using System.Data;
using System.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class ThongKeDAL
    {
        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            string query = @"SELECT CAST(hd.GioKetThuc AS DATE) AS Ngay,
                                    COUNT(hd.MaHD) AS SoHoaDon,
                                    SUM(hd.TienGioChoi) AS TienGio,
                                    SUM(hd.TienDichVu) AS TienDichVu,
                                    SUM(hd.GiamGia) AS GiamGia,
                                    SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia) AS TongDoanhThu
                             FROM HoaDon hd
                             INNER JOIN BanBida b ON hd.MaBan = b.MaBan
                             WHERE hd.TrangThai = 1
                               AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                               AND (@LoaiBan = N'Tất cả bàn' OR b.LoaiBan = @LoaiBan)
                             GROUP BY CAST(hd.GioKetThuc AS DATE)
                             ORDER BY Ngay ASC";

            return ExecuteQuery(query, tuNgay, denNgay, loaiBan);
        }

        public DataTable GetTyTrongTheoLoaiBan(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT b.LoaiBan,
                                    COUNT(DISTINCT b.MaBan) AS SoBan,
                                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS DoanhThu
                             FROM BanBida b
                             LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan
                                  AND hd.TrangThai = 1
                                  AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY b.LoaiBan";

            return ExecuteQuery(query, tuNgay, denNgay, null);
        }

        public DataTable GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            string query = @"SELECT b.MaBan,
                                    b.TenBan,
                                    b.LoaiBan,
                                    COUNT(hd.MaHD) AS SoLuotMo,
                                    CAST(ISNULL(SUM(DATEDIFF(MINUTE, hd.GioBatDau, hd.GioKetThuc) / 60.0), 0) AS DECIMAL(10,1)) AS TongGioChoi,
                                    ISNULL(SUM(hd.TienGioChoi), 0) AS DoanhThuGio,
                                    ISNULL(SUM(hd.TienDichVu), 0) AS DoanhThuDichVu,
                                    ISNULL(SUM(hd.TienGioChoi + hd.TienDichVu - hd.GiamGia), 0) AS TongCong
                             FROM BanBida b
                             LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan
                                  AND hd.TrangThai = 1
                                  AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             WHERE (@LoaiBan = N'Tất cả bàn' OR b.LoaiBan = @LoaiBan)
                             GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                             ORDER BY TongCong DESC";

            return ExecuteQuery(query, tuNgay, denNgay, loaiBan);
        }

        public DataTable GetKhungGioVang(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT KhungGio, COUNT(*) AS SoLuotMo
                             FROM (
                                 SELECT CASE
                                     WHEN DATEPART(HOUR, GioBatDau) >= 8 AND DATEPART(HOUR, GioBatDau) < 12 THEN N'08h - 12h (Sáng)'
                                     WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'12h - 18h (Chiều)'
                                     WHEN DATEPART(HOUR, GioBatDau) >= 18 AND DATEPART(HOUR, GioBatDau) <= 23 THEN N'18h - 24h (Tối)'
                                     ELSE N'00h - 08h (Đêm)'
                                 END AS KhungGio
                                 FROM HoaDon
                                 WHERE TrangThai = 1
                                   AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             ) AS T
                             GROUP BY KhungGio
                             ORDER BY KhungGio ASC";

            return ExecuteQuery(query, tuNgay, denNgay, null);
        }

        public DataTable GetTop5DichVu(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT TOP 5 m.TenDV,
                                    SUM(ct.SoLuong) AS TongSoLuong,
                                    SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                             FROM ChiTietHoaDon ct
                             INNER JOIN HoaDon hd ON ct.MaHD = hd.MaHD
                             INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                             WHERE hd.TrangThai = 1
                               AND CAST(hd.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY m.TenDV
                             ORDER BY TongSoLuong DESC, TongDoanhThu DESC";

            return ExecuteQuery(query, tuNgay, denNgay, null);
        }

        public DataTable GetCanhBaoTonKho()
        {
            string query = @"SELECT MaDV,
                                    TenDV,
                                    LoaiDV,
                                    DonGia,
                                    TonKho,
                                    10 AS DinhMucToiThieu,
                                    CASE
                                        WHEN TonKho <= 5 THEN N'NGUY HIỂM - CẦN NHẬP GẤP'
                                        ELSE N'SẮP HẾT HÀNG'
                                    END AS TrangThaiCanhBao
                             FROM MenuDichVu
                             WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= 10
                             ORDER BY TonKho ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private DataTable ExecuteQuery(string query, DateTime tuNgay, DateTime denNgay, string loaiBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                if (loaiBan != null)
                    da.SelectCommand.Parameters.AddWithValue("@LoaiBan", loaiBan);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}