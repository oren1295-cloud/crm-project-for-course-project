using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace shooterCourses
{
    public partial class NewCustomer : Form
    {
        private Customer existingCustomer;

        public NewCustomer()
        {
            InitializeComponent();
        }

        public NewCustomer(Customer c)
        {
            InitializeComponent();
            this.existingCustomer = c;
            FillFormFields();
            this.Text = "Edit Customer Details";
            button2.Text = "Update Details"; // Changes button text in Edit Mode
        }

        private void FillFormFields()
        {
            if (existingCustomer != null)
            {
                // Mapping object properties to form fields
                id.Text = existingCustomer.customerId;
                id.Enabled = false; // ID cannot be changed once created
                firstname.Text = existingCustomer.firstName;
                lastname.Text = existingCustomer.lastName;
                phonenumber.Text = existingCustomer.phoneNumber;
                address.Text = existingCustomer.address;
                email.Text = existingCustomer.email;
                weaponlicensenum.Text = existingCustomer.weaponLicenseNumber;
                expirydate.Text = existingCustomer.licenseExpiryDate.ToShortDateString();
            }
        }

        private void ProcessSaveLogic()
        {
            // 1. MANDATORY FIELD VALIDATION
            if (string.IsNullOrWhiteSpace(id.Text) ||
                string.IsNullOrWhiteSpace(firstname.Text) ||
                string.IsNullOrWhiteSpace(lastname.Text) ||
                string.IsNullOrWhiteSpace(phonenumber.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(address.Text) ||
                string.IsNullOrWhiteSpace(weaponlicensenum.Text) ||
                string.IsNullOrWhiteSpace(expirydate.Text))
            {
                MessageBox.Show("All fields are mandatory!", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (existingCustomer != null) // EDIT MODE
                {
                    existingCustomer.firstName = firstname.Text.Trim();
                    existingCustomer.lastName = lastname.Text.Trim();
                    existingCustomer.phoneNumber = phonenumber.Text.Trim();
                    existingCustomer.email = email.Text.Trim();
                    existingCustomer.address = address.Text.Trim();
                    existingCustomer.weaponLicenseNumber = weaponlicensenum.Text.Trim();

                    if (DateTime.TryParse(expirydate.Text, out DateTime newExp))
                        existingCustomer.licenseExpiryDate = newExp;

                    existingCustomer.Update_customer();
                    MessageBox.Show("Customer details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else // ADD MODE
                {
                    DateTime exp = DateTime.TryParse(expirydate.Text, out DateTime d) ? d : DateTime.Now;

                    // String ID preserves leading zeros and matches the Customer class constructor
                    Customer newCust = new Customer(
                        id.Text,
                        firstname.Text.Trim(),
                        lastname.Text.Trim(),
                        phonenumber.Text.Trim(),
                        email.Text.Trim(),
                        address.Text.Trim(),
                        true, 1,
                        weaponlicensenum.Text.Trim(),
                        exp,
                        DateTime.Now,
                        DateTime.Now,
                        DateTime.Now,
                        true
                    );

                    MessageBox.Show("New customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while saving: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ProcessSaveLogic();
        }

        private void NewCustomer_Load(object sender, EventArgs e)
        {

        }
    }
}