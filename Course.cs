using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public class Course
    {
        // --- Properties ---
        public string courseId { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public CourseStatus status { get; set; }
        public int currentEnrollment { get; set; }
        public bool isProfitable { get; set; }
        public string notes { get; set; }

        // --- Linked Objects ---
        public ShootingRange location { get; set; }
        public Employee instructor { get; set; }
        public CourseTemplate template { get; set; }
        public List<Registration> registrations { get; set; }

        // --- Constructor ---
        public Course(string id, DateTime start, DateTime end, CourseStatus stat, int enroll, bool prof, string note, ShootingRange loc, Employee instr, CourseTemplate temp, bool is_new)
        {
            this.courseId = id;
            this.startDate = start;
            this.endDate = end;
            this.status = stat;
            this.currentEnrollment = enroll;
            this.isProfitable = prof;
            this.notes = note;
            this.location = loc;
            this.instructor = instr;
            this.template = temp;
            this.registrations = new List<Registration>();

           
            if (Program.Courses != null)
            {
                // Prevent duplicate entries if already in list
                if (Program.seekCourse(id) == null)
                {
                    Program.Courses.Add(this);
                }
            }

            if (is_new)
            {
                this.create_course();
            }
        }

        
        public void IncrementEnrollment()
        {
            // 1. Update memory property
            this.currentEnrollment++;

            // 2. Sync to Database
            SqlCommand c = new SqlCommand("UPDATE dbo.course SET currentEnrollment = @count WHERE courseId = @id");
            c.Parameters.AddWithValue("@count", this.currentEnrollment);
            c.Parameters.AddWithValue("@id", this.courseId);
            new SQL_CON().execute_non_query(c);

            // 3. Logic Check: Profitability Milestone (Requirement 101)
            if (this.currentEnrollment >= 7)
            {
                this.isProfitable = true;
                MessageBox.Show("הקורס " + this.courseId + " רווחי כעת (7 רשומים)!");

               
                SqlCommand profCmd = new SqlCommand("UPDATE dbo.course SET isProfitable = 1 WHERE courseId = @id");
                profCmd.Parameters.AddWithValue("@id", this.courseId);
                new SQL_CON().execute_non_query(profCmd);
            }
        }

        // --- SQL DB OPERATIONS ---
        public void create_course()
        {
            SqlCommand c = new SqlCommand("EXECUTE SP_add_course @id, @start, @end, @statId, @enroll, @prof, @note, @locId, @empId, @tempCode, @typeId");
            AddSqlParameters(c);
            new SQL_CON().execute_non_query(c);
        }

        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.courseId);
            c.Parameters.AddWithValue("@start", this.startDate);
            c.Parameters.AddWithValue("@end", this.endDate);
            c.Parameters.AddWithValue("@statId", (int)this.status + 1);
            c.Parameters.AddWithValue("@enroll", this.currentEnrollment);
            c.Parameters.AddWithValue("@prof", this.isProfitable);
            c.Parameters.AddWithValue("@note", this.notes ?? "");
            c.Parameters.AddWithValue("@locId", this.location?.shootingRangeID ?? (object)DBNull.Value);
            c.Parameters.AddWithValue("@empId", this.instructor?.employeeId ?? (object)DBNull.Value);
            c.Parameters.AddWithValue("@tempCode", this.template?.templateCode ?? (object)DBNull.Value);
            c.Parameters.AddWithValue("@typeId", (int)(this.template?.type ?? 0) + 1);
        }
    }
}