using System;
using System.Windows.Forms;

namespace HostelManagementSystem_1
{
    public partial class PaymentForm : Form
    {
        public PaymentForm()
        {
            InitializeComponent();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            if (txtPaymentID.Text == "" || txtGuestName.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = @"C:\HostelData\Payments.csv";
            System.IO.Directory.CreateDirectory(@"C:\HostelData");

            bool fileExists = System.IO.File.Exists(filePath);

            using (System.IO.StreamWriter sw =
                System.IO.File.AppendText(filePath))
            {
                if (!fileExists)
                    sw.WriteLine("Payment ID,Guest Name,Room No,Amount,Date");

                sw.WriteLine($"{txtPaymentID.Text},{txtGuestName.Text}," +
                    $"{txtRoomNo.Text},{txtAmount.Text}," +
                    $"{dtpDate.Value.ToShortDateString()}");
            }

            MessageBox.Show("Payment Saved to Excel!\nFile: C:\\HostelData\\Payments.csv",
                "Saved!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPaymentID.Text = "";
            txtGuestName.Text = "";
            txtRoomNo.Text = "";
            txtAmount.Text = "";
        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        
    }

}