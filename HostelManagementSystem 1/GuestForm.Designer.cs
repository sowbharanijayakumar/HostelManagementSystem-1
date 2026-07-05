namespace HostelManagementSystem_1
{
    partial class GuestForm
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtGuestID = new TextBox();
            txtGuestName = new TextBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            dtpCheckIn = new DateTimePicker();
            dtpCheckOut = new DateTimePicker();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(143, 22);
            label1.Name = "label1";
            label1.Size = new Size(182, 25);
            label1.TabIndex = 0;
            label1.Text = "Guest Management";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(63, 75);
            label2.Name = "label2";
            label2.Size = new Size(69, 17);
            label2.TabIndex = 1;
            label2.Text = "Guest ID :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(63, 128);
            label3.Name = "label3";
            label3.Size = new Size(91, 17);
            label3.TabIndex = 2;
            label3.Text = "Guest Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(63, 184);
            label4.Name = "label4";
            label4.Size = new Size(55, 17);
            label4.TabIndex = 3;
            label4.Text = "Phone :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(63, 248);
            label5.Name = "label5";
            label5.Size = new Size(65, 17);
            label5.TabIndex = 4;
            label5.Text = "Address :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(63, 312);
            label6.Name = "label6";
            label6.Size = new Size(68, 17);
            label6.TabIndex = 5;
            label6.Text = "Check-in :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(63, 368);
            label7.Name = "label7";
            label7.Size = new Size(77, 17);
            label7.TabIndex = 6;
            label7.Text = "Check-out :";
            // 
            // txtGuestID
            // 
            txtGuestID.BackColor = Color.FromArgb(224, 224, 224);
            txtGuestID.Location = new Point(208, 74);
            txtGuestID.Name = "txtGuestID";
            txtGuestID.Size = new Size(180, 23);
            txtGuestID.TabIndex = 7;
            // 
            // txtGuestName
            // 
            txtGuestName.BackColor = Color.FromArgb(224, 224, 224);
            txtGuestName.Location = new Point(208, 128);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(180, 23);
            txtGuestName.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.BackColor = Color.FromArgb(224, 224, 224);
            txtPhone.Location = new Point(208, 184);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(180, 23);
            txtPhone.TabIndex = 9;
            // 
            // txtAddress
            // 
            txtAddress.BackColor = Color.FromArgb(224, 224, 224);
            txtAddress.Location = new Point(208, 247);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(180, 23);
            txtAddress.TabIndex = 10;
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Location = new Point(208, 306);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(180, 23);
            dtpCheckIn.TabIndex = 11;
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Location = new Point(208, 364);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(180, 23);
            dtpCheckOut.TabIndex = 12;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 128, 255);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Black;
            button1.Location = new Point(79, 414);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 13;
            button1.Text = "Save";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnSave_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.Black;
            button2.Location = new Point(195, 414);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 14;
            button2.Text = "Delete";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnDelete_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Gray;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.Black;
            button3.Location = new Point(327, 414);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 15;
            button3.Text = "Clear";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnClear_Click;
            // 
            // GuestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(484, 461);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dtpCheckOut);
            Controls.Add(dtpCheckIn);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(txtGuestName);
            Controls.Add(txtGuestID);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "GuestForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtGuestID;
        private TextBox txtGuestName;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private DateTimePicker dtpCheckIn;
        private DateTimePicker dtpCheckOut;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}