using System;
using System.Windows.Forms;

namespace HostelManagementSystem_1
{
    public partial class StaffForm : Form
    {
        public StaffForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtStaffID.Text == "" || txtStaffName.Text == "")
            {
                MessageBox.Show("Please fill all fields!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string filePath = @"C:\HostelData\Staff.csv";
            System.IO.Directory.CreateDirectory(@"C:\HostelData");

            bool fileExists = System.IO.File.Exists(filePath);

            using (System.IO.StreamWriter sw =
                System.IO.File.AppendText(filePath))
            {
                if (!fileExists)
                    sw.WriteLine("Staff ID,Staff Name,Phone,Role");

                sw.WriteLine($"{txtStaffID.Text},{txtStaffName.Text}," +
                    $"{txtPhone.Text},{txtRole.Text}");
            }

            MessageBox.Show("Staff Saved to Excel!\nFile: C:\\HostelData\\Staff.csv",
                "Saved!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            txtStaffID.Text = "";
            txtStaffName.Text = "";
            txtPhone.Text = "";
            txtRole.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtStaffID.Text = "";
            txtStaffName.Text = "";
            txtPhone.Text = "";
            txtRole.Text = "";
        }

        
        }
    }
