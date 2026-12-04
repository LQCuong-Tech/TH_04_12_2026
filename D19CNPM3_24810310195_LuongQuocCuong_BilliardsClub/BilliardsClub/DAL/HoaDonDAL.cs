using System;
using System.Data;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan)
        {
            string query = "SELECT TOP 1 MaHD, MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai " +
                           "FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = 0 ORDER BY MaHD DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = Convert.ToInt32(reader["MaHD"]),
                            MaBan = Convert.ToInt32(reader["MaBan"]),
                            GioBatDau = Convert.ToDateTime(reader["GioBatDau"]),
                            GioKetThuc = reader["GioKetThuc"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["GioKetThuc"]),
                            TienGioChoi = Convert.ToDecimal(reader["TienGioChoi"]),
                            TienDichVu = Convert.ToDecimal(reader["TienDichVu"]),
                            GiamGia = Convert.ToDecimal(reader["GiamGia"]),
                            TrangThai = Convert.ToBoolean(reader["TrangThai"])
                        };
                    }
                }
            }
            return null;
        }

        // Mở bàn mới bằng SqlTransaction (Tạo HoaDon + Đổi trạng thái BanBida)
        public int MoBanMoi(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlInsertHD = @"INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai)
                                           OUTPUT INSERTED.MaHD
                                           VALUES (@MaBan, GETDATE(), 0)";
                    SqlCommand cmdHD = new SqlCommand(sqlInsertHD, conn, tran);
                    cmdHD.Parameters.AddWithValue("@MaBan", maBan);
                    int newMaHD = Convert.ToInt32(cmdHD.ExecuteScalar());

                    string sqlUpdateBan = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan AND TrangThai = N'Trống'";
                    SqlCommand cmdBan = new SqlCommand(sqlUpdateBan, conn, tran);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    int rows = cmdBan.ExecuteNonQuery();

                    if (rows == 0)
                        throw new Exception("Bàn không ở trạng thái Trống, không thể mở!");

                    tran.Commit();
                    return newMaHD;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // Chuyển bàn bằng SqlTransaction
        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmd1 = new SqlCommand("UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD AND TrangThai = 0", conn, tran);
                    cmd1.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmd1.Parameters.AddWithValue("@MaHD", maHD);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand("UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu", conn, tran);
                    cmd2.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmd2.ExecuteNonQuery();

                    SqlCommand cmd3 = new SqlCommand("UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi", conn, tran);
                    cmd3.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        // MÔ HÌNH NGẮT KẾT NỐI: Nạp ChiTietHoaDon vào DataTable bằng SqlDataAdapter
        public DataTable GetChiTietHoaDonDisconnected(int maHD)
        {
            string query = @"SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia,
                                    (ct.SoLuong * ct.DonGia) AS ThanhTien
                             FROM ChiTietHoaDon ct
                             INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                             WHERE ct.MaHD = @MaHD";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // Đồng bộ DataTable (Added / Modified / Deleted) xuống SQL Server qua SqlDataAdapter
        public void DongBoChiTietHoaDon(DataTable dtChiTiet)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter())
            {
                adapter.InsertCommand = new SqlCommand(
                    "INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)", conn);
                adapter.InsertCommand.Parameters.Add("@MaHD", SqlDbType.Int, 4, "MaHD");
                adapter.InsertCommand.Parameters.Add("@MaDV", SqlDbType.Int, 4, "MaDV");
                adapter.InsertCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 4, "SoLuong");
                adapter.InsertCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 18, "DonGia");

                adapter.UpdateCommand = new SqlCommand(
                    "UPDATE ChiTietHoaDon SET SoLuong = @SoLuong, DonGia = @DonGia WHERE MaHD = @MaHD AND MaDV = @MaDV", conn);
                adapter.UpdateCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 4, "SoLuong");
                adapter.UpdateCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 18, "DonGia");
                adapter.UpdateCommand.Parameters.Add("@MaHD", SqlDbType.Int, 4, "MaHD").SourceVersion = DataRowVersion.Original;
                adapter.UpdateCommand.Parameters.Add("@MaDV", SqlDbType.Int, 4, "MaDV").SourceVersion = DataRowVersion.Original;

                adapter.DeleteCommand = new SqlCommand(
                    "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV", conn);
                adapter.DeleteCommand.Parameters.Add("@MaHD", SqlDbType.Int, 4, "MaHD").SourceVersion = DataRowVersion.Original;
                adapter.DeleteCommand.Parameters.Add("@MaDV", SqlDbType.Int, 4, "MaDV").SourceVersion = DataRowVersion.Original;

                adapter.Update(dtChiTiet);
            }
        }

        // THANH TOÁN HÓA ĐƠN BẰNG SqlTransaction (Đảm bảo toàn vẹn dữ liệu & kho hàng)
        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    // Bước 1: Cập nhật hóa đơn sang TrangThai = 1 (Đã thanh toán)
                    string sqlUpdateHD = @"UPDATE HoaDon
                                           SET GioKetThuc = @GioKetThuc,
                                               TienGioChoi = @TienGioChoi,
                                               TienDichVu = @TienDichVu,
                                               GiamGia = @GiamGia,
                                               TrangThai = 1
                                           WHERE MaHD = @MaHD AND TrangThai = 0";
                    SqlCommand cmdHD = new SqlCommand(sqlUpdateHD, conn, tran);
                    cmdHD.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                    cmdHD.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                    cmdHD.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                    cmdHD.Parameters.AddWithValue("@GiamGia", giamGia);
                    cmdHD.Parameters.AddWithValue("@MaHD", maHD);

                    if (cmdHD.ExecuteNonQuery() == 0)
                        throw new Exception("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");

                    // Bước 2: Lấy chi tiết hóa đơn và trừ TonKho (bỏ qua nhóm 'Phụ kiện')
                    string sqlGetCT = @"SELECT ct.MaDV, ct.SoLuong, m.LoaiDV, m.TenDV
                                        FROM ChiTietHoaDon ct
                                        INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                                        WHERE ct.MaHD = @MaHD";
                    DataTable dtItems = new DataTable();
                    using (SqlCommand cmdCT = new SqlCommand(sqlGetCT, conn, tran))
                    {
                        cmdCT.Parameters.AddWithValue("@MaHD", maHD);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmdCT))
                        {
                            da.Fill(dtItems);
                        }
                    }

                    foreach (DataRow row in dtItems.Rows)
                    {
                        string loaiDV = row["LoaiDV"].ToString();
                        if (!loaiDV.Equals("Phụ kiện", StringComparison.OrdinalIgnoreCase))
                        {
                            int maDV = Convert.ToInt32(row["MaDV"]);
                            int soLuong = Convert.ToInt32(row["SoLuong"]);
                            string tenDV = row["TenDV"].ToString();

                            string sqlTruKho = @"UPDATE MenuDichVu
                                                 SET TonKho = TonKho - @SoLuong
                                                 WHERE MaDV = @MaDV AND TonKho >= @SoLuong";
                            SqlCommand cmdKho = new SqlCommand(sqlTruKho, conn, tran);
                            cmdKho.Parameters.AddWithValue("@SoLuong", soLuong);
                            cmdKho.Parameters.AddWithValue("@MaDV", maDV);

                            if (cmdKho.ExecuteNonQuery() == 0)
                                throw new Exception($"Mặt hàng '{tenDV}' không đủ tồn kho để xuất hóa đơn!");
                        }
                    }

                    // Bước 3: Cập nhật trạng thái bàn về 'Trống'
                    string sqlUpdateBan = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                    SqlCommand cmdBan = new SqlCommand(sqlUpdateBan, conn, tran);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    // Bước 4: Commit giao dịch
                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}