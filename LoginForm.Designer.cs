namespace LibTrack
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            leftPanel = new Panel();
            lblDesc = new Label();
            lblDivider = new Label();
            lblTagline = new Label();
            lblAppName = new Label();
            rightPanel = new Panel();
            lblFooter = new Label();
            btnRegister = new Button();
            btnLogin = new Button();
            lblError = new Label();
            chkShowPassword = new CheckBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtUsername = new TextBox();
            lblUsername = new Label();
            lblSubtitle = new Label();
            lblWelcome = new Label();
            leftPanel.SuspendLayout();
            rightPanel.SuspendLayout();
            SuspendLayout();
            // 
            // leftPanel
            // 
            leftPanel.BackColor = Color.FromArgb(107, 0, 0);
            leftPanel.Controls.Add(lblDesc);
            leftPanel.Controls.Add(lblDivider);
            leftPanel.Controls.Add(lblTagline);
            leftPanel.Controls.Add(lblAppName);
            leftPanel.Location = new Point(0, 0);
            leftPanel.Margin = new Padding(3, 4, 3, 4);
            leftPanel.Name = "leftPanel";
            leftPanel.Size = new Size(309, 726);
            leftPanel.TabIndex = 0;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 8.5F);
            lblDesc.ForeColor = Color.FromArgb(240, 210, 160);
            lblDesc.Location = new Point(34, 327);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(186, 60);
            lblDesc.TabIndex = 3;
            lblDesc.Text = "Manage books, borrowing,\r\nfines, and consultations\r\nin one place.";
            // 
            // lblDivider
            // 
            lblDivider.BackColor = Color.FromArgb(201, 162, 39);
            lblDivider.Location = new Point(34, 307);
            lblDivider.Name = "lblDivider";
            lblDivider.Size = new Size(206, 3);
            lblDivider.TabIndex = 2;
            // 
            // lblTagline
            // 
            lblTagline.AutoSize = true;
            lblTagline.Font = new Font("Segoe UI", 10F);
            lblTagline.ForeColor = Color.FromArgb(245, 230, 180);
            lblTagline.Location = new Point(34, 264);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(227, 23);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Library Management System";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(34, 187);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(210, 62);
            lblAppName.TabIndex = 0;
            lblAppName.Text = "LibTrack";
            // 
            // rightPanel
            // 
            rightPanel.BackColor = Color.White;
            rightPanel.Controls.Add(lblFooter);
            rightPanel.Controls.Add(btnRegister);
            rightPanel.Controls.Add(btnLogin);
            rightPanel.Controls.Add(lblError);
            rightPanel.Controls.Add(chkShowPassword);
            rightPanel.Controls.Add(txtPassword);
            rightPanel.Controls.Add(lblPassword);
            rightPanel.Controls.Add(txtUsername);
            rightPanel.Controls.Add(lblUsername);
            rightPanel.Controls.Add(lblSubtitle);
            rightPanel.Controls.Add(lblWelcome);
            rightPanel.Location = new Point(309, 0);
            rightPanel.Margin = new Padding(3, 4, 3, 4);
            rightPanel.Name = "rightPanel";
            rightPanel.Size = new Size(514, 726);
            rightPanel.TabIndex = 1;
            // 
            // lblFooter
            // 
            lblFooter.AutoSize = true;
            lblFooter.Font = new Font("Segoe UI", 8.5F);
            lblFooter.ForeColor = Color.FromArgb(120, 120, 120);
            lblFooter.Location = new Point(102, 641);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(280, 20);
            lblFooter.TabIndex = 9;
            lblFooter.Text = "LibTrack v3.0  •  For authorized users only";
            lblFooter.Click += lblFooter_Click;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(250, 247, 242);
            btnRegister.Cursor = Cursors.Hand;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 9F);
            btnRegister.ForeColor = Color.FromArgb(107, 0, 0);
            btnRegister.Location = new Point(57, 531);
            btnRegister.Margin = new Padding(3, 4, 3, 4);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(377, 45);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "New User? Create an account";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(201, 162, 39);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(57, 460);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(377, 59);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.ForeColor = Color.FromArgb(192, 57, 43);
            lblError.Location = new Point(57, 429);
            lblError.Name = "lblError";
            lblError.Size = new Size(0, 20);
            lblError.TabIndex = 8;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 8.5F);
            chkShowPassword.ForeColor = Color.FromArgb(120, 120, 120);
            chkShowPassword.Location = new Point(57, 393);
            chkShowPassword.Margin = new Padding(3, 4, 3, 4);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(134, 24);
            chkShowPassword.TabIndex = 2;
            chkShowPassword.Text = "Show password";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(250, 247, 242);
            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(57, 339);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(377, 30);
            txtPassword.TabIndex = 1;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(34, 34, 34);
            lblPassword.Location = new Point(57, 309);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(85, 23);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(250, 247, 242);
            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(57, 243);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(377, 30);
            txtUsername.TabIndex = 0;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(34, 34, 34);
            lblUsername.Location = new Point(57, 213);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(89, 23);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(120, 120, 120);
            lblSubtitle.Location = new Point(57, 147);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(188, 23);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Sign in to your account";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(107, 0, 0);
            lblWelcome.Location = new Point(57, 93);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(221, 41);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "Welcome Back";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(823, 722);
            Controls.Add(rightPanel);
            Controls.Add(leftPanel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LibTrack - Login";
            leftPanel.ResumeLayout(false);
            leftPanel.PerformLayout();
            rightPanel.ResumeLayout(false);
            rightPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel    leftPanel;
        private System.Windows.Forms.Panel    rightPanel;
        private System.Windows.Forms.Label    lblAppName;
        private System.Windows.Forms.Label    lblTagline;
        private System.Windows.Forms.Label    lblDivider;
        private System.Windows.Forms.Label    lblDesc;
        private System.Windows.Forms.Label    lblWelcome;
        private System.Windows.Forms.Label    lblSubtitle;
        private System.Windows.Forms.Label    lblUsername;
        private System.Windows.Forms.TextBox  txtUsername;
        private System.Windows.Forms.Label    lblPassword;
        private System.Windows.Forms.TextBox  txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label    lblError;
        private System.Windows.Forms.Button   btnLogin;
        private System.Windows.Forms.Button   btnRegister;
        private System.Windows.Forms.Label    lblFooter;
    }
}
