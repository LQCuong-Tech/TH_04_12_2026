using System;
using System.Data;
using System.IO;
using System.Text;
using BilliardsClub.DAL;

namespace BilliardsClub.BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay, string loaiBan)
            => _dal.GetDoanhThuTheoNgay(tuNgay, denNgay, loaiBan);

        public DataTable GetTyTrongTheoLoaiBan(DateTime tuNgay, DateTime denNgay)
            => _dal.GetTyTrongTheoLoaiBan(tuNgay, denNgay);

        public DataTable GetHieuSuatTungBan(DateTime tuNgay, DateTime denNgay, string loaiBan)
            => _dal.GetHieuSuatTungBan(tuNgay, denNgay, loaiBan);

        public DataTable GetKhungGioVang(DateTime tuNgay, DateTime denNgay)
            => _dal.GetKhungGioVang(tuNgay, denNgay);

        public DataTable GetTop5DichVu(DateTime tuNgay, DateTime denNgay)
            => _dal.GetTop5DichVu(tuNgay, denNgay);

        public DataTable GetCanhBaoTonKho()
            => _dal.GetCanhBaoTonKho();

        public void XuatDataTableRaCSV(DataTable dt, string filePath)
        {
            StringBuilder sb = new StringBuilder();

            // Tiêu đề cột
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                sb.Append($"\"{dt.Columns[i].ColumnName}\"");
                if (i < dt.Columns.Count - 1) sb.Append(",");
            }
            sb.AppendLine();

            // Dữ liệu từng dòng
            foreach (DataRow row in dt.Rows)
            {
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    string val = row[i]?.ToString().Replace("\"", "\"\"") ?? "";
                    sb.Append($"\"{val}\"");
                    if (i < dt.Columns.Count - 1) sb.Append(",");
                }
                sb.AppendLine();
            }

            File.WriteAllText(filePath, sb.ToString(), Encoding.UTF8);
        }
    }
}