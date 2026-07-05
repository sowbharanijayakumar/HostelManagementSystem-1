namespace HostelManagementSystem_1
{
    partial class PaymentForm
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
            txtPaymentID = new TextBox();
            txtGuestName = new TextBox();
            txtRoomNo = new TextBox();
            txtAmount = new TextBox();
            dtpDate = new DateTimePicker();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(133, 36);
            label1.Name = "label1";
            label1.Size = new Size(211, 25);
            label1.TabIndex = 0;
            label1.Text = "Payment Management";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(73, 97);
            label2.Name = "label2";
            label2.Size = new Size(88, 17);
            label2.TabIndex = 1;
            label2.Text = "Payment ID :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(73, 158);
            label3.Name = "label3";
            label3.Size = new Size(91, 17);
            label3.TabIndex = 2;
            label3.Text = "Guest Name :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(73, 218);
            label4.Name = "label4";
            label4.Size = new Size(74, 17);
            label4.TabIndex = 3;
            label4.Text = "Room No :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(73, 278);
            label5.Name = "label5";
            label5.Size = new Size(66, 17);
            label5.TabIndex = 4;
            label5.Text = "Amount :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(73, 340);
            label6.Name = "label6";
            label6.Size = new Size(45, 17);
            label6.TabIndex = 5;
            label6.Text = "Date :";
            // 
            // txtPaymentID
            // 
            txtPaymentID.Location = new Point(218, 96);
            txtPaymentID.Name = "txtPaymentID";
            txtPaymentID.Size = new Size(173, 23);
            txtPaymentID.TabIndex = 6;
            // 
            // txtGuestName
            // 
            txtGuestName.Location = new Point(218, 158);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(173, 23);
            txtGuestName.TabIndex = 7;
            // 
            // txtRoomNo
            // 
            txtRoomNo.Location = new Point(218, 212);
            txtRoomNo.Name = "txtRoomNo";
            txtRoomNo.Size = new Size(173, 23);
            txtRoomNo.TabIndex = 8;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(218, 277);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(173, 23);
            txtAmount.TabIndex = 9;
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(218, 340);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(173, 23);
            dtpDate.TabIndex = 10;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 192, 255);
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.Location = new Point(108, 403);
            button1.Name = "button1";
            button1.Size = new Size(75, 36);
            button1.TabIndex = 11;
            button1.Text = "Pay Now";
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnPay_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Gray;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(257, 403);
            button2.Name = "button2";
            button2.Size = new Size(87, 36);
            button2.TabIndex = 12;
            button2.Text = "Clear";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btnClear_Click;
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(64, 64, 64);
            ClientSize = new Size(484, 461);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dtpDate);
            Controls.Add(txtAmount);
            Controls.Add(txtRoomNo);
            Controls.Add(txtGuestName);
            Controls.Add(txtPaymentID);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.White;
            Name = "PaymentForm";
            Text = "PaymentForm";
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
        private TextBox txtPaymentID;
        private TextBox txtGuestName;
        private TextBox txtRoomNo;
        private TextBox txtAmount;
        private DateTimePicker dtpDate;
        private Button button1;
        private Button button2;
    }
}