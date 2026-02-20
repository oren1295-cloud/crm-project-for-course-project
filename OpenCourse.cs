using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class OpenCourse : Form
    {
        public OpenCourse()
        {
            InitializeComponent();
        }

        private void OpenCourse_Load(object sender, EventArgs e)
        {
            PopulateData();
            // Set minimum selectable date to today to prevent user errors in the UI
            monthCalendar1.MinDate = DateTime.Today;
        }

        private void PopulateData()
        {
            SQL_CON SC = new SQL_CON();
            try
            {
                // 1. Instructors - Filtered by roleId = 3 (Instructors)
                var instructorList = Program.Employees
                    .Where(emp => emp.roleId == 3)
                    .Select(emp => new {
                        emp.employeeId,
                        FullName = emp.firstName + " " + emp.lastName
                    }).ToList();

                instructors.DataSource = instructorList;
                instructors.DisplayMember = "FullName";
                instructors.ValueMember = "employeeId";

                // 2. Locations - Standard Binding from Database
                DataTable dtRanges = new DataTable();
                dtRanges.Load(SC.execute_query(new SqlCommand("dbo.Get_all_ShootingRanges")));
                location.DisplayMember = "shootingRangeId";
                location.ValueMember = "shootingRangeId";
                location.DataSource = dtRanges;

                // 3. Course Types - Fetching categories
                DataTable dtTypes = new DataTable();
                dtTypes.Load(SC.execute_query(new SqlCommand("SELECT typeId, typeName FROM dbo.CourseType")));

                CourseType.DataSource = dtTypes;
                CourseType.DisplayMember = "typeName";
                CourseType.ValueMember = "typeId";
            }
            catch (Exception ex) { MessageBox.Show("Error loading lists: " + ex.Message); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Validation: Ensure all mandatory fields are filled
            if (instructors.SelectedValue == null || location.SelectedValue == null || CourseType.SelectedValue == null)
            {
                MessageBox.Show("Please fill all fields before opening a course!", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Date Validation: Prevent opening a course on a date that has already passed
            // Compare only the Date component (ignores time)
            if (monthCalendar1.SelectionStart.Date < DateTime.Today)
            {
                MessageBox.Show("Cannot open a course on a past date!", "Invalid Date", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop execution to prevent saving to SQL
            }

            SQL_CON SC = new SQL_CON();
            SqlCommand cmd = new SqlCommand("dbo.SP_add_course");
            cmd.CommandType = CommandType.StoredProcedure;

            try
            {
                // Generate Course ID based on current time
                string generatedId = "C" + DateTime.Now.ToString("HHmm");
                string locationId = location.SelectedValue.ToString();
                string instructorId = instructors.SelectedValue.ToString();

                int selectedTypeId = int.Parse(CourseType.SelectedValue.ToString());
                string templateCode = "T" + selectedTypeId;

                // Set Stored Procedure parameters
                cmd.Parameters.AddWithValue("@id", generatedId);
                cmd.Parameters.AddWithValue("@start", monthCalendar1.SelectionStart);
                cmd.Parameters.AddWithValue("@end", monthCalendar1.SelectionStart.AddDays(2));
                cmd.Parameters.AddWithValue("@statId", 1); // Status: Planned
                cmd.Parameters.AddWithValue("@enroll", 0);
                cmd.Parameters.AddWithValue("@prof", false);
                cmd.Parameters.AddWithValue("@note", "New Course Created");
                cmd.Parameters.AddWithValue("@locId", locationId);
                cmd.Parameters.AddWithValue("@empId", instructorId);
                cmd.Parameters.AddWithValue("@tempCode", templateCode);
                cmd.Parameters.AddWithValue("@typeId", selectedTypeId);

                // Execute the insertion command
                SC.execute_non_query(cmd);

                // Update the global memory list so the course appears in other forms immediately
                Program.init_courses();

                MessageBox.Show("Course added to the database successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e) => this.Close();
        private void label1_Click(object sender, EventArgs e) { }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void button1_Click_1(object sender, EventArgs e) { }
    }
}