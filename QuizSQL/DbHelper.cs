using System.Data;
using Microsoft.Data.SqlClient;

namespace QuizSQL
{
    public class UserSession
    {
        public string Role { get; set; } = ""; // "Admin", "Teacher", or "Student"
        public int? UserID { get; set; }
        public int? StudentID { get; set; }
        public string Username { get; set; } = "";
        public string RollNumber { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
    }

    public static class DbHelper
    {
        // =========================================================================
        // EDIT THIS CONNECTION STRING FOR YOUR SQL SERVER IN VISUAL STUDIO
        // Option A (SQL Server Auth):
        //   Server=localhost;Database=quiz_management_system;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;
        // Option B (Windows Authentication / Express):
        //   Server=localhost\SQLEXPRESS;Database=quiz_management_system;Integrated Security=True;TrustServerCertificate=True;
        // =========================================================================
        public static string ConnectionString { get; set; } =
            @"Server=localhost;Database=quiz_management_system;Integrated Security=True;TrustServerCertificate=True;";

        public static UserSession? CurrentSession { get; set; }

        // Executive theme palette
        public static readonly Color SlateDark = Color.FromArgb(15, 23, 42);
        public static readonly Color SlateMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color SlateBg = Color.FromArgb(248, 250, 252);
        public static readonly Color BorderGray = Color.FromArgb(226, 232, 240);
        public static readonly Color IndigoPrimary = Color.FromArgb(79, 70, 229);
        public static readonly Color EmeraldText = Color.FromArgb(4, 120, 87);
        public static readonly Color RedText = Color.FromArgb(185, 28, 28);

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static (bool ok, string message) TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                return (true, "Connected to SQL Server");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            using var adapter = new SqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public static object? Scalar(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteScalar();
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            return cmd.ExecuteNonQuery();
        }

        public static void ExecuteProc(string procName, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(procName, conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            if (parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }
            cmd.ExecuteNonQuery();
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersHeight = 38;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            grid.DefaultCellStyle.ForeColor = SlateDark;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
            grid.DefaultCellStyle.SelectionForeColor = SlateDark;
        }
    }
}
