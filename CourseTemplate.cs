using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class CourseTemplate
    {
        public string templateCode { get; set; } // String (T1, T2...)
        public string courseName { get; set; }
        public CourseType type { get; set; }
        public double basePrice { get; set; }
        public int minParticipants { get; set; }
        public int maxParticipants { get; set; }
        public int passingGradeThreshold { get; set; }
        public bool isActive { get; set; }

        public CourseTemplate(string code, string name, CourseType t, double price, int minP, int maxP, int thresh, bool active, bool is_new)
        {
            this.templateCode = code;
            this.courseName = name;
            this.type = t;
            this.basePrice = price;
            this.minParticipants = minP;
            this.maxParticipants = maxP;
            this.passingGradeThreshold = thresh;
            this.isActive = active;

            if (is_new)
            {
                this.create_template();
                if (Program.CourseTemplates != null) Program.CourseTemplates.Add(this);
            }
        }

        public void create_template()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_add_course_template @code, @name, @type, @price, @minP, @maxP, @thresh, @active";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        public void Update_template()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_update_course_template @code, @name, @type, @price, @minP, @maxP, @thresh, @active";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@code", this.templateCode); // Passing String is now correct
            c.Parameters.AddWithValue("@name", this.courseName);
            c.Parameters.AddWithValue("@type", this.type.ToString());
            c.Parameters.AddWithValue("@price", this.basePrice);
            c.Parameters.AddWithValue("@minP", this.minParticipants);
            c.Parameters.AddWithValue("@maxP", this.maxParticipants);
            c.Parameters.AddWithValue("@thresh", this.passingGradeThreshold);
            c.Parameters.AddWithValue("@active", this.isActive);
        }
    }
}