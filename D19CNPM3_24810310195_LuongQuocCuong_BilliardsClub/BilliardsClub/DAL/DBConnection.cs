using System.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public class DBConnection
    {
        private static readonly string ConnectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}