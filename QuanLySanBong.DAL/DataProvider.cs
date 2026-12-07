using System;
using System.Data;
using Microsoft.Data.SqlClient; // NuGet: Microsoft.Data.SqlClient

namespace QuanLySanBong.DAL
{
    /// <summary>
    /// Lớp duy nhất mở kết nối tới SQL Server. Mỗi lệnh mở 1 kết nối mới trong khối using
    /// (ADO.NET tự dùng connection pool nên việc này rẻ) và đóng ngay khi xong.
    /// </summary>
    public class DataProvider
    {
        private const string connectionSTR = @"Server=tcp:southcaodangdulich.database.windows.net,1433;Initial Catalog=southatcaodangdulich;User ID=PhamPhucQuyet;Password=MatKhauMoiManh#2026;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;";//@"Server=.;Database=QuanLySanBong;Trusted_Connection=True;TrustServerCertificate=True;";

        // Thời gian tối đa (giây) cho 1 câu lệnh
        private const int COMMAND_TIMEOUT = 30;

        // Azure SQL serverless tự "ngủ" khi không dùng; lần kết nối đầu báo lỗi 40613
        // "Database is not currently available". Thử lại vài lần để chờ DB thức dậy.
        private static readonly SqlRetryLogicBaseProvider retryProvider =
            SqlConfigurableRetryFactory.CreateExponentialRetryProvider(new SqlRetryLogicOption
            {
                NumberOfTries = 5,
                DeltaTime = TimeSpan.FromSeconds(2),
                MaxTimeInterval = TimeSpan.FromSeconds(20),
                TransientErrors = new[] { 40613, 40197, 40501, 49918, 49919, 49920, 4060, 4221, 233, 64, 10053, 10054, 10060 }
            });

        private static readonly DataProvider instance = new DataProvider();
        public static DataProvider Instance => instance;

        private DataProvider() { }

        private static SqlConnection MoKetNoi()
        {
            var connection = new SqlConnection(connectionSTR) { RetryLogicProvider = retryProvider };
            connection.Open();
            return connection;
        }

        private static SqlCommand TaoLenh(SqlConnection connection, string query, SqlParameter[]? parameters)
        {
            var command = new SqlCommand(query, connection) { CommandTimeout = COMMAND_TIMEOUT };
            if (parameters != null)
                command.Parameters.AddRange(parameters);
            return command;
        }

        // SELECT -> DataTable
        public DataTable ExecuteQuery(string query, SqlParameter[]? parameters = null)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = MoKetNoi())
            using (SqlCommand command = TaoLenh(connection, query, parameters))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                adapter.Fill(data);
            }
            return data;
        }

        // INSERT, UPDATE, DELETE -> số dòng bị ảnh hưởng
        public int ExecuteNonQuery(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = MoKetNoi())
            using (SqlCommand command = TaoLenh(connection, query, parameters))
            {
                return command.ExecuteNonQuery();
            }
        }

        // Lấy 1 giá trị (ô đầu tiên của kết quả)
        public object? ExecuteScalar(string query, SqlParameter[]? parameters = null)
        {
            using (SqlConnection connection = MoKetNoi())
            using (SqlCommand command = TaoLenh(connection, query, parameters))
            {
                return command.ExecuteScalar();
            }
        }
    }
}
