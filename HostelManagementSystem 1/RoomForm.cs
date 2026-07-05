using System;
using System.Windows.Forms;

namespace HostelManagementSystem_1
{
    public partial class RoomForm : Form
    {
        public RoomForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtRoomNo.Text == "" || txtRoomType.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = @"C:\HostelData\Rooms.csv";
            System.IO.Directory.CreateDirectory(@"C:\HostelData");

            bool fileExists = System.IO.File.Exists(filePath);

            using (System.IO.StreamWriter sw =
                System.IO.File.AppendText(filePath))
            {
                if (!fileExists)
                    sw.WriteLine("Room No,Room Type,Price,Status");

                sw.WriteLine($"{txtRoomNo.Text},{txtRoomType.Text}," +
                    $"{txtPrice.Text},{txtStatus.Text}");
            }

            MessageBox.Show("Room Saved to Excel!\nFile: C:\\HostelData\\Rooms.csv",
                "Saved!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtRoomNo.Text = "";
            txtRoomType.Text = "";
            txtPrice.Text = "";
            txtStatus.Text = "";
            MessageBox.Show("Cleared!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtRoomNo.Text = "";
            txtRoomType.Text = "";
            txtPrice.Text = "";
            txtStatus.Text = "";
        }

        
    }
}