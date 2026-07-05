namespace HostelManagementSystem_1
{
    partial class BookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtGuestName = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtEmail = new TextBox();
            txtRoomType = new TextBox();
            txtGuests = new TextBox();
            btnSubmit = new Button();
            label7 = new Label();
            dtpArrival = new DateTimePicker();
            dtpDeparture = new DateTimePicker();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(97, 81);
            label1.Name = "label1";
            label1.Size = new Size(87, 17);
            label1.TabIndex = 0;
            label1.Text = "Guest Name:";
            // 
            // txtGuestName
            // 
            txtGuestName.BackColor = Color.White;
            txtGuestName.ForeColor = Color.Black;
            txtGuestName.Location = new Point(229, 75);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(172, 23);
            txtGuestName.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(97, 125);
            label2.Name = "label2";
            label2.Size = new Size(50, 17);
            label2.TabIndex = 2;
            label2.Text = "Email :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(97, 288);
            label3.Name = "label3";
            label3.Size = new Size(57, 17);
            label3.TabIndex = 3;
            label3.Text = "Arrival :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(97, 229);
            label4.Name = "label4";
            label4.Size = new Size(57, 17);
            label4.TabIndex = 4;
            label4.Text = "Guests :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(97, 173);
            label5.Name = "label5";
            label5.Size = new Size(81, 17);
            label5.TabIndex = 5;
            label5.Text = "Room Type:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(97, 338);
            label6.Name = "label6";
            label6.Size = new Size(71, 15);
            label6.TabIndex = 6;
            label6.Text = "Departure :";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.White;
            txtEmail.ForeColor = Color.Black;
            txtEmail.Location = new Point(229, 125);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(172, 23);
            txtEmail.TabIndex = 7;
            // 
            // txtRoomType
            // 
            txtRoomType.BackColor = Color.White;
            txtRoomType.ForeColor = Color.Black;
            txtRoomType.Location = new Point(229, 173);
            txtRoomType.Name = "txtRoomType";
            txtRoomType.Size = new Size(172, 23);
            txtRoomType.TabIndex = 8;
            // 
            // txtGuests
            // 
            txtGuests.BackColor = Color.White;
            txtGuests.ForeColor = Color.Black;
            txtGuests.Location = new Point(229, 228);
            txtGuests.Name = "txtGuests";
            txtGuests.Size = new Size(172, 23);
            txtGuests.TabIndex = 9;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(128, 128, 255);
            btnSubmit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSubmit.Location = new Point(184, 396);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(100, 33);
            btnSubmit.TabIndex = 12;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Black;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(184, 26);
            label7.Name = "label7";
            label7.Size = new Size(113, 21);
            label7.TabIndex = 13;
            label7.Text = "Booking Form";
            // 
            // dtpArrival
            // 
            dtpArrival.CalendarMonthBackground = Color.Silver;
            dtpArrival.CalendarTitleBackColor = Color.Silver;
            dtpArrival.CalendarTitleForeColor = SystemColors.ActiveCaption;
            dtpArrival.CalendarTrailingForeColor = Color.FromArgb(224, 224, 224);
            dtpArrival.Location = new Point(229, 284);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.Size = new Size(172, 23);
            dtpArrival.TabIndex = 14;
            // 
            // dtpDeparture
            // 
            dtpDeparture.CalendarMonthBackground = Color.Silver;
            dtpDeparture.CalendarTitleBackColor = Color.Silver;
            dtpDeparture.Location = new Point(229, 332);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new Size(172, 23);
            dtpDeparture.TabIndex = 15;
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(484, 461);
            Controls.Add(dtpDeparture);
            Controls.Add(dtpArrival);
            Controls.Add(label7);
            Controls.Add(btnSubmit);
            Controls.Add(txtGuests);
            Controls.Add(txtRoomType);
            Controls.Add(txtEmail);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtGuestName);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "BookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hostel Booking";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtGuestName;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtEmail;
        private TextBox txtRoomType;
        private TextBox txtGuests;
        private Button btnSubmit;
        private Label label7;
        private DateTimePicker dtpArrival;
        private DateTimePicker dtpDeparture;
    }
}