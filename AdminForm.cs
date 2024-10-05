using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class AdminForm : Form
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
        public AdminForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateCreateRoundRectRgn(0, 0, Width, Height, 20, 20));
            conn = new DatabaseHelper();

        }
    }
}

//        private void AdminForm_Load(object sender, EventArgs e)
//        {
//            LoadUserData();
//        }

//        //private void LoadUserData()
//        //{

//        //    string connectionString = "server=localhost;user=root;database=ticketing;port=3306;password=";
//        //    using (MySqlConnection conn = new MySqlConnection(connectionString))

//        //        try
//        //        {

//        //            conn.Open();
//        //            string query = "SELECT firstname, lastname, email FROM users WHERE status = 'active'";
//        //            MySqlDataAdapter adapter = new MySqlDataAdapter(query, connectionString);
//        //            DataTable dt = new DataTable();
//        //            dataGridView1.DataSource = dt;

//        //        }
//        //        catch (Exception ex)
//        //        {
//        //            MessageBox.Show("Error loading Customer Data:" + ex.Message);

//        //        }
//        //}


//        private void label1_Click(object sender, EventArgs e)
//        {
//            if (DialogResult.Yes == MessageBox.Show("Are you sure yu want to exit", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
//            {
//                Application.Exit();
//            }
//        }

//        private void button6_Click(object sender, EventArgs e)
//        {
//            if (DialogResult.Yes == MessageBox.Show("Are you sure you want to logout", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
//            {
//                Application.Exit();

//                Login log = new Login();
//                log.Show();
//                this.Hide();

//            }
//        }

//        private void customersBtn_Click(object sender, EventArgs e)
//        //{
//        //    this.panel5.BringToFront();
//        }

//        private void pricesBtn_Click(object sender, EventArgs e)
//        {

//        }

//        private void button2_Click(object sender, EventArgs e)
//        {
//            //this.panel3.BringToFront();
//        }

//        private void panel3_Paint(object sender, PaintEventArgs e)
//        {

//        }

//        private void updateBtn_Click(object sender, EventArgs e)
//        {
//            this.panel1.BringToFront();
//        }

//        private void close_Click(object sender, EventArgs e)
//        {
//            Application.Exit();
//        }

//        private void reportBtn_Click(object sender, EventArgs e)
//        {
//            this.panel4.BringToFront();
//        }

//        private void cancelEventBtn_Click(object sender, EventArgs e)
//        {
//            this.panel3.BringToFront();
//        }

//        private void BtnRefunds_Click(object sender, EventArgs e)
//        {
//            this.panel3.BringToFront();
//        }

//        private void CreateBTN_Click(object sender, EventArgs e)
//        {
//            string matchID = textmatch.Text.Trim();
//            string homeTeam = texthome.Text.Trim();
//            string awayTeam = textway.Text.Trim();
//            string venue = textvenue.Text.Trim();

//            // validate inputs
//            if (string.IsNullOrEmpty(matchID) || string.IsNullOrEmpty(homeTeam) ||
//                string.IsNullOrEmpty(awayTeam) || string.IsNullOrEmpty(venue))

//            {
//                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                return;
//            }


//            // SQL query to insert match details into Matches table
//            string query = "INSERT INTO matches (MatchID, Home_Team, Away_Team, Venue,) " +
//                                     "VALUES (@MatchID, @HomeTeam, @AwayTeam, @Venue)";

//            // Save to database
//            try
//            {
//                MySqlConnection connection = conn.OpenConnection();
//                {
//                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
//                    {
//                        // Add parameters to prevent SQL injection
//                        cmd.Parameters.AddWithValue("@MatchID", matchID);
//                        cmd.Parameters.AddWithValue("@HomeTeam", homeTeam);
//                        cmd.Parameters.AddWithValue("@AwayTeam", awayTeam);
//                        cmd.Parameters.AddWithValue("@Venue", venue);


//                        // Execute the query
//                        int rowsAffected = cmd.ExecuteNonQuery();

//                        if (rowsAffected > 0)
//                        {
//                            MessageBox.Show("Match created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
//                            ClearForm();
//                        }
//                        else
//                        {
//                            MessageBox.Show("Failed to create the match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//                        }
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
//            }
//        }

//        private void btnSearch_Click(object sender, EventArgs e)
//        {
//            string searchTerm = txtSearch.Text.Trim();

//            if (string.IsNullOrEmpty(searchTerm))
//            {
//                MessageBox.Show("Please enter a search term!");
//                return;
//            }

//            string connectionString = "server=localhost;user=root;database=ticketing;port=3306;password=";
//            using (MySqlConnection conn = new MySqlConnection(connectionString))
//            {
//                try
//                {
//                    conn.Open();
//                    string query = "SELECT userId, firstname, lastname, email, status FROM users WHERE firstname LIKE @SearchTerm OR email LIKE @SearchTerm";


//                    MySqlCommand cmd = new MySqlCommand(query, conn);

//                    cmd.Parameters.AddWithValue("@SearchTerm", "%" + searchTerm + "%");

//                    MySqlDataAdapter Adapter = new MySqlDataAdapter(cmd);
//                    DataTable dt = new DataTable();
//                    Adapter.Fill(dt);

//                    dataGridView1.DataSource = dt; // update dataGridview with search results  


//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Error searching customer data:" + ex.Message);
//                }
//            }
//        }
//        private void ClearForm()
//        {
//            textmatch.Clear();
//            texthome.Clear();
//            textway.Clear();
//            textvenue.Clear();

//        }

//        private void DeletBtn_Click(object sender, EventArgs e)
//        {
//            string userID = txtUserID.Text.Trim();

//            if (string.IsNullOrEmpty(userID))
//            {
//                MessageBox.Show("Please select a user to delete!");
//                return;
//            }
//            string connectionString = "server=localhost;user=root;database=ticketing;port=3306;password=";
//            using (MySqlConnection conn = new MySqlConnection(connectionString))
//            {
//                try
//                {
//                    conn.Open();
//                    // sql query to update the status of the user
//                    string query = "UPDATE users SET status= 'inactive' WHERE userID = @userID";


//                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@userID", userID);

//                        int rowsAffected = cmd.ExecuteNonQuery();

//                        if (rowsAffected > 0)
//                        {
//                            MessageBox.Show("Customer  deleted succesfully!");

//                            LoadUserData(); // refresh the datagridview
//                        }
//                        else
//                        {
//                            MessageBox.Show("No customer found with the given ID.");
//                        }
//                    }

//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Error deleting customer:" + ex.Message);
//                }


//                txtSearch.Clear();
//                txtUserID.Clear();
//            }
//        }

//        private void panel5_Paint(object sender, PaintEventArgs e)
//        {

//        }
//    }
//}
