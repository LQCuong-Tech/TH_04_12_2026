using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using BilliardsClub.DTO;

namespace BilliardsClub.DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetDanhSachMenu()
        {
            List<MenuDichVuDTO> list = new List<MenuDichVuDTO>();
            string query = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu ORDER BY LoaiDV, TenDV";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MenuDichVuDTO
                        {
                            MaDV = Convert.ToInt32(reader["MaDV"]),
                            TenDV = reader["TenDV"].ToString(),
                            LoaiDV = reader["LoaiDV"].ToString(),
                            DonGia = Convert.ToDecimal(reader["DonGia"]),
                            TonKho = Convert.ToInt32(reader["TonKho"])
                        });
                    }
                }
            }
            return list;
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            string query = "INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatDichVu(MenuDichVuDTO dv)
        {
            string query = "UPDATE MenuDichVu SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", dv.MaDV);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDichVu(int maDV)
        {
            string query = "DELETE FROM MenuDichVu WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}