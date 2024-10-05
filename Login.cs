using MySql.Data.MySqlClient;
using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class Login : Form
    {
        private readonly DatabaseHelper _databaseHelper;

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEclipse, int nHeightEclipse);

        public Login()
        {
            InitializeComponent();
            _databaseHelper = new DatabaseHelper();
            FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        private void close_Click(object sender, EventArgs e) => Application.Exit();

        private void reg_signupBtn_Click(object sender, EventArgs e)
        {
            var registerForm = new Register();
            registerForm.Show();
            Hide();
        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            string username = reg_username.Text.Trim();
            string password = reg_password.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your username and password!");
                return;
            }

            string hashedPassword = HashPassword(password);

            if (ValidateLogin(username, hashedPassword))
            {
                MessageBox.Show("Login Successfull!");
                var adminForm = new AdminForm();
                adminForm.Show();
                Hide();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        private bool ValidateLogin(string username, string hashedPassword)
        {
            try
            {
                using (MySqlConnection connection = _databaseHelper.OpenConnection())
                {
                    const string query = "SELECT password FROM users WHERE username = @username";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            string storedHashedPassword = result.ToString();
                            return storedHashedPassword == hashedPassword;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error has occurred while logging in: {ex.Message}");
            }

            return false;
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                var builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void ClearFields()
        {
            reg_username.Clear();
            reg_password.Clear();
        }
    }
}
