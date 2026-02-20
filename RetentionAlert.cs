using System;
using System.Data.SqlClient;

namespace shooterCourses
{
    public class RetentionAlert
    {
        // --- Properties ---
        public string alertId { get; set; }
        public DateTime creationDate { get; set; }
        public AlertType type { get; set; }
        public string content { get; set; }
        public AlertStatus status { get; set; }
        public DateTime sentDate { get; set; }
        public Customer customer { get; set; }

        // --- Constructor ---
        // Initializes the alert and handles automatic database creation for new instances
        public RetentionAlert(string id, DateTime createDate, AlertType t, string text, AlertStatus stat, DateTime sent, Customer cust, bool is_new)
        {
            this.alertId = id;
            this.creationDate = createDate;
            this.type = t;
            this.content = text;
            this.status = stat;
            this.sentDate = sent;
            this.customer = cust;

            if (is_new)
            {
                this.create_alert();
            }
        }

        // --- Database Operations ---

        // Adds the alert record to the database using a stored procedure
        public void create_alert()
        {
            if (this.customer == null) return;

            try
            {
                SqlCommand c = new SqlCommand();
                c.CommandText = "EXECUTE SP_add_retention_alert @id, @createDate, @content, @sentDate, @custId, @typeId, @statId";
                AddSqlParameters(c);
                SQL_CON SC = new SQL_CON();
                SC.execute_non_query(c);
            }
            catch (SqlException ex)
            {
                // Suppress duplicate key errors to prevent background maintenance crashes
                if (ex.Number != 2627 && ex.Number != 2601)
                {
                    throw ex;
                }
            }
        }

        // Updates the existing alert record in the database
        public void Update_alert()
        {
            if (this.customer == null) return;

            SqlCommand c = new SqlCommand();
            c.CommandText = "EXECUTE SP_update_retention_alert @id, @createDate, @content, @sentDate, @custId, @typeId, @statId";
            AddSqlParameters(c);
            SQL_CON SC = new SQL_CON();
            SC.execute_non_query(c);
        }

        // Maps class properties to SQL command parameters
        private void AddSqlParameters(SqlCommand c)
        {
            c.Parameters.AddWithValue("@id", this.alertId);
            c.Parameters.AddWithValue("@createDate", (this.creationDate.Year < 1900) ? DateTime.Now : this.creationDate);
            c.Parameters.AddWithValue("@content", this.content ?? "");
            c.Parameters.AddWithValue("@sentDate", (this.sentDate.Year < 1900) ? (object)DBNull.Value : this.sentDate);
            c.Parameters.AddWithValue("@custId", this.customer.customerId);
            c.Parameters.AddWithValue("@typeId", (int)this.type + 1);
            c.Parameters.AddWithValue("@statId", (int)this.status + 1);
        }

        // Marks the alert as sent and updates the notification timestamp
        public void SendNotification()
        {
            this.status = AlertStatus.Sent;
            this.sentDate = DateTime.Now;
            this.Update_alert();
        }
    }
}