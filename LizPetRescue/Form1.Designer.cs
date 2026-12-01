namespace LizPetRescue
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
            lblTitle = new Label();
            btnInfo = new Button();
            lblOliveName = new Label();
            picOlive = new PictureBox();
            lblOliveDetails = new Label();
            btnOlive = new Button();
            lblMiloName = new Label();
            picMilo = new PictureBox();
            lblMiloDetails = new Label();
            btnMilo = new Button();
            lblCleoName = new Label();
            picCleo = new PictureBox();
            lblCleoDetails = new Label();
            btnCleo = new Button();
            lblInterestedTitle = new Label();
            lstInterested = new ListBox();
            btnRemove = new Button();
            lblContactTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblAge = new Label();
            txtAge = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            btnSubmit = new Button();
            btnViewInquiries = new Button();
            ((System.ComponentModel.ISupportInitialize)picOlive).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picMilo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picCleo).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Georgia", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(37, 35);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(347, 51);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Liz Pet Rescue";
            // 
            // btnInfo
            // 
            btnInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnInfo.BackColor = Color.FromArgb(181, 139, 107);
            btnInfo.FlatAppearance.BorderSize = 0;
            btnInfo.FlatAppearance.MouseDownBackColor = Color.FromArgb(164, 122, 93);
            btnInfo.FlatStyle = FlatStyle.Flat;
            btnInfo.ForeColor = Color.White;
            btnInfo.Location = new Point(969, 50);
            btnInfo.Name = "btnInfo";
            btnInfo.Size = new Size(111, 36);
            btnInfo.TabIndex = 1;
            btnInfo.Text = "Info";
            btnInfo.UseVisualStyleBackColor = false;
            btnInfo.Click += btnInfo_Click;
            // 
            // lblOliveName
            // 
            lblOliveName.AutoSize = true;
            lblOliveName.Location = new Point(46, 121);
            lblOliveName.Name = "lblOliveName";
            lblOliveName.Size = new Size(51, 23);
            lblOliveName.TabIndex = 2;
            lblOliveName.Text = "Olive";
            // 
            // picOlive
            // 
            picOlive.Image = Properties.Resources.kitten01;
            picOlive.Location = new Point(46, 160);
            picOlive.Name = "picOlive";
            picOlive.Size = new Size(300, 300);
            picOlive.SizeMode = PictureBoxSizeMode.StretchImage;
            picOlive.TabIndex = 3;
            picOlive.TabStop = false;
            picOlive.MouseEnter += picOlive_MouseEnter;
            // 
            // lblOliveDetails
            // 
            lblOliveDetails.BackColor = Color.FromArgb(181, 58, 53);
            lblOliveDetails.ForeColor = Color.White;
            lblOliveDetails.Location = new Point(46, 160);
            lblOliveDetails.Name = "lblOliveDetails";
            lblOliveDetails.Padding = new Padding(8);
            lblOliveDetails.Size = new Size(300, 300);
            lblOliveDetails.TabIndex = 4;
            lblOliveDetails.Text = "details";
            lblOliveDetails.TextAlign = ContentAlignment.MiddleCenter;
            lblOliveDetails.Visible = false;
            lblOliveDetails.Click += lblOliveDetails_Click;
            lblOliveDetails.MouseLeave += lblOliveDetails_MouseLeave;
            // 
            // btnOlive
            // 
            btnOlive.BackColor = Color.FromArgb(181, 139, 107);
            btnOlive.FlatAppearance.BorderSize = 0;
            btnOlive.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 122, 93);
            btnOlive.FlatStyle = FlatStyle.Flat;
            btnOlive.ForeColor = Color.White;
            btnOlive.Location = new Point(46, 480);
            btnOlive.Name = "btnOlive";
            btnOlive.Size = new Size(300, 36);
            btnOlive.TabIndex = 5;
            btnOlive.Text = "I'm Interested";
            btnOlive.UseVisualStyleBackColor = false;
            btnOlive.Click += btnOlive_Click;
            // 
            // lblMiloName
            // 
            lblMiloName.AutoSize = true;
            lblMiloName.Location = new Point(415, 121);
            lblMiloName.Name = "lblMiloName";
            lblMiloName.Size = new Size(46, 23);
            lblMiloName.TabIndex = 6;
            lblMiloName.Text = "Milo";
            // 
            // picMilo
            // 
            picMilo.Image = Properties.Resources.kitten02;
            picMilo.Location = new Point(414, 160);
            picMilo.Name = "picMilo";
            picMilo.Size = new Size(300, 300);
            picMilo.SizeMode = PictureBoxSizeMode.StretchImage;
            picMilo.TabIndex = 7;
            picMilo.TabStop = false;
            picMilo.MouseEnter += picMilo_MouseEnter;
            // 
            // lblMiloDetails
            // 
            lblMiloDetails.BackColor = Color.FromArgb(181, 58, 53);
            lblMiloDetails.ForeColor = Color.White;
            lblMiloDetails.Location = new Point(413, 160);
            lblMiloDetails.Name = "lblMiloDetails";
            lblMiloDetails.Padding = new Padding(8);
            lblMiloDetails.Size = new Size(300, 300);
            lblMiloDetails.TabIndex = 8;
            lblMiloDetails.Text = "details";
            lblMiloDetails.TextAlign = ContentAlignment.MiddleCenter;
            lblMiloDetails.Visible = false;
            lblMiloDetails.MouseLeave += lblMiloDetails_MouseLeave;
            // 
            // btnMilo
            // 
            btnMilo.BackColor = Color.FromArgb(181, 139, 107);
            btnMilo.FlatAppearance.BorderSize = 0;
            btnMilo.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 122, 93);
            btnMilo.FlatStyle = FlatStyle.Flat;
            btnMilo.ForeColor = Color.White;
            btnMilo.Location = new Point(414, 480);
            btnMilo.Name = "btnMilo";
            btnMilo.Size = new Size(300, 36);
            btnMilo.TabIndex = 9;
            btnMilo.Text = "I'm Interested";
            btnMilo.UseMnemonic = false;
            btnMilo.UseVisualStyleBackColor = false;
            btnMilo.Click += btnMilo_Click;
            // 
            // lblCleoName
            // 
            lblCleoName.AutoSize = true;
            lblCleoName.Location = new Point(780, 121);
            lblCleoName.Name = "lblCleoName";
            lblCleoName.Size = new Size(45, 23);
            lblCleoName.TabIndex = 10;
            lblCleoName.Text = "Cleo";
            // 
            // picCleo
            // 
            picCleo.Image = Properties.Resources.kitten03;
            picCleo.Location = new Point(780, 160);
            picCleo.Name = "picCleo";
            picCleo.Size = new Size(300, 300);
            picCleo.SizeMode = PictureBoxSizeMode.StretchImage;
            picCleo.TabIndex = 11;
            picCleo.TabStop = false;
            picCleo.MouseEnter += picCleo_MouseEnter;
            // 
            // lblCleoDetails
            // 
            lblCleoDetails.BackColor = Color.FromArgb(181, 58, 53);
            lblCleoDetails.ForeColor = Color.White;
            lblCleoDetails.Location = new Point(780, 160);
            lblCleoDetails.Name = "lblCleoDetails";
            lblCleoDetails.Padding = new Padding(8);
            lblCleoDetails.Size = new Size(300, 300);
            lblCleoDetails.TabIndex = 12;
            lblCleoDetails.Text = "details";
            lblCleoDetails.TextAlign = ContentAlignment.MiddleCenter;
            lblCleoDetails.Visible = false;
            lblCleoDetails.MouseLeave += lblCleoDetails_MouseLeave;
            // 
            // btnCleo
            // 
            btnCleo.BackColor = Color.FromArgb(181, 139, 107);
            btnCleo.FlatAppearance.BorderSize = 0;
            btnCleo.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 122, 93);
            btnCleo.FlatStyle = FlatStyle.Flat;
            btnCleo.ForeColor = Color.White;
            btnCleo.Location = new Point(780, 480);
            btnCleo.Name = "btnCleo";
            btnCleo.Size = new Size(300, 36);
            btnCleo.TabIndex = 13;
            btnCleo.Text = "I'm Interested";
            btnCleo.UseVisualStyleBackColor = false;
            btnCleo.Click += btnCleo_Click;
            // 
            // lblInterestedTitle
            // 
            lblInterestedTitle.AutoSize = true;
            lblInterestedTitle.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblInterestedTitle.Location = new Point(46, 572);
            lblInterestedTitle.Name = "lblInterestedTitle";
            lblInterestedTitle.Size = new Size(111, 27);
            lblInterestedTitle.TabIndex = 14;
            lblInterestedTitle.Text = "Your Pet";
            // 
            // lstInterested
            // 
            lstInterested.FormattingEnabled = true;
            lstInterested.Location = new Point(46, 623);
            lstInterested.Name = "lstInterested";
            lstInterested.Size = new Size(300, 50);
            lstInterested.TabIndex = 15;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(181, 139, 37);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatAppearance.MouseOverBackColor = Color.FromArgb(181, 127, 97);
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(46, 689);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(94, 36);
            btnRemove.TabIndex = 16;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblContactTitle
            // 
            lblContactTitle.AutoSize = true;
            lblContactTitle.Font = new Font("Georgia", 13F, FontStyle.Bold);
            lblContactTitle.Location = new Point(414, 574);
            lblContactTitle.Name = "lblContactTitle";
            lblContactTitle.Size = new Size(307, 27);
            lblContactTitle.TabIndex = 17;
            lblContactTitle.Text = "Provide Your Information";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(413, 617);
            lblName.Name = "lblName";
            lblName.Size = new Size(91, 23);
            lblName.TabIndex = 18;
            lblName.Text = "Full Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(414, 643);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 30);
            txtName.TabIndex = 19;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Location = new Point(416, 689);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(42, 23);
            lblAge.TabIndex = 20;
            lblAge.Text = "Age";
            // 
            // txtAge
            // 
            txtAge.Location = new Point(414, 715);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(300, 30);
            txtAge.TabIndex = 21;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(415, 761);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(59, 23);
            lblPhone.TabIndex = 22;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(416, 790);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(298, 30);
            txtPhone.TabIndex = 23;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(780, 617);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 23);
            lblEmail.TabIndex = 24;
            lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(780, 643);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(300, 30);
            txtEmail.TabIndex = 25;
            // 
            // lblAddress
            // 
            lblAddress.AccessibleRole = AccessibleRole.Border;
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(780, 689);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(74, 23);
            lblAddress.TabIndex = 26;
            lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(780, 715);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(298, 30);
            txtAddress.TabIndex = 27;
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.FromArgb(181, 139, 107);
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 122, 93);
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.ForeColor = Color.White;
            btnSubmit.Location = new Point(780, 784);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(94, 36);
            btnSubmit.TabIndex = 28;
            btnSubmit.Text = "Submit";
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnViewInquiries
            // 
            btnViewInquiries.BackColor = Color.FromArgb(181, 139, 107);
            btnViewInquiries.FlatAppearance.BorderSize = 0;
            btnViewInquiries.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 122, 93);
            btnViewInquiries.FlatStyle = FlatStyle.Flat;
            btnViewInquiries.ForeColor = Color.White;
            btnViewInquiries.Location = new Point(909, 784);
            btnViewInquiries.Name = "btnViewInquiries";
            btnViewInquiries.Size = new Size(169, 36);
            btnViewInquiries.TabIndex = 29;
            btnViewInquiries.Text = "View Inquiries";
            btnViewInquiries.UseVisualStyleBackColor = false;
            btnViewInquiries.Click += btnViewInquiries_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 238, 233);
            ClientSize = new Size(1132, 919);
            Controls.Add(btnViewInquiries);
            Controls.Add(btnSubmit);
            Controls.Add(txtAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtAge);
            Controls.Add(lblAge);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblContactTitle);
            Controls.Add(btnRemove);
            Controls.Add(lstInterested);
            Controls.Add(lblInterestedTitle);
            Controls.Add(btnCleo);
            Controls.Add(lblCleoDetails);
            Controls.Add(picCleo);
            Controls.Add(lblCleoName);
            Controls.Add(btnMilo);
            Controls.Add(lblMiloDetails);
            Controls.Add(picMilo);
            Controls.Add(lblMiloName);
            Controls.Add(btnOlive);
            Controls.Add(lblOliveDetails);
            Controls.Add(picOlive);
            Controls.Add(lblOliveName);
            Controls.Add(btnInfo);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Liz Pet Rescue";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picOlive).EndInit();
            ((System.ComponentModel.ISupportInitialize)picMilo).EndInit();
            ((System.ComponentModel.ISupportInitialize)picCleo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Button btnInfo;
        private Label lblOliveName;
        private PictureBox picOlive;
        private Label lblOliveDetails;
        private Button btnOlive;
        private Label lblMiloName;
        private PictureBox picMilo;
        private Label lblMiloDetails;
        private Button btnMilo;
        private Label lblCleoName;
        private PictureBox picCleo;
        private Label lblCleoDetails;
        private Button btnCleo;
        private Label lblInterestedTitle;
        private ListBox lstInterested;
        private Button btnRemove;
        private Label lblContactTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblAge;
        private TextBox txtAge;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnSubmit;
        private Button btnViewInquiries;
    }
}
