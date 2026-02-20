using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class CourseToChoose : Form
    {
        public string _savedName;
        private string _targetCustomerId;

        public CourseToChoose(string userName, string customerId = null)
        {
            InitializeComponent();
            _savedName = userName;
            _targetCustomerId = customerId;
        }

        private void CourseToChoose_Load(object sender, EventArgs e)
        {
            RefreshCourseList();
        }

        public void RefreshCourseList()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                DataTable dt = new DataTable();
                string query = "SELECT * FROM dbo.course ORDER BY startDate DESC";
                var reader = SC.execute_query(new SqlCommand(query));
                if (reader != null)
                {
                    dt.Load(reader);
                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading courses: " + ex.Message);
            }
        }

       
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                SQL_CON SC = new SQL_CON();
                try
                {
                    // 1. Date Check - prevent registration for courses that have already started
                    DateTime courseStartDate = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["startDate"].Value);

                    if (courseStartDate < DateTime.Now)
                    {
                        MessageBox.Show("Cannot assign to a course that has already started!", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string selectedCourseId = dataGridView1.CurrentRow.Cells["courseId"].Value.ToString();

                    // 2. Prevent duplication - check database if customer is already registered
                    string checkSql = "SELECT COUNT(*) FROM dbo.Registration WHERE customerId = @custId AND courseId = @courseId";
                    SqlCommand checkCmd = new SqlCommand(checkSql);
                    checkCmd.Parameters.AddWithValue("@custId", _targetCustomerId);
                    checkCmd.Parameters.AddWithValue("@courseId", selectedCourseId);

                    int count = Convert.ToInt32(SC.execute_scalar(checkCmd));
                    if (count > 0)
                    {
                        MessageBox.Show("Customer is already registered for this course!", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 3. Fetch course object and update occupancy
                    Course currentCourse = Program.seekCourse(selectedCourseId);

                    if (currentCourse != null)
                    {
                        currentCourse.IncrementEnrollment();
                    }
                    else
                    {
                        throw new Exception("Course object not found in global list.");
                    }

                    // 4. Create registration ID and run Stored Procedure
                    string regId = "REG-" + DateTime.Now.ToString("ssmm") + _targetCustomerId.Substring(Math.Max(0, _targetCustomerId.Length - 2));

                    SqlCommand cmd = new SqlCommand("SP_add_registration");
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@id", regId);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@transId", "PENDING");
                    cmd.Parameters.AddWithValue("@grade", DBNull.Value);
                    cmd.Parameters.AddWithValue("@notes", "Registered through assignment system");
                    cmd.Parameters.AddWithValue("@pStatId", 1);
                    cmd.Parameters.AddWithValue("@pMethId", 2);
                    cmd.Parameters.AddWithValue("@custId", _targetCustomerId);
                    cmd.Parameters.AddWithValue("@courseId", selectedCourseId);

                    SC.execute_non_query(cmd);

                    // 5. Update customer object for visibility
                    int numericId;
                    if (int.TryParse(selectedCourseId, out numericId))
                    {
                        SqlCommand updateCustCmd = new SqlCommand();
                        updateCustCmd.CommandText = "UPDATE dbo.customer SET leadStatusId = @cId WHERE customerId = @custId";
                        updateCustCmd.Parameters.AddWithValue("@cId", numericId);
                        updateCustCmd.Parameters.AddWithValue("@custId", _targetCustomerId);
                        SC.execute_non_query(updateCustCmd);
                    }

                    MessageBox.Show($"Assignment completed successfully! The course now has {currentCourse.currentEnrollment} registered.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        MessageBox.Show("Error: Customer is already registered for this course in the database system.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    }
                    else
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("General Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a course from the table for assignment.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) button2_Click_1(sender, e);
        }

        private void CourseToChoose_Load_1(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}