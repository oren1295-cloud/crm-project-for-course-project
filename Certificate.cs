using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class Certificate
    {
        public string certificateId { get; set; }
        public DateTime issueDate { get; set; }
        public string certificationTypeGranted { get; set; } // e.g., "Certified Pistol Instructor"
        public string fileUrl { get; set; } // Path to the PDF file

        // Association
        public Registration registration { get; set; }

        public Certificate(string id, DateTime date, string type, string url, Registration reg, bool is_new)
        {
            this.certificateId = id;
            this.issueDate = date;
            this.certificationTypeGranted = type;
            this.fileUrl = url;
            this.registration = reg;

            if (is_new)
            {
                this.create_certificate();
                // Program.Certificates.Add(this);
            }
        }

        public void GeneratePDF()
        {
            
            Console.WriteLine($"Generating PDF for {this.certificateId}...");
        }

        public void SendToCustomer(string email)
        {
            Console.WriteLine($"Sending Certificate to {email}...");
        }

        // --- SQL Operations ---
        public void create_certificate()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_add_certificate @id, @date, @type, @url, @regId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        public void Update_certificate()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_update_certificate @id, @date, @type, @url, @regId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.certificateId);
            c.Parameters.AddWithValue("@date", this.issueDate);
            c.Parameters.AddWithValue("@type", this.certificationTypeGranted);
            c.Parameters.AddWithValue("@url", this.fileUrl);
            c.Parameters.AddWithValue("@regId", this.registration.getRegistrationId());
        }
    }
}