using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace HostelManagementSystem_1
{
    public partial class ViewDataForm : Form
    {
        private ComboBox cmbSelect;
        private DataGridView dgvData;
        private Button btnLoad;
        private Label lblTitle;

        public ViewDataForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Form properties
            this.Text = "View Hostel Data";
            this.Size = new System.Drawing.Size(800, 500);
            this.BackColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title Label
            lblTitle = new Label();
            lblTitle.Text = "View Hostel Data";
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(250, 20);
            lblTitle.Size = new System.Drawing.Size(300, 35);
            this.Controls.Add(lblTitle);

            // ComboBox
            cmbSelect = new ComboBox();
            cmbSelect.Location = new System.Drawing.Point(50, 70);
            cmbSelect.Size = new System.Drawing.Size(200, 30);
            cmbSelect.Items.AddRange(new object[] {
                "Bookings", "Guests", "Rooms", "Staff", "Payments"
            });
            cmbSelect.SelectedIndex = 0;
            this.Controls.Add(cmbSelect);

            // Load Button
            btnLoad = new Button();
            btnLoad.Text = "Load Data";
            btnLoad.Location = new System.Drawing.Point(270, 68);
            btnLoad.Size = new System.Drawing.Size(100, 30);
            btnLoad.BackColor = System.Drawing.Color.Blue;
            btnLoad.ForeColor = System.Drawing.Color.White;
            btnLoad.Click += BtnLoad_Click;
            this.Controls.Add(btnLoad);

            // DataGridView
            dgvData = new DataGridView();
            dgvData.Location = new System.Drawing.Point(20, 120);
            dgvData.Size = new System.Drawing.Size(750, 300);
            dgvData.BackgroundColor = System.Drawing.Color.White;
            dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.Add(dgvData);
        }

        private void BtnLoad_Click(object sender, EventArgs e)
        {
            string fileName = cmbSelect.SelectedItem.ToString();

            string csvPath = $@"C:\HostelData\{fileName}.csv";
            string xlsxPath = $@"C:\HostelData\{fileName}.xlsx";

            string filePath = "";

            if (File.Exists(csvPath))
                filePath = csvPath;
            else if (File.Exists(xlsxPath))
                filePath = xlsxPath;
            else
            {
                MessageBox.Show("No data found! Please add data first.",
                    "Info", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            DataTable dt = new DataTable();
            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length == 0) return;

            // Headers
            string[] headers = lines[0].Split(',');
            int colCount = headers.Length;
            foreach (string header in headers)
                dt.Columns.Add(header.Trim());

            // Data rows
            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrEmpty(lines[i])) continue;

                string[] row = lines[i].Split(',');

                // Column count match pannunga
                DataRow dr = dt.NewRow();
                for (int j = 0; j < colCount; j++)
                {
                    if (j < row.Length)
                        dr[j] = row[j].Trim();
                    else
                        dr[j] = "";
                }
                dt.Rows.Add(dr);
            }

            dgvData.DataSource = dt;
            MessageBox.Show($"{fileName} data loaded successfully!",
                "Success", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}