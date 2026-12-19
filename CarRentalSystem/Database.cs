using System.Data;
using System.Data.SqlClient;

namespace CarRentalSystem
{
    public static class Database
    {
        private static readonly string connStr =
            @"Server=localhost;Database=CarRentalDB;Trusted_Connection=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }

        
        public static DataTable GetTable(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddRange(ps);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

     
        public static int Execute(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(ps);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}