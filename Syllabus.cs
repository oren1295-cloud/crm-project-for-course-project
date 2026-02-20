using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class Syllabus
    {
        // --- Properties ---
        public string syllabusId { get; set; }
        public string description { get; set; }
        public int passingGrade { get; set; }
        public int totalHours { get; set; }

        public CourseTemplate template { get; set; }

        // --- Constructor ---
        // Initializes a syllabus instance and handles automatic database creation if flagged as new
        public Syllabus(string id, string desc, int passGrade, int hours, CourseTemplate temp, bool is_new)
        {
            this.syllabusId = id;
            this.description = desc;
            this.passingGrade = passGrade;
            this.totalHours = hours;
            this.template = temp;

            if (is_new)
            {
                this.create_syllabus();
            }
        }

        // --- Database Operations ---

        // Persists the syllabus record to the database using a stored procedure
        public void create_syllabus()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_add_syllabus @id, @desc, @grade, @hours, @templateCode";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Updates an existing syllabus record in the database
        public void Update_syllabus()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_update_syllabus @id, @desc, @grade, @hours, @templateCode";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Maps class properties to SQL command parameters
        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.syllabusId);
            c.Parameters.AddWithValue("@desc", this.description);
            c.Parameters.AddWithValue("@grade", this.passingGrade);
            c.Parameters.AddWithValue("@hours", this.totalHours);

            // Handles potential null values for the associated template code
            c.Parameters.AddWithValue("@templateCode", this.template != null ? (object)this.template.templateCode : DBNull.Value);
        }
    }
}