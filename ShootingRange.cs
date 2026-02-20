using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class ShootingRange
    {
        // --- Properties ---
        public string shootingRangeID { get; set; }
        public double hourlyCost { get; set; }
        public int lanesCount { get; set; }
        public RangeLocation location { get; set; }

        // --- Constructor ---
        // Initializes a shooting range instance and handles automatic database creation if flagged
        public ShootingRange(string id, double cost, int lanes, RangeLocation loc, bool is_new)
        {
            this.shootingRangeID = id;
            this.hourlyCost = cost;
            this.lanesCount = lanes;
            this.location = loc;

            if (is_new)
            {
                this.create_range();
            }
        }

        // Checks if a specific date and time slot is available for use
        public bool IsSlotAvailable(DateTime date)
        {
            return true; // Placeholder for slot availability logic
        }

        // --- Database Operations ---

        // Persists the shooting range record to the database using a stored procedure
        public void create_range()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_add_shooting_range @id, @cost, @lanes, @locId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Updates an existing shooting range record in the database
        public void Update_range()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_update_shooting_range @id, @cost, @lanes, @locId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Removes a shooting range record from the database
        public void Delete_range()
        {
            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_delete_shooting_range @id";
            c.Parameters.AddWithValue("@id", this.shootingRangeID);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Maps class properties to SQL stored procedure parameters
        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.shootingRangeID);
            c.Parameters.AddWithValue("@cost", this.hourlyCost);
            c.Parameters.AddWithValue("@lanes", this.lanesCount);

            // Mapping Enum locations to their corresponding database integer IDs
            int locId = 1;
            switch (this.location)
            {
                case RangeLocation.Herzliya: locId = 1; break;
                case RangeLocation.Azrikam: locId = 2; break;
            }
            c.Parameters.AddWithValue("@locId", locId);
        }
    }
}