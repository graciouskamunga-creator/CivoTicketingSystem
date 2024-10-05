using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class BookingForm : Form
    {
        private DatabaseHelper conn;
        public BookingForm()
        {
            InitializeComponent();
            conn = new DatabaseHelper();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void BOOKBTN_Click(object sender, EventArgs e)
        {
            string matchID= MatchID.Text;
            string seatnumber = textseat.Text;
            string ticketype = textticket.Text;
            decimal price = decimal.Parse(textprice.Text);
            string email = textemail.Text;


            if (string.IsNullOrEmpty(matchID) || string.IsNullOrEmpty(seatnumber) || string.IsNullOrEmpty(ticketype) 
               || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Email is required");
            }
            try
            {
                MySqlConnection connection = conn.OpenConnection();

                string query = "INSERT INTO bookings (matchID, seatnumber, ticketype, price) VALUES (@matchID,@seatnumber,@ticketType,@price)";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@matchID", matchID);
                    cmd.Parameters.AddWithValue("@Seatnumber", seatnumber);
                    cmd.Parameters.AddWithValue("@ticketType", ticketype);
                    cmd.Parameters.AddWithValue("@price", price);

                    MessageBox.Show("Ticket booked succesfully");


                }
            }catch (Exception ex)
            {
                MessageBox.Show("Failed to book ticket" + ex.Message);
            }


        }

        private void CANCELBTN_Click(object sender, EventArgs e)
        {
            string ticketID = textTicketID.Text;
            string email = textemail.Text;
            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Please enter your email to  cancel the booking");

                return;
            }

           
            // SQL query

            string query = "UPDATE tickets SET status ='cancelled' WHERE ticketID = @ticketID";

            try
            {
                MySqlConnection connection = conn.OpenConnection();

                MySqlParameter[] parameters = { new MySqlParameter("@ticket", ticketID) };

                bool isSuccess = conn.ExecuteNonQuery(query, parameters);  // Call the instance method

                if (isSuccess)
                {
                    MessageBox.Show("Ticket status updated to 'cancelled'");
                }
                else
                {
                    MessageBox.Show("Failed to cancel the ticket.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating ticket status: " + ex.Message);
            }
        }
    }
}

