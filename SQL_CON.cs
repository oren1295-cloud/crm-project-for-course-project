using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Data;

namespace shooterCourses 
{
    class SQL_CON
    {
        private SqlConnection conn;

        public SQL_CON()
        {
            
            string connectionString = "Data Source=IEMDBS;Initial Catalog=SAD_6;Integrated Security=True";
            conn = new SqlConnection(connectionString);
        }

        public void execute_non_query(SqlCommand cmd)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                cmd.Connection = conn;
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                // Re-enable this so you can see if SQL updates fail
                MessageBox.Show("Database Error: " + ex.Message);
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }

        public SqlDataReader execute_query(SqlCommand cmd)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                cmd.Connection = conn;
                return cmd.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                MessageBox.Show("שגיאה במשיכת נתונים: " + ex.Message, "שגיאה", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (conn.State == ConnectionState.Open) conn.Close();
                return null;
            }
        }
        public object execute_scalar(SqlCommand cmd)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                cmd.Connection = conn;
                object result = cmd.ExecuteScalar();
                return result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Scalar Error: " + ex.Message);
                return null;
            }
            finally { conn.Close(); }
        }
    }
}