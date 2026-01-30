using System;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace SmartClinic.Classes
{
    public static class DbHelper
    {
        // Connection String - Assumes database is in the Debug/bin folder or project root
        private static string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\ClinicDB.accdb;Persist Security Info=False;";

        public static OleDbConnection GetConnection()
        {
            return new OleDbConnection(connectionString);
        }

        public static DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            using (OleDbConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        using (OleDbDataAdapter adapter = new OleDbDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            return dt;
        }

        public static void ExecuteNonQuery(string query, OleDbParameter[]? parameters = null)
        {
            using (OleDbConnection conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error executing command: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw; // Re-throw to handle UI updates if needed
                }
            }
        }
    }
}
