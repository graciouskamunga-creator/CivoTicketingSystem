using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class UpcomingMatches : UserControl
    {


        public UpcomingMatches()
        {

            InitializeComponent();
        }

        private void UpcomingMatches_Load(object sender, EventArgs e)
        {

            LoadMatches();
        }

        // load all upcoming matches on form load into datagridview
        private void LoadMatches()
        {
            try
            {

                string connectionString = "server=localhost;user=root;database=civodt;port=3306;password=";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT matchID, home_Team, away_Team, venue from matches WHERE matchID >= matchID";
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dvgMatches.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading matches: " + ex.Message);
            }
            {

            }
        }


        // search button click event to apply filters
        private void button1_Click(object sender, EventArgs e)
        {
            ApplySearchFilters();
        }
        // Method to apply search filters and load matches based on user input
        private void ApplySearchFilters()
        {
            string matchID = txtSearch.Text.Trim();   // Assuming there's a TextBox for matchID
            string venue = txtvenue.Text.Trim();       // Assuming there's a TextBox for venue

            try
            {
                string connectionString = "server=localhost;user=root;database=civodt;port=3306;password=";
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // SQL query to filter by matchID and venue
                    string query = "SELECT matchID, home_Team, away_Team, venue " + "FROM matches " +
                                   "WHERE matchID = @matchID AND venue LIKE @venue";


                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Adding parameters for matchID and venue
                        cmd.Parameters.AddWithValue("@matchID", matchID);
                        cmd.Parameters.AddWithValue("@venue", "%" + venue + "%");  // Using wildcard to allow partial match for venue

                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            // Bind the data to the DataGridView
                            dvgMatches.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error applying search filters: " + ex.Message);
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoadMatches();  // reload the dtagridview

        }
    }
}
