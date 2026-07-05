namespace HostelManagementSystem_1
{
    public partial class HostelManagementSystem : Form
    {
        public HostelManagementSystem()
        {
            InitializeComponent();
        }

        private void bookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BookingForm bf = new BookingForm();
            bf.ShowDialog();
        }
        private void guestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GuestForm gf = new GuestForm();
            gf.ShowDialog();
        }

        private void roomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RoomForm rf = new RoomForm();
            rf.ShowDialog();
        }

        private void staffToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StaffForm sf = new StaffForm();
            sf.ShowDialog();
        }

        private void paymentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PaymentForm pf = new PaymentForm();
            pf.ShowDialog();
        }

        private void HostelManagementSystem_Load(object sender, EventArgs e)
        {

        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoginForm lf = new LoginForm();
            lf.ShowDialog();
        }
        private void viewDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewDataForm vf = new ViewDataForm();
            vf.ShowDialog();
        }
    }
}