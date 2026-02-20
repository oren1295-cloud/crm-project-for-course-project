using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class LISTCUSTOMER : Form
    {
        public string _savedName;

        public LISTCUSTOMER(string userName)
        {
            InitializeComponent();
            _savedName = userName;
        }

        private void LISTCUSTOMER_Load(object sender, EventArgs e)
        {
            RefreshCustomerList();
            CheckPermissions(); // Validate instructor permissions on load
        }

        private void CheckPermissions()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                // Query to identify the roleId of the connected user
                string query = "SELECT roleId FROM dbo.employee WHERE (firstName + ' ' + lastName) = @user OR firstName = @user";
                SqlCommand cmd = new SqlCommand(query);
                cmd.Parameters.AddWithValue("@user", _savedName);

                var reader = SC.execute_query(cmd);
                if (reader != null && reader.Read())
                {
                    int roleId = Convert.ToInt32(reader["roleId"]);

                    // If the user is an Instructor (RoleID 3), disable management buttons
                    if (roleId == 3)
                    {
                        button2.Enabled = false; // Add Customer
                        button3.Enabled = false; // Assign to Course
                        button4.Enabled = false; // Delete/Disable Customer
                        this.Text += " - View Only Mode (Instructor)";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error checking permissions: " + ex.Message);
            }
        }

        public void RefreshCustomerList()
        {
            try
            {
                // Reload the global memory list from SQL
                Program.init_customers();

                // Refresh the grid and UI display
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = Program.Customers;
                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Grid Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Return to the main menu
            AfterEntry menu = new AfterEntry(_savedName);
            menu.Show();
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Open form to create a new customer (Authorized users only)
            if (button2.Enabled)
            {
                new NewCustomer().ShowDialog();
                RefreshCustomerList();
            }
        }

        // --- Assignment Block: Prevents assignment if license is expired ---
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && button3.Enabled)
            {
                try
                {
                    // 1. Fetch value from the license expiry column
                    var expiryValue = dataGridView1.CurrentRow.Cells["licenseExpiryDate"].Value;

                    // 2. Check if a date exists
                    if (expiryValue == null || expiryValue == DBNull.Value)
                    {
                        MessageBox.Show("Error: Cannot assign a customer without a recorded license expiry date.", "Missing Critical Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    DateTime expiryDate = Convert.ToDateTime(expiryValue);

                    // 3. Logic: If the date is earlier than today, the license is invalid
                    if (expiryDate.Date < DateTime.Today)
                    {
                        MessageBox.Show($"Blocked: The customer's weapon license is not valid!\nExpiry Date: {expiryDate.ToShortDateString()}\n\nThe license must be renewed before course assignment.",
                                        "Expired License", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return; // Stop execution and do not open the assignment window
                    }

                    // 4. Proceed to assignment if the license is valid
                    string id = dataGridView1.CurrentRow.Cells["customerId"].Value.ToString();
                    CourseToChoose choiceForm = new CourseToChoose(_savedName, id);
                    this.Hide();
                    choiceForm.ShowDialog();
                    this.Show();
                    RefreshCustomerList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during license verification process: " + ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            // Delete/Disable customer logic (Authorized users only)
            if (dataGridView1.CurrentRow != null && button4.Enabled)
            {
                string id = dataGridView1.CurrentRow.Cells["customerId"].Value.ToString();
                Customer c = Program.seekCustomer(id);

                if (c != null)
                {
                    var result = MessageBox.Show("Are you sure you want to disable this customer?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        c.isActive = false;
                        c.Update_customer();
                        RefreshCustomerList();
                    }
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Allow editing via double-click only for authorized users
            if (e.RowIndex >= 0 && button2.Enabled)
            {
                string id = dataGridView1.Rows[e.RowIndex].Cells["customerId"].Value.ToString();
                Customer c = Program.seekCustomer(id);

                if (c != null)
                {
                    new NewCustomer(c).ShowDialog();
                    RefreshCustomerList();
                }
            }
            else if (!button2.Enabled && e.RowIndex >= 0)
            {
                MessageBox.Show("As an Instructor, you do not have permission to edit customer details.", "Access Restricted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}