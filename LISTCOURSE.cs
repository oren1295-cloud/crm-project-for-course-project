using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class LISTCOURSE : Form
    {
        public string _savedName;

        public LISTCOURSE(string userName)
        {
            InitializeComponent();
            _savedName = userName;
        }

        private void LISTCOURSE_Load(object sender, EventArgs e)
        {
            RefreshCourseList();
            CheckUserPermissions(); // Check permissions during form load
        }

        private void CheckUserPermissions()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                // Query to identify the roleId of the connected user
                string query = "SELECT roleId FROM dbo.employee WHERE firstName + ' ' + lastName = @user OR firstName = @user";
                SqlCommand cmd = new SqlCommand(query);
                cmd.Parameters.AddWithValue("@user", _savedName);

                var reader = SC.execute_query(cmd);
                if (reader != null && reader.Read())
                {
                    int roleId = Convert.ToInt32(reader["roleId"]);

                    // Only CEO (1) and Secretary (2) are authorized to create a new course
                    // If the user is an instructor (3) or any other role - the button will be disabled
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

        public void RefreshCourseList()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                DataTable dt = new DataTable();
                // Fetch all courses and sort them by start date
                string query = "SELECT * FROM dbo.course ORDER BY startDate DESC";
                dt.Load(SC.execute_query(new SqlCommand(query)));

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        // "New Course" button (button2)
        private void button2_Click_1(object sender, EventArgs e)
        {
            OpenCourse oc = new OpenCourse();
            oc.ShowDialog();
            RefreshCourseList();
        }

        // "Back" button (button1)
        private void button1_Click(object sender, EventArgs e)
        {
            AfterEntry back = new AfterEntry(_savedName);
            back.Show();
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}