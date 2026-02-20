using shooterCourses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace shooterCourses
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Set up login stored procedure
            string query = "SP_Employee_Login";
            SqlCommand cmd = new SqlCommand(query);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", textBox5.Text);
            cmd.Parameters.AddWithValue("@pass", textBox6.Text);

            SQL_CON SC = new SQL_CON();

            try
            {
                SqlDataReader rdr = SC.execute_query(cmd);

                if (rdr != null && rdr.Read())
                {
                    string employeeName = rdr["firstName"].ToString();

                    // Load all data into memory lists upon successful login
                    Program.initLists();

                    rdr.Close();
                    AfterEntry nextForm = new AfterEntry(employeeName);
                    nextForm.Show();
                    this.Hide();
                }
                else
                {
                    // Credentials did not match
                    MessageBox.Show("Incorrect Employee ID or Password.", "Login Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Error: " + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // If the box is checked, UseSystemPasswordChar will be false (text visible)
            // If the box is unchecked, UseSystemPasswordChar will be true (characters hidden)
            textBox6.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Mask password characters by default on load
            textBox6.UseSystemPasswordChar = true;
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }
    }
}