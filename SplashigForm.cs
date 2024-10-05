using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CivoTicketingSystem
{
    public partial class SplashigForm : Form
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
        public SplashigForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            Region = System.Drawing.Region.FromHrgn(CreateCreateRoundRectRgn(0, 0, Width, Height, 20, 20));

        }



        private void SplashigForm_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void customersBtn_Click(object sender, EventArgs e)
        {
            Login lg = new Login();
            lg.Show();
            this.Hide();

        }

        private void CustomerBTN_Click(object sender, EventArgs e)
        {
            CustomerLogin Shot = new CustomerLogin();
            Shot.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}


