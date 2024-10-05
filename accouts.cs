using MySql.Data.MySqlClient;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
namespace CivoTicketingSystem
{
    public partial class accouts : UserControl
    {
        private DatabaseHelper conn;
        public accouts()
        {
            InitializeComponent();
            conn = new DatabaseHelper();


        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void BookBtn_Click(object sender, EventArgs e)
        {
            string firstname = txtname.Text;
            string lastname = txtlast.Text;
            string email = txtemail.Text;
            string password = txtpass.Text;


            // Hash the password
            string hashedPassword = HashPassword(password);

            // query update account details
            string query = "UPDATE users SET firstname=@firstname, lastname=@lastname, password=@password WHERE email= @email";
            {
                try
                {

                    MySqlConnection connection = conn.OpenConnection();
                    MySqlCommand cmd = new MySqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@firstname", firstname);
                    cmd.Parameters.AddWithValue("@lastname", lastname);
                    cmd.Parameters.AddWithValue("@email", email);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);

                    Clearfields();


                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Updated successfully!");

                    }
                    else
                    {
                        MessageBox.Show("No matching records found!");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error:" + ex.Message);
                }
            }
        }
        // Function to hash password using SHA256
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
        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        //Clear fields 

        private void Clearfields()
        {

            txtname.Text = "";
            txtlast.Text = "";
            txtemail.Text = "";
            txtpass.Text = "";

        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void reg_ShowPass_CheckedChanged(object sender, EventArgs e)
        {
            // reg_CheckPass.PasswordChar = reg_CheckPass.Checked ? '\0' : '*';
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpass_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtemail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtlast_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}


