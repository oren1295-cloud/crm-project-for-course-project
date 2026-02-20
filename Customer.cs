using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class Customer
    {
        // Properties
        public string customerId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public bool isActive { get; set; }
        public int leadStatusId { get; set; }
        public string weaponLicenseNumber { get; set; }
        public DateTime licenseExpiryDate { get; set; }
        public DateTime healthDeclarationDate { get; set; }
        public DateTime registrationDate { get; set; }
        public DateTime lastVisitDate { get; set; }

        // Start date of the assigned course
        public DateTime? entCourseStart { get; set; }

        // ID of the course the customer is currently enrolled in
        public string currentEnroll { get; set; }

        // History of retention alerts sent to the customer
        public List<RetentionAlert> alertsHistory;

        // --- Constructor ---
        public Customer(string id, string fName, string lName, string phone, string mail, string addr, bool active, int leadId, string licNum, DateTime licExp, DateTime healthExp, DateTime regDate, DateTime visitDate, bool is_new)
        {
            this.customerId = id;
            this.firstName = fName;
            this.lastName = lName;
            this.phoneNumber = phone;
            this.email = mail;
            this.address = addr;
            this.isActive = active;
            this.leadStatusId = leadId;
            this.weaponLicenseNumber = licNum;
            this.licenseExpiryDate = licExp;
            this.healthDeclarationDate = healthExp;
            this.registrationDate = regDate;
            this.lastVisitDate = visitDate;
            this.alertsHistory = new List<RetentionAlert>();

            // If this is a new object being created for the first time, save to DB and refresh list
            if (is_new)
            {
                this.create_customer();

                if (Program.Customers != null) Program.init_customers();
            }
        }

        // Checks if the weapon license is still valid based on the current date
        public bool IsLicenseValid() => this.licenseExpiryDate != DateTime.MinValue && this.licenseExpiryDate > DateTime.Now;

        // --- Database Methods ---

        // Adds a new customer record to the database using a stored procedure
        public void create_customer()
        {
            SqlCommand c = new SqlCommand("EXECUTE SP_add_customer @id, @fName, @lName, @phone, @mail, @addr, @active, @leadId, @licNum, @licExp, @healthExp, @regDate, @visitDate");
            AddSqlParameters(c);
            new SQL_CON().execute_non_query(c);
        }

        // Updates an existing customer record in the database using a stored procedure
        public void Update_customer()
        {
            SqlCommand c = new SqlCommand("EXECUTE SP_update_customer @id, @fName, @lName, @phone, @mail, @addr, @active, @leadId, @licNum, @licExp, @healthExp, @regDate, @visitDate");
            AddSqlParameters(c);
            new SQL_CON().execute_non_query(c);
        }

        // Maps class properties to SQL parameters for database commands
        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.customerId);
            c.Parameters.AddWithValue("@fName", this.firstName ?? "");
            c.Parameters.AddWithValue("@lName", this.lastName ?? "");
            c.Parameters.AddWithValue("@phone", this.phoneNumber ?? "");
            c.Parameters.AddWithValue("@mail", this.email ?? "");
            c.Parameters.AddWithValue("@addr", this.address ?? "");
            c.Parameters.AddWithValue("@active", this.isActive ? 1 : 0);
            c.Parameters.AddWithValue("@leadId", this.leadStatusId);
            c.Parameters.AddWithValue("@licNum", this.weaponLicenseNumber ?? (object)DBNull.Value);

            // Safety check for SQL date range: prevents crashing by ensuring year is 1900 or later
            c.Parameters.AddWithValue("@licExp", this.licenseExpiryDate.Year < 1900 ? (object)DBNull.Value : this.licenseExpiryDate);
            c.Parameters.AddWithValue("@healthExp", this.healthDeclarationDate.Year < 1900 ? (object)DBNull.Value : this.healthDeclarationDate);
            c.Parameters.AddWithValue("@regDate", this.registrationDate.Year < 1900 ? (object)DBNull.Value : this.registrationDate);
            c.Parameters.AddWithValue("@visitDate", this.lastVisitDate.Year < 1900 ? (object)DBNull.Value : this.lastVisitDate);
        }
    }
}