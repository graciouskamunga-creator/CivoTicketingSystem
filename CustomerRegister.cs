using MySql.Data.MySqlClient;
using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions; // Include regex
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class CustomerRegister : Form
    {
        private DatabaseHelper conn;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]

        private static extern IntPtr CreateCreateRoundRectRgn
           (
           int nLeftRect,
           int nTopRect,
           int nRightRect,
           int nBottomRect,
           int nWidthEclipse,
           int nHeightEclipse
           );
        public CustomerRegister()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateCreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        private void reg_signBtn_Click(object sender, EventArgs e)
        {
            CustomerLogin lee = new CustomerLogin();
            lee.Show();
            this.Hide();
        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void regBtn_Click(object sender, EventArgs e)
        {
            string username = textusername.Text;
            string firstname = txtFirstname.Text;
            string lastname = txtLastname.Text;
            string email = reg_email.Text;
            string password = reg_password.Text;
            string confirmPassword = reg_cpassword.Text;

            // Validate input
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match");
                return; // Exit method to prevent further execution
            }

            if (string.IsNullOrWhiteSpace(firstname) || string.IsNullOrWhiteSpace(lastname) ||
                string.IsNullOrWhiteSpace(email)|| string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill out all required fields");
                return; // Exit method to prevent further execution
            }


            // Hash the password
            string hashedPassword = HashPassword(password);

            // Insert into users table
            string userQuery = "INSERT INTO users(username, password) VALUES (@username, @password)";
            string customerQuery = "INSERT INTO customers(customerID, userID, email, firstname, lastname) VALUES(@customerID, @userID, @email, @firstname, @lastname)";

            try
            {
                MySqlConnection connection = conn.OpenConnection();

                // First insert into the users table
                long userId = 0; // Variable to hold the user ID
                using (MySqlCommand userCmd = new MySqlCommand(userQuery, connection))
                {
                    userCmd.Parameters.AddWithValue("@username", username);
                    userCmd.Parameters.AddWithValue("@password", hashedPassword);
                    int userResult = userCmd.ExecuteNonQuery();

                    if (userResult > 0)
                    {
                        // Get the last inserted user ID
                        userId = userCmd.LastInsertedId;
   
                        int customerID = (int)userId; // Or assign as per your logic

                        // Now insert into the customers table
                        using (MySqlCommand customerCmd = new MySqlCommand(customerQuery, connection))
                        {
                            customerCmd.Parameters.AddWithValue("@customerID", customerID); // Use the customer ID
                            customerCmd.Parameters.AddWithValue("@userID", userId); // Use the user ID
                            customerCmd.Parameters.AddWithValue("@Email", email);
                            customerCmd.Parameters.AddWithValue("@firstname", firstname);
                            customerCmd.Parameters.AddWithValue("@lastname", lastname);

                            int customerResult = customerCmd.ExecuteNonQuery();

                            if (customerResult > 0)
                            {
                                MessageBox.Show("Registration successfull!");
                                CustomerLogin log = new CustomerLogin();
                                log.Show();
                                this.Hide();
                                Clearfields();
                            }
                            else
                            {
                                MessageBox.Show("Failed to register customer.");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Failed to register user.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error has occurred! " + ex.Message);
            }
        }

        // function to hash the password 
        private string HashPassword(string Password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(Password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();

            }
        }
        private void reg_showPass_CheckedChanged(object sender, EventArgs e)
        {
            reg_password.PasswordChar = reg_showPass.Checked ? '\0' : '*';
            reg_cpassword.PasswordChar = reg_showPass.Checked ? '\0' : '*';
        }

        private void CustomerRegister_Load(object sender, EventArgs e)
        {

        }

        private void Clearfields()
        {
            reg_email.Text = "";
            reg_password.Text = "";
            txtFirstname.Text = "";
            txtLastname.Text = "";

        }
    }
}

