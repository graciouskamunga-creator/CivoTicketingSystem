using MySql.Data.MySqlClient;
using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class Register : Form
    {
        private readonly DatabaseHelper _databaseHelper;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEclipse, int nHeightEclipse);

        public Register()
        {
            InitializeComponent();
            _databaseHelper = new DatabaseHelper();
            FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        private void reg_checkPass_CheckedChanged(object sender, EventArgs e)
        {
            TogglePasswordVisibility(reg_password, reg_showPass.Checked);
            TogglePasswordVisibility(reg_cpassword, reg_showPass.Checked);
        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void regBtn_Click(object sender, EventArgs e)
        {
            string username = reg_username.Text;
            string email = textemail.Text;
            string password = reg_password.Text;
            string confirmPassword = reg_cpassword.Text;

            if (!ValidateInputs(username, email, password, confirmPassword)) return;

            string hashedPassword = HashPassword(password);
            RegisterUser(username, hashedPassword, email);
        }

        private bool ValidateInputs(string username, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill out all required fields!");
                return false;
            }

            return true;
        }

        private void RegisterUser(string username, string hashedPassword, string email)
        {
            string userQuery = "INSERT INTO users(username, password, userType) VALUES (@username, @password,@usertype)";
            string adminQuery = "INSERT INTO admins(adminID, userID, email) VALUES (@adminID, @userID, @email)";

            try
            {
                using (MySqlConnection connection = _databaseHelper.OpenConnection())
                {
                    long userId = InsertUser(connection, userQuery, username, hashedPassword);
                    if (userId > 0)
                    {
                        InsertAdmin(connection, adminQuery, userId, email);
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

        private long InsertUser(MySqlConnection connection, string query, string username, string hashedPassword)
        {
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@password", hashedPassword);
                command.Parameters.AddWithValue("@usertype", 2);  // Assuming userType 2 for admin

                int result = command.ExecuteNonQuery();
                return result > 0 ? command.LastInsertedId : 0;
            }
        }

        private void InsertAdmin(MySqlConnection connection, string query, long userId, string email)
        {
            string adminQuery = "INSERT INTO admins(userID, email) VALUES (@userID, @email)";  // Removed adminID

            using (MySqlCommand command = new MySqlCommand(adminQuery, connection))
            {
                command.Parameters.AddWithValue("@userID", userId);
                command.Parameters.AddWithValue("@email", email);

                int result = command.ExecuteNonQuery();
                if (result > 0)
                {
                    MessageBox.Show("Registration successful!");
                    Login log = new Login();
                    log.Show();
                    Hide();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Failed to register admin.");
                }
            }
        }

        private bool AdminIDExists(MySqlConnection connection, long adminID)
        {
            string query = "SELECT COUNT(*) FROM admins WHERE adminID = @adminID";
            using (MySqlCommand command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@adminID", adminID);
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }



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

        private void reg_signBtn_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            Hide();
        }

        private void ClearFields()
        {
            reg_username.Clear();
            reg_password.Clear();
            reg_cpassword.Clear();
        }

        private void TogglePasswordVisibility(TextBox textBox, bool isVisible)
        {
            textBox.PasswordChar = isVisible ? '\0' : '*';
        }
    }
}
