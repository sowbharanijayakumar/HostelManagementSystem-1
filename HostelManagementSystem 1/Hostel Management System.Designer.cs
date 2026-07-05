namespace HostelManagementSystem_1
{
    partial class HostelManagementSystem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HostelManagementSystem));
            menuStrip1 = new MenuStrip();
            bookingToolStripMenuItem = new ToolStripMenuItem();
            guestToolStripMenuItem = new ToolStripMenuItem();
            roomToolStripMenuItem = new ToolStripMenuItem();
            staffToolStripMenuItem = new ToolStripMenuItem();
            paymentToolStripMenuItem = new ToolStripMenuItem();
            loginToolStripMenuItem = new ToolStripMenuItem();
            viewDataToolStripMenuItem = new ToolStripMenuItem();
            imageList1 = new ImageList(components);
            label1 = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();

            menuStrip1.BackColor = Color.FromArgb(224, 224, 224);
            menuStrip1.Items.AddRange(new ToolStripItem[] {
                bookingToolStripMenuItem,
                guestToolStripMenuItem,
                roomToolStripMenuItem,
                staffToolStripMenuItem,
                paymentToolStripMenuItem,
                loginToolStripMenuItem,
                viewDataToolStripMenuItem
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(8, 3, 0, 3);
            menuStrip1.Size = new Size(1370, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";

            bookingToolStripMenuItem.BackColor = Color.DarkGray;
            bookingToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bookingToolStripMenuItem.ForeColor = Color.Black;
            bookingToolStripMenuItem.Name = "bookingToolStripMenuItem";
            bookingToolStripMenuItem.Size = new Size(79, 24);
            bookingToolStripMenuItem.Text = "Booking";
            bookingToolStripMenuItem.Click += bookingToolStripMenuItem_Click;

            guestToolStripMenuItem.BackColor = Color.FromArgb(224, 224, 224);
            guestToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            guestToolStripMenuItem.Name = "guestToolStripMenuItem";
            guestToolStripMenuItem.Size = new Size(62, 24);
            guestToolStripMenuItem.Text = "Guest";
            guestToolStripMenuItem.Click += guestToolStripMenuItem_Click;

            roomToolStripMenuItem.BackColor = Color.Silver;
            roomToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            roomToolStripMenuItem.Name = "roomToolStripMenuItem";
            roomToolStripMenuItem.Size = new Size(63, 24);
            roomToolStripMenuItem.Text = "Room";
            roomToolStripMenuItem.Click += roomToolStripMenuItem_Click;

            staffToolStripMenuItem.BackColor = Color.FromArgb(224, 224, 224);
            staffToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            staffToolStripMenuItem.Name = "staffToolStripMenuItem";
            staffToolStripMenuItem.Size = new Size(55, 24);
            staffToolStripMenuItem.Text = "Staff";
            staffToolStripMenuItem.Click += staffToolStripMenuItem_Click;

            paymentToolStripMenuItem.BackColor = Color.DarkGray;
            paymentToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            paymentToolStripMenuItem.Name = "paymentToolStripMenuItem";
            paymentToolStripMenuItem.Size = new Size(83, 24);
            paymentToolStripMenuItem.Text = "Payment";
            paymentToolStripMenuItem.Click += paymentToolStripMenuItem_Click;

            loginToolStripMenuItem.Name = "loginToolStripMenuItem";
            loginToolStripMenuItem.Size = new Size(49, 24);
            loginToolStripMenuItem.Text = "Login";
            loginToolStripMenuItem.Click += loginToolStripMenuItem_Click;

            viewDataToolStripMenuItem.BackColor = Color.FromArgb(224, 224, 224);
            viewDataToolStripMenuItem.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            viewDataToolStripMenuItem.Name = "viewDataToolStripMenuItem";
            viewDataToolStripMenuItem.Size = new Size(90, 24);
            viewDataToolStripMenuItem.Text = "View Data";
            viewDataToolStripMenuItem.Click += viewDataToolStripMenuItem_Click;

            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;

            label1.AutoSize = true;
            label1.BackColor = Color.Silver;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(556, 62);
            label1.Name = "label1";
            label1.Size = new Size(287, 30);
            label1.TabIndex = 1;
            label1.Text = "Hostel Management System";

            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1370, 749);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = Color.White;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4);
            Name = "HostelManagementSystem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hostel Management System";
            WindowState = FormWindowState.Maximized;
            Load += HostelManagementSystem_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem bookingToolStripMenuItem;
        private ToolStripMenuItem guestToolStripMenuItem;
        private ToolStripMenuItem roomToolStripMenuItem;
        private ToolStripMenuItem staffToolStripMenuItem;
        private ToolStripMenuItem paymentToolStripMenuItem;
        private ImageList imageList1;
        private Label label1;
        private ToolStripMenuItem loginToolStripMenuItem;
        private ToolStripMenuItem viewDataToolStripMenuItem;
    }
}