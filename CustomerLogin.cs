using MySql.Data.MySqlClient;
using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions; //include regex
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class CustomerLogin : Form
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
        public CustomerLogin()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateCreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = textusername.Text;
            string password = reg_password.Text;

            // validate inputs

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password!");
                return;
            }

            // hashing the password
            string hashedPassword = HashPassword(password);

            // Check credentials
            if (ValidateLogin(username, hashedPassword))
            {
                MessageBox.Show("Login Successfull!");

                // Display customer Dashboard
                Customerdash login = new Customerdash();
                login.Show();
                this.Hide();
                Clearfields();

            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        // Function to validate email format using Regex
       

        // Function to validate the login credentials by checking the email and hashed password in the database
        private bool ValidateLogin(string username, string hashedPassword)
        {
            bool isAuthenticated = false;

            try
            {
                MySqlConnection connection = conn.OpenConnection();
                string query = "SELECT password FROM users WHERE username = @username";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@username", username);

                    object result = cmd.ExecuteScalar(); // Retrieve the stored password

                    if (result != null && result.ToString() == hashedPassword)
                    {
                        isAuthenticated = true;
                    }
                }
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error has occurred while logging in: " + ex.Message);
            }

            return isAuthenticated;
        }

        // fucntion to hash the password
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void Clearfields()
        {
            textusername.Text = "";
            reg_password.Text = "";
        }

        private void reg_signupBtn_Click(object sender, EventArgs e)
        {
            CustomerRegister far = new CustomerRegister();
            far.Show();
            this.Hide();
        }

        private void reg_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void reg_ShowPass_CheckedChanged(object sender, EventArgs e)
        {
            reg_password.PasswordChar = reg_ShowPass.Checked ? '\0' : '*';
        }
    }
}










