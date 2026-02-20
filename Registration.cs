using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class Registration
    {
        // --- Properties ---
        public string registrationId { get; set; }
        public DateTime registrationDate { get; set; }
        public PaymentStatus paymentStatus { get; set; }
        public string transactionId { get; set; }
        public int finalGrade { get; set; }
        public string notes { get; set; }
        public PaymentMethod paymentMethod { get; set; }

        // --- Associations ---
        // Links the registration to a specific customer and course
        public Customer Customer { get; set; }
        public Course Course { get; set; }

        // --- Constructor ---
        // Initializes a new registration and handles enrollment logic for new records
        public Registration(string id, DateTime date, PaymentStatus pStatus, string tId,
                            int grade, string note, PaymentMethod pMethod,
                            Customer student, Course course, bool is_new)
        {
            this.registrationId = id;
            this.registrationDate = date;
            this.paymentStatus = pStatus;
            this.transactionId = tId;
            this.finalGrade = grade;
            this.notes = note;
            this.Customer = student;
            this.Course = course;
            this.paymentMethod = pMethod;

            if (is_new)
            {
                // Persistence logic: Save to database and update memory lists
                this.create_registration();

                // Automatically update the enrollment count in the associated Course object
                if (this.Course != null)
                {
                    this.Course.IncrementEnrollment();
                }

                if (Program.Registrations != null) Program.Registrations.Add(this);
            }
        }

        // --- Helper Methods ---
        // Getters used for compatibility with older parts of the system
        public string getRegistrationId() { return this.registrationId; }
        public int getGrade() { return this.finalGrade; }

        // Validates if a student has passed the course and cleared payment to receive a certificate
        public bool isEligibleForCertificate()
        {
            // Passing criteria is a grade of 56 or higher
            bool isPassing = this.finalGrade >= 56;
            // Certificate is only issued if the payment status is marked as 'Paid'
            bool isPaid = this.paymentStatus == PaymentStatus.Paid;
            return isPassing && isPaid;
        }

        // --- SQL DB Operations ---
        // Persists the registration record to the SQL database using a stored procedure
        public void create_registration()
        {
            SqlCommand c = new SqlCommand("EXECUTE SP_add_registration @id, @date, @status, @transId, @grade, @notes, @method, @custId, @courseId");
            AddSqlParameters(c);
            new SQL_CON().execute_non_query(c);
        }

        // Helper method to map class properties to SQL stored procedure parameters
        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.registrationId);
            c.Parameters.AddWithValue("@date", this.registrationDate);
            c.Parameters.AddWithValue("@transId", (object)this.transactionId ?? DBNull.Value);
            c.Parameters.AddWithValue("@grade", this.finalGrade);
            c.Parameters.AddWithValue("@notes", (object)this.notes ?? DBNull.Value);
            c.Parameters.AddWithValue("@custId", this.Customer.customerId);
            c.Parameters.AddWithValue("@courseId", this.Course.courseId);

            // Map Enums to their integer representation for SQL compatibility (using 1-based indexing)
            c.Parameters.AddWithValue("@status", (int)this.paymentStatus + 1);
            c.Parameters.AddWithValue("@method", (int)this.paymentMethod + 1);
        }
    }
}