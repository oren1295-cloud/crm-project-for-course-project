using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    static class Program
    {
        // --- Global Lists ---
        // Application-wide collections initialized to prevent null reference errors
        public static List<Customer> Customers = new List<Customer>();
        public static List<Employee> Employees = new List<Employee>();
        public static List<CourseTemplate> CourseTemplates = new List<CourseTemplate>();
        public static List<Course> Courses = new List<Course>();
        public static List<RetentionAlert> RetentionAlerts = new List<RetentionAlert>();
        public static List<ShootingRange> ShootingRanges = new List<ShootingRange>();
        public static List<Syllabus> Syllabi = new List<Syllabus>();
        public static List<Registration> Registrations = new List<Registration>();

        public static Employee LoggedInUser;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // Initialize all global data structures and perform automated tasks at startup
                initLists();
                PerformDailyMaintenance();
                Application.Run(new Form1());
            }
            catch (Exception ex) { MessageBox.Show("Critical Startup Error: " + ex.Message); }
        }

        // --- Seek Methods ---
        // Helper functions to find specific objects in global lists using unique string identifiers
        public static Customer seekCustomer(string id) => Customers.Find(c => c.customerId == id);
        public static Employee seekEmployee(string id) => Employees.Find(e => e.employeeId == id);
        public static ShootingRange seekRange(string id) => ShootingRanges.Find(r => r.shootingRangeID == id);
        public static CourseTemplate seekTemplate(string code) => CourseTemplates.Find(t => t.templateCode == code);
        public static Course seekCourse(string id) => Courses.Find(c => c.courseId == id);

        // Orchestrates the loading of all system data from the database
        public static void initLists()
        {
          
            init_shootingRanges();
            init_courseTemplates();
            init_syllabi();
            init_employees();
            init_customers();
            init_courses();
            init_registrations();
            init_retentionAlerts();
        }

        // Synchronizes customer data from SQL, including their latest course enrollment information
        public static void init_customers()
        {
            Customers.Clear(); // Refresh list to prevent stale or duplicate entries

            // Subquery logic ensures we only retrieve the most recent registration for each customer
            string query = @"
                SELECT c.*, LatestReg.courseId as currentEnroll, co.startDate as entCourseStart
                FROM dbo.customer c
                LEFT JOIN (
                    SELECT customerId, MAX(courseId) as courseId 
                    FROM dbo.Registration 
                    GROUP BY customerId
                ) LatestReg ON c.customerId = LatestReg.customerId
                LEFT JOIN dbo.course co ON LatestReg.courseId = co.courseId
                WHERE c.isActive = 1";

            SqlCommand cmd = new SqlCommand(query);
            SQL_CON SC = new SQL_CON();
            SqlDataReader rdr = SC.execute_query(cmd);

            while (rdr.Read())
            {
                try
                {
                    string cId = rdr["customerId"].ToString();

                    // Parse date fields while providing fallbacks for null values in the database
                    DateTime licExp = (rdr["licenseExpiryDate"] == DBNull.Value) ? DateTime.MinValue : Convert.ToDateTime(rdr["licenseExpiryDate"]);
                    DateTime regDate = (rdr["registrationDate"] == DBNull.Value) ? DateTime.MinValue : Convert.ToDateTime(rdr["registrationDate"]);

                    Customer cust = new Customer(
                        cId, rdr["firstName"].ToString(), rdr["lastName"].ToString(),
                        rdr["phoneNumber"].ToString(), rdr["email"].ToString(), rdr["address"].ToString(),
                        true, (rdr["leadStatusId"] == DBNull.Value) ? 0 : int.Parse(rdr["leadStatusId"].ToString()),
                        rdr["weaponLicenseNumber"].ToString(), licExp, DateTime.MinValue, regDate, DateTime.MinValue, false
                    );

                    // Map supplemental course assignment data
                    if (rdr["entCourseStart"] != DBNull.Value)
                        cust.entCourseStart = Convert.ToDateTime(rdr["entCourseStart"]);

                    if (rdr["currentEnroll"] != DBNull.Value)
                        cust.currentEnroll = rdr["currentEnroll"].ToString();

                    Customers.Add(cust);
                }
                catch { continue; } // Skip malformed rows to maintain list integrity
            }
        }

        // Populates the global Courses list from the database
        public static void init_courses()
        {
            Courses.Clear();
            SqlCommand c = new SqlCommand("SELECT * FROM dbo.course");
            SqlDataReader rdr = new SQL_CON().execute_query(c);

            while (rdr.Read())
            {
                ShootingRange loc = seekRange(rdr["locationID"].ToString());
                Employee instr = seekEmployee(rdr["instructorID"].ToString());
                CourseTemplate temp = seekTemplate(rdr["TemplateCode"].ToString());

                // Map integer database status to CourseStatus enum
                int sVal = int.Parse(rdr["courseStatusId"].ToString());

                Course co = new Course(
                    rdr["courseId"].ToString(),
                    DateTime.Parse(rdr["startDate"].ToString()),
                    DateTime.Parse(rdr["endDate"].ToString()),
                    (CourseStatus)sVal - 1,
                    int.Parse(rdr["currentEnrollment"].ToString()),
                    rdr["isProfitable"].ToString() == "1",
                    rdr["notes"].ToString(),
                    loc, instr, temp, false
                );
                Courses.Add(co);
            }
        }

        // Populates the global Employees list from the database
        public static void init_employees()
        {
            Employees.Clear();
            SqlCommand c = new SqlCommand("SELECT * FROM dbo.employee");
            SqlDataReader rdr = new SQL_CON().execute_query(c);
            while (rdr.Read())
            {
                string eId = rdr["employeeId"].ToString();
                EmployeeRole role = (EmployeeRole)int.Parse(rdr["roleId"].ToString());

                Employee e = new Employee(
                    eId, rdr["firstName"].ToString(), rdr["lastName"].ToString(),
                    rdr["phoneNumber"].ToString(), rdr["email"].ToString(), rdr["address"].ToString(),
                    rdr["password"].ToString(), double.Parse(rdr["baseSalary"].ToString()),
                    role, int.Parse(rdr["accessLevel"].ToString()), false, int.Parse(rdr["roleId"].ToString())
                );
                Employees.Add(e);
            }
        }

        // Background logic to scan for customers with expired licenses and generate retention alerts
        public static void PerformDailyMaintenance()
        {
            if (Customers == null) return;
            SQL_CON SC = new SQL_CON();

            foreach (Customer c in Customers)
            {
                if (c == null || string.IsNullOrEmpty(c.customerId)) continue;

                try
                {
                    // Generate a unique identifier for the maintenance alert limited to 20 characters
                    string shortId = c.customerId.Substring(Math.Max(0, c.customerId.Length - 4));
                    string maintenanceId = "M" + shortId + DateTime.Now.ToString("ddHHmm");

                    // Check if an alert for this customer/action already exists to prevent duplication
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM dbo.RetentionAlert WHERE alertId = @id");
                    checkCmd.Parameters.AddWithValue("@id", maintenanceId);

                    if (Convert.ToInt32(SC.execute_scalar(checkCmd)) == 0 && !c.IsLicenseValid())
                    {
                        // Generate alert object and save to DB
                        new RetentionAlert(maintenanceId, DateTime.Now, AlertType.LicenseExpiry,
                                           "Auto-Generated: License Expired", AlertStatus.Generated,
                                           DateTime.MinValue, c, true);
                    }
                }
                catch { continue; } // Suppress errors to ensure program startup remains unaffected
            }
        }

        
        public static void init_shootingRanges() { ShootingRanges.Clear(); }
        public static void init_courseTemplates() { CourseTemplates.Clear(); }
        public static void init_syllabi() { Syllabi.Clear(); }
        public static void init_registrations() { Registrations.Clear(); }
        public static void init_retentionAlerts() { RetentionAlerts.Clear(); }
    }
}