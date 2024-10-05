using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class Customerdash : Form
    {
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
        public Customerdash()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateCreateRoundRectRgn(0, 0, Width, Height, 20, 20));
        }

        private void customerdash_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void cancelEventBtn_Click(object sender, EventArgs e)
        {
             //this.panel15.BringToFront();
        }

        private void reportBtn_Click(object sender, EventArgs e)
        {

        }

        private void updateBtn_Click(object sender, EventArgs e)
        {

        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Are you sure you want to logout", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {

                Login log = new Login();
                log.Show();
                this.Hide();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Are you sure, you want to exit", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
            {

                Application.Exit();


            }

        }

        private void MybookingBtn_Click(object sender, EventArgs e)
        {
           // this.panel6.BringToFront();


        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void UpcomingBtn_Click(object sender, EventArgs e)
        {
            //this.panel7.BringToFront();

        }

        private void label1_Click_3(object sender, EventArgs e)
        {

        }

        private void notificationBtn_Click(object sender, EventArgs e)
        {
            // this.panel3.BringToFront();        
        }
        private void upcomingMatches1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void payBtn_Click(object sender, EventArgs e)
        {
           // this.panel5.BringToFront(); 

        }

        private void upcomingMatches2_Load(object sender, EventArgs e)
        {

        }

        private void myBookings1_Load(object sender, EventArgs e)
        {

        }

        private void notifications1_Load(object sender, EventArgs e)
        {

        }

        private void ticketBooking1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           // this.panel4.BringToFront();
        }
    }
}
