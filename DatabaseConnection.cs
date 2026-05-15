using System;
using System.Data;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace PropertyManagement
{
    public class DatabaseConnection
    {
       private string connectionString = "Server=localhost;Port=3307;Database=Activity3;Uid=root;Pwd=admin123;";
        private MySql.Data.MySqlClient.MySqlConnection connection;

        public DatabaseConnection()
        {
            connection = new MySql.Data.MySqlClient.MySqlConnection(connectionString);
        }

        public MySql.Data.MySqlClient.MySqlConnection GetConnection()
        {
            return connection;
        }

        public void OpenConnection()
        {
            if (connection.State == ConnectionState.Closed)
            {
                try
                {
                    connection.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Connection Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void CloseConnection()
        {
            if (connection.State == ConnectionState.Open)
            {
                connection.Close();
            }
        }
        
        public DataTable ExecuteQuery(string query, MySqlParameter[]? parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand(query, GetConnection()))
                {
                    if (parameters != null)
                    {
                        cmd.Parameters.AddRange(parameters);
                    }
                    
                    OpenConnection();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Query Error: " + ex.Message, "Error");
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }
    }
}