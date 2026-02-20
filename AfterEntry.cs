using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class AfterEntry : Form
    {
        private string _userName;

        public AfterEntry(string userName)
        {
            InitializeComponent();
            _userName = userName;
        }

        private void AfterEntry_Load(object sender, EventArgs e)
        {
            textBox2.Text = _userName;
            CheckUserPermissions(); // Check permissions during form load
        }

        private void CheckUserPermissions()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                // To check the employee role
                string query = "SELECT roleId FROM dbo.employee WHERE firstName + ' ' + lastName = @user OR firstName = @user";
                SqlCommand cmd = new SqlCommand(query);
                cmd.Parameters.AddWithValue("@user", _userName);

                var reader = SC.execute_query(cmd);
                if (reader != null && reader.Read())
                {
                    int roleId = Convert.ToInt32(reader["roleId"]);

                    // If roleId is 3 (Instructor), disable access to the Retention Alerts button (button4)
                    if (roleId == 3)
                    {
                        button4.Enabled = false;
                      
                        // button4.Visible = false; 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking permissions: " + ex.Message);
            }
        }

        // 1. Employee List
        private void button2_Click(object sender, EventArgs e)
        {
            EmployeeList EmployeeWindow = new EmployeeList(_userName);
            EmployeeWindow.Show();
            this.Hide();
        }

        // 2. Course List
        private void button1_Click(object sender, EventArgs e)
        {
            LISTCOURSE coursesWindow = new LISTCOURSE(_userName);
            coursesWindow.Show();
            this.Hide();
        }

        // 3. Customer List
        private void button3_Click(object sender, EventArgs e)
        {
            LISTCUSTOMER customerWindow = new LISTCUSTOMER(_userName);
            customerWindow.Show();
            this.Hide();
        }

        // 4. Alerts List
        private void button4_Click(object sender, EventArgs e)
        {
            CustomersToAlert CustomersToAlertForm = new CustomersToAlert(_userName);
            CustomersToAlertForm.Show();
            this.Hide();
        }

        // 5. NEW WORKER
        private void button5_Click(object sender, EventArgs e)
        {
            NewWorker nw = new NewWorker();
            nw.Show();
        }

        // 6. OPEN COURSE
        private void button6_Click(object sender, EventArgs e)
        {
            OpenCourse oc = new OpenCourse();
            oc.Show();
        }

        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}