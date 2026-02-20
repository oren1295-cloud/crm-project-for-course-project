using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class CustomersToAlert : Form
    {
        public string _savedName;

        public CustomersToAlert(string userName)
        {
            InitializeComponent();
            _savedName = userName;
        }

        private void CustomersToAlert_Load(object sender, EventArgs e)
        {
            RefreshAlertList();

            // Configure grid selection settings to match LISTCUSTOMER
            customerstoremind.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            customerstoremind.MultiSelect = false;

            // Clear initial automatic selection to ensure active user choice
            customerstoremind.ClearSelection();
        }

        public void RefreshAlertList()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                DataTable dt = new DataTable();
                // Select customers who have not registered for a course in the last 180 days
                string query = @"
                    SELECT * FROM dbo.customer c
                    WHERE NOT EXISTS (
                        SELECT 1 FROM dbo.Registration r 
                        WHERE r.customerId = c.customerId 
                        AND r.registrationDate >= DATEADD(day, -180, GETDATE())
                    )
                    ORDER BY lastName ASC";

                var reader = SC.execute_query(new SqlCommand(query));
                if (reader != null)
                {
                    dt.Load(reader);
                    customerstoremind.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }

        // --- Permanent fix for the PRIMARY KEY error ---
        private void button1_Click(object sender, EventArgs e)
        {
            // Verify that a customer is actually selected in the grid
            if (customerstoremind.SelectedRows.Count > 0)
            {
                try
                {
                    string custId = customerstoremind.SelectedRows[0].Cells["customerId"].Value.ToString();
                    string firstName = customerstoremind.SelectedRows[0].Cells["firstName"].Value.ToString();

                    // Permanent Solution: Adding seconds (ss) ensures uniqueness even after software restart.
                    // Format: R + Hour + Minute + Second + 8 random characters. 
                    // Total length: approx 15 chars (Stays within the 20-character SQL limit).
                    string randomPart = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                    string uniqueAlertId = "R" + DateTime.Now.ToString("HHmmss") + randomPart;

                    SQL_CON SC = new SQL_CON();
                    SqlCommand cmd = new SqlCommand("SP_add_retention_alert");
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", uniqueAlertId);
                    cmd.Parameters.AddWithValue("@createDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@content", "Manual Retention Alert Sent");
                    cmd.Parameters.AddWithValue("@sentDate", DateTime.Now);
                    cmd.Parameters.AddWithValue("@custId", custId);
                    cmd.Parameters.AddWithValue("@typeId", 1);
                    cmd.Parameters.AddWithValue("@statId", 2);

                    SC.execute_non_query(cmd);

                    MessageBox.Show($"Reminder sent and saved successfully for customer: {firstName}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshAlertList();
                }
                catch (Exception ex)
                {
                  
                    MessageBox.Show("Error performing the operation: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a customer from the list to perform this action.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void חזור_Click(object sender, EventArgs e)
        {
            AfterEntry back = new AfterEntry(_savedName);
            back.Show();
            this.Close();
        }

        private void customerstoremind_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}