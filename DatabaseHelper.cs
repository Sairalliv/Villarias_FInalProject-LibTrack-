using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;

namespace LibTrack
{

    public static class DatabaseHelper
    {
        private static readonly string DbFileName = "LibTrack.accdb";

        public static readonly string DbPath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DbFileName);

        public static string ConnectionString =>
            $"Provider=Microsoft.ACE.OLEDB.12.0;" +
            $"Data Source={DbPath};" +
            $"Persist Security Info=False;";

        public static OleDbConnection GetConnection()
            => new OleDbConnection(ConnectionString);

        public static DataTable Query(string sql, params OleDbParameter[] parms)
        {
            var dt = new DataTable();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parms != null) cmd.Parameters.AddRange(parms);
                    new OleDbDataAdapter(cmd).Fill(dt);
                }
            }
            return dt;
        }

        public static int Execute(string sql, params OleDbParameter[] parms)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parms != null) cmd.Parameters.AddRange(parms);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static int ExecuteInsertAndGetId(string sql, params OleDbParameter[] parms)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parms != null) cmd.Parameters.AddRange(parms);
                    cmd.ExecuteNonQuery();
                    cmd.CommandText = "SELECT @@IDENTITY";
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static object Scalar(string sql, params OleDbParameter[] parms)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new OleDbCommand(sql, conn))
                {
                    if (parms != null) cmd.Parameters.AddRange(parms);
                    return cmd.ExecuteScalar();
                }
            }
        }

        public static bool TestConnection()
        {
            if (!File.Exists(DbPath))
            {
                MessageBox.Show(
                    $"Database file not found.\n\nExpected location:\n{DbPath}\n\n" +
                    "Place LibTrack.accdb in that folder and restart the application.",
                    "Database Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            try
            {
                using (var conn = GetConnection())
                    conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Cannot connect to the database.\n\n{ex.Message}\n\n" +
                    "Make sure the Microsoft ACE OleDb 12.0 driver is installed.\n" +
                    "Download: https://www.microsoft.com/en-us/download/details.aspx?id=54920",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        public static OleDbParameter P(string name, object value)
            => new OleDbParameter(name, value ?? DBNull.Value);

        public static OleDbParameter PInt(string name, int value)
            => new OleDbParameter(name, OleDbType.Integer) { Value = value };

        public static OleDbParameter PText(string name, string value)
            => new OleDbParameter(name, OleDbType.VarChar) { Value = value ?? "" };

        public static OleDbParameter PDate(string name, DateTime value)
            => new OleDbParameter(name, OleDbType.Date) { Value = value };

        public static OleDbParameter PDateTime(string name, DateTime value)
            => new OleDbParameter(name, OleDbType.Date) { Value = value };

        public static OleDbParameter PCurrency(string name, double value)
            => new OleDbParameter(name, OleDbType.Currency) { Value = value };

        public static OleDbParameter PBool(string name, bool value)
            => new OleDbParameter(name, OleDbType.Boolean) { Value = value };
    }
}
