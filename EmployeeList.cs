using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class EmployeeList : Form
    {
        public string _savedName;

        public EmployeeList(string userName)
        {
            InitializeComponent();
            _savedName = userName;
        }

        private void EmployeeList_Load(object sender, EventArgs e)
        {
            RefreshWorkerList();
            CheckUserPermissions(); // Check permissions when the window loads
        }

        private void CheckUserPermissions()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                // Query to identify the roleId of the connected user by their name
                string query = "SELECT roleId FROM dbo.employee WHERE firstName + ' ' + lastName = @user OR firstName = @user";
                SqlCommand cmd = new SqlCommand(query);
                cmd.Parameters.AddWithValue("@user", _savedName);

                var reader = SC.execute_query(cmd);
                if (reader != null && reader.Read())
                {
                    int roleId = Convert.ToInt32(reader["roleId"]);

                    // Only CEO (1) and Secretary (2) are authorized to create a new employee
                    // If the user is an Instructor (3) or any other role - the add employee button will be disabled
                    if (roleId != 1 && roleId != 2)
                    {
                        button2.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking permissions: " + ex.Message);
            }
        }

        public void RefreshWorkerList()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                // Fetch active employees' details to display in the table
                string query = "SELECT employeeId, firstName, lastName, roleId FROM dbo.Employee WHERE isActive = 1";
                SqlCommand cmd = new SqlCommand(query);

                DataTable dt = new DataTable();
                dt.Load(SC.execute_query(cmd));

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading list: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AfterEntry back = new AfterEntry(_savedName);
            back.Show();
            this.Close();
        }

        // "New Worker" button (button2)
        private void button2_Click(object sender, EventArgs e)
        {
            NewWorker nw = new NewWorker();
            nw.ShowDialog();
            RefreshWorkerList();
        }
    }
}