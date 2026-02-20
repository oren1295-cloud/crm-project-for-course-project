using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class Employee
    {
        // --- Properties ---

        // Unique identifier for the employee, stored as a string to preserve leading zeros
        public string employeeId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string phoneNumber { get; set; }
        public string email { get; set; }
        public string address { get; set; }
        public string password { get; set; }
        public double baseSalary { get; set; }
        public EmployeeRole role { get; set; }
        public int accessLevel { get; set; }
        public bool isActive { get; set; }
        public DateTime? startDate { get; set; }
        public DateTime? endDate { get; set; }
        public int roleId { get; set; }

        // --- Constructor ---

        // Initializes a new instance of the Employee class
        public Employee(string id, string fName, string lName, string phone, string mail, string addr, string pass, double salary, EmployeeRole r, int acc, bool is_new, int rId = 0)
        {
            this.employeeId = id;
            this.firstName = fName;
            this.lastName = lName;
            this.phoneNumber = phone;
            this.email = mail;
            this.address = addr;
            this.password = pass;
            this.baseSalary = salary;
            this.role = r;
            this.accessLevel = acc;
            this.isActive = true;
            this.startDate = DateTime.Now;

            // Assign role ID either from provided parameter or via mapping logic
            if (rId != 0)
            {
                this.roleId = rId;
            }
            else
            {
                switch (this.role)
                {
                    case EmployeeRole.CEO: this.roleId = 1; break;
                    case EmployeeRole.Secretary: this.roleId = 2; break;
                    case EmployeeRole.Instructor: this.roleId = 3; break;
                    default: this.roleId = 4; break;
                }
            }

            // If this is a new employee being created, persist to database and add to global list
            if (is_new)
            {
                this.create_employee();
                if (Program.Employees != null) Program.Employees.Add(this);
            }
        }

        // --- Database Methods ---

        // Saves a new employee record to the database using the SP_add_employee stored procedure
        public void create_employee()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_add_employee @id, @pass, @fName, @lName, @phone, @mail, @addr, @start, @salary, @end, @acc, @active, @roleId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Updates an existing employee record using the SP_update_employee stored procedure
        public void Update_employee()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_update_employee @id, @pass, @fName, @lName, @phone, @mail, @addr, @start, @salary, @end, @acc, @active, @roleId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Helper method to map class properties to SQL parameters for database operations
        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.employeeId);
            c.Parameters.AddWithValue("@pass", this.password ?? "");
            c.Parameters.AddWithValue("@fName", this.firstName ?? "");
            c.Parameters.AddWithValue("@lName", this.lastName ?? "");
            c.Parameters.AddWithValue("@phone", this.phoneNumber ?? "");
            c.Parameters.AddWithValue("@mail", this.email ?? "");
            c.Parameters.AddWithValue("@addr", this.address ?? "");
            c.Parameters.AddWithValue("@start", this.startDate ?? DateTime.Now);
            c.Parameters.AddWithValue("@salary", this.baseSalary);
            c.Parameters.AddWithValue("@end", (object)this.endDate ?? DBNull.Value);
            c.Parameters.AddWithValue("@acc", this.accessLevel);
            c.Parameters.AddWithValue("@active", this.isActive ? 1 : 0);
            c.Parameters.AddWithValue("@roleId", this.roleId);
        }
    }
}