namespace Email
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFrom = new TextBox();
            txtPassword = new TextBox();
            txtTo = new TextBox();
            txtSubject = new TextBox();
            txtBody = new TextBox();
            lblAttachment = new Label();
            btnBrowse = new Button();
            btnSend = new Button();
            label1 = new Label();
            label2 = new Label();
            lblDen = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(28, 38);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(260, 27);
            txtFrom.TabIndex = 0;
            txtFrom.TextChanged += textBox1_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(317, 105);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(272, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // txtTo
            // 
            txtTo.Location = new Point(317, 38);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(272, 27);
            txtTo.TabIndex = 2;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(28, 105);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(260, 27);
            txtSubject.TabIndex = 3;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(28, 183);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(561, 230);
            txtBody.TabIndex = 4;
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.Location = new Point(614, 80);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(134, 20);
            lblAttachment.TabIndex = 5;
            lblAttachment.Text = "Chưa chọn tệp nào";
            // 
            // btnBrowse
            // 
            btnBrowse.Location = new Point(614, 103);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(142, 29);
            btnBrowse.TabIndex = 6;
            btnBrowse.Text = "Chọn tệp đính kèm";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(654, 364);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(134, 49);
            btnSend.TabIndex = 7;
            btnSend.Text = "Gửi Email";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 15);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 8;
            label1.Text = "Người gửi";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(317, 82);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 9;
            label2.Text = "Mật khẩu";
            // 
            // lblDen
            // 
            lblDen.AutoSize = true;
            lblDen.Location = new Point(317, 15);
            lblDen.Name = "lblDen";
            lblDen.Size = new Size(36, 20);
            lblDen.TabIndex = 10;
            lblDen.Text = "Đến";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(28, 82);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 11;
            label4.Text = "Chủ đề";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 160);
            label5.Name = "label5";
            label5.Size = new Size(71, 20);
            label5.TabIndex = 12;
            label5.Text = "Nội dung";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(lblDen);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSend);
            Controls.Add(btnBrowse);
            Controls.Add(lblAttachment);
            Controls.Add(txtBody);
            Controls.Add(txtSubject);
            Controls.Add(txtTo);
            Controls.Add(txtPassword);
            Controls.Add(txtFrom);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFrom;
        private TextBox txtPassword;
        private TextBox txtTo;
        private TextBox txtSubject;
        private TextBox txtBody;
        private Label lblAttachment;
        private Button btnBrowse;
        private Button btnSend;
        private Label label1;
        private Label label2;
        private Label lblDen;
        private Label label4;
        private Label label5;
    }
}
