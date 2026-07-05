using System;
using System.IO;
using System.Windows.Forms;
using OfficeOpenXml;

namespace HostelManagementSystem_1
{
    public partial class BookingForm : Form
    {
        public BookingForm()
        {
            InitializeComponent();
            ExcelPackage.License.SetNonCommercialPersonal("Sowbharani");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (txtGuestName.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = @"C:\HostelData\Bookings.csv";
            System.IO.Directory.CreateDirectory(@"C:\HostelData");

            bool fileExists = System.IO.File.Exists(filePath);

            using (System.IO.StreamWriter sw =
                System.IO.File.AppendText(filePath))
            {
                if (!fileExists)
                    sw.WriteLine("Guest Name,Email,Room Type,Guests,Arrival,Departure");

                sw.WriteLine($"{txtGuestName.Text},{txtEmail.Text}," +
                    $"{txtRoomType.Text},{txtGuests.Text}," +
                    $"{dtpArrival.Value.ToShortDateString()}," +
                    $"{dtpDeparture.Value.ToShortDateString()}");
            }

            MessageBox.Show("Booking Saved Successfully!\nFile: C:\\HostelData\\Bookings.csv",
                "Saved!", MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            txtGuestName.Text = "";
            txtEmail.Text = "";
            txtRoomType.Text = "";
            txtGuests.Text = "";
        }

        private void BookingForm_Load(object sender, EventArgs e) { }
    }
}