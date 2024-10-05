using MailKit.Net.Imap;
using MailKit;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public class FetchCustomersEmails
    {
        private string imapServer;
        private int port;
        private string email;
        private string password;
        private DatabaseHelper conn;

        public FetchCustomersEmails(string imapServer, int port, string email, string password, DatabaseHelper databaseHelper)
        {
            this.imapServer = imapServer;
            this.port = port;
            this.email = email;
            this.password = password;
            this.conn = databaseHelper;
        }

        // Correctly fetching emails
        //public List<CustomerEmails> FetchCustomersEmails()
        //{
        //    List<CustomerEmails> customerEmails = new List<CustomerEmails>();

        //    using (var client = new ImapClient())
        //    {
        //        client.Connect(imapServer, port, true);
        //        client.Authenticate(email, password);

        //        var inbox = client.Inbox;
        //        inbox.Open(FolderAccess.ReadOnly);

        //        for (int i = 0; i < inbox.Count; i++)
        //        {
        //            var message = inbox.GetMessage(i);
        //            var customerEmail = new CustomerEmails
        //            {
        //                EmailAddress = message.From.ToString(),
        //                Subject = message.Subject,
        //                Body = message.TextBody,
        //                ReceivedDate = message.Date.DateTime
        //            };

        //            customerEmails.Add(customerEmail);
        //            InsertEmailIntoDatabase(customerEmail);  // Pass the object not class name
        //        }

        //        client.Disconnect(true);
        //    }

        //    return customerEmails;
        //}

        // Correctly inserting email into the database
        private void InsertEmailIntoDatabase(CustomerEmails email)
        {
            try
            {
                using (MySqlConnection connection = conn.OpenConnection())
                {
                    string query = "INSERT INTO CustomerEmails (EmailAddress, Subject, Body, ReceivedDate) VALUES (@EmailAddress, @Subject, @Body, @ReceivedDate)";

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@EmailAddress", email.EmailAddress);
                        cmd.Parameters.AddWithValue("@Subject", email.Subject);
                        cmd.Parameters.AddWithValue("@Body", email.Body);
                        cmd.Parameters.AddWithValue("@ReceivedDate", email.ReceivedDate);

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting email into the database: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null)
                {
                   // conn.CloseConnectio();  // Ensure CloseConnection exists in DatabaseHelper
                }
            }
        }
    }
   
}
