using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace shooterCourses
{
    public partial class NewWorker : Form
    {
        public NewWorker()
        {
            InitializeComponent();
        }

        // The "Add Worker" Button (Logic for persisting a new employee)
        private void button2_Click(object sender, EventArgs e)
        {
            SQL_CON SC = new SQL_CON();

            // SQL command matches the dbo.Employee table structure
            string sql = "INSERT INTO dbo.Employee (employeeId, password, startDate, baseSalary, endDate, accessLevel, firstName, lastName, phoneNumber, email, address, isActive, roleId) " +
                         "VALUES (@id, @pass, @start, @salary, @end, @access, @fName, @lName, @phone, @email, @addr, 1, @role);";

            SqlCommand cmd = new SqlCommand(sql);

            try
            {
                // Text fields (varchars) mapped from the UI textboxes
                cmd.Parameters.AddWithValue("@id", id.Text.Trim());
                cmd.Parameters.AddWithValue("@fName", firstName.Text.Trim());
                cmd.Parameters.AddWithValue("@lName", lastName.Text.Trim());
                cmd.Parameters.AddWithValue("@phone", phone.Text.Trim());
                cmd.Parameters.AddWithValue("@addr", address.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", password.Text.Trim());
                cmd.Parameters.AddWithValue("@email", email.Text.Trim());

                // Numeric and Boolean fields - parsing required for database integrity
                cmd.Parameters.AddWithValue("@access", int.Parse(accesslevel.Text.Trim()));
                cmd.Parameters.AddWithValue("@role", int.Parse(roleid.Text.Trim()));
                cmd.Parameters.AddWithValue("@salary", decimal.Parse(salary.Text.Trim()));

                // Automated administrative data
                cmd.Parameters.AddWithValue("@start", DateTime.Now.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@end", "2029-12-31");

                SC.execute_non_query(cmd);

                MessageBox.Show("Employee added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                // Detailed error feedback for failed database operations
                MessageBox.Show("Error adding worker: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // The "Back" Button
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- Empty placeholders to maintain WinForms Designer compatibility ---
        private void label1_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void NewWorker_Load(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
        private void textBox8_TextChanged(object sender, EventArgs e) { }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}