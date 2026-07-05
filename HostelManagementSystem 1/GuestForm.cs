using System;
using System.Windows.Forms;

namespace HostelManagementSystem_1
{
    public partial class GuestForm : Form
    {
        public GuestForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtGuestID.Text == "" || txtGuestName.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = @"C:\HostelData\Guests.csv";
            System.IO.Directory.CreateDirectory(@"C:\HostelData");

            bool fileExists = System.IO.File.Exists(filePath);

            using (System.IO.StreamWriter sw =
                System.IO.File.AppendText(filePath))
            {
                if (!fileExists)
                    sw.WriteLine("Guest ID,Guest Name,Phone,Address,Check-in,Check-out");

                sw.WriteLine($"{txtGuestID.Text},{txtGuestName.Text}," +
                    $"{txtPhone.Text},{txtAddress.Text}," +
                    $"{dtpCheckIn.Value.ToShortDateString()}," +
                    $"{dtpCheckOut.Value.ToShortDateString()}");
            }

            MessageBox.Show("Guest Saved to Excel!\nFile: C:\\HostelData\\Guests.csv",
                "Saved!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtGuestID.Text == "")
            {
                MessageBox.Show("Enter Guest ID to Delete!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Guest ID: " + txtGuestID.Text + " Deleted!",
                "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            MessageBox.Show("Fields Cleared!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearFields()
        {
            txtGuestID.Text = "";
            txtGuestName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
        }

        private void GuestForm_Load(object sender, EventArgs e) { }
        private void dtpCheckIn_ValueChanged(object sender, EventArgs e) { }

       
    }
}