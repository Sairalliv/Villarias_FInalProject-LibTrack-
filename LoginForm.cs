using System;
using System.Windows.Forms;

namespace LibTrack
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            btnLogin.FlatAppearance.BorderSize = 0;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter your username and password.";
                return;
            }

            var user = User.Login(username, password);

            if (user == null)
            {
                lblError.Text = "Invalid username or password.";
                txtPassword.Clear();
                return;
            }

            Session.UserId = user.Id;
            Session.UserName = user.Name;
            Session.Role = user.Role;
            Session.Course = user.Course;

            lblError.Text = "";
            this.Hide();

            if (user.Role == "Librarian" || user.Role == "Assistant")
                new LibrarianDashboard().ShowDialog();
            else
                new StudentDashboard().ShowDialog();

            this.Show();
            txtUsername.Clear();
            txtPassword.Clear();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var dlgChoose = new Form
            {
                Text = "Register New Account",
                Size = new System.Drawing.Size(400, 230),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false, MinimizeBox = false,
                BackColor = AppColors.White
            };

            var hdr = new Panel { Bounds = new System.Drawing.Rectangle(0, 0, 400, 50), BackColor = AppColors.DarkMaroon };
            hdr.Controls.Add(new Label { Text = "Register New Account", Font = AppFonts.SubHead, ForeColor = System.Drawing.Color.White, AutoSize = true, Location = new System.Drawing.Point(14, 14) });
            dlgChoose.Controls.Add(hdr);
            dlgChoose.Controls.Add(new Label { Text = "Register as:", Font = AppFonts.Body, ForeColor = AppColors.DarkText, AutoSize = true, Location = new System.Drawing.Point(24, 66) });

            var lblNote = new Label { Text = "* Requires librarian approval before login.", Font = new System.Drawing.Font("Segoe UI", 7.5f), ForeColor = AppColors.GrayText, AutoSize = true, Location = new System.Drawing.Point(24, 170) };
            dlgChoose.Controls.Add(lblNote);

            var btnStudent = new Button { Text = "Student", Bounds = new System.Drawing.Rectangle(20, 96, 108, 40), Font = AppFonts.Body, BackColor = AppColors.Available, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnStudent.FlatAppearance.BorderSize = 0;
            btnStudent.Click += (s2, e2) => { dlgChoose.Tag = "Student"; dlgChoose.Close(); };

            var btnTeacher = new Button { Text = "Teacher *", Bounds = new System.Drawing.Rectangle(138, 96, 108, 40), Font = AppFonts.Body, BackColor = System.Drawing.Color.FromArgb(0, 100, 160), ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnTeacher.FlatAppearance.BorderSize = 0;
            btnTeacher.Click += (s2, e2) => { dlgChoose.Tag = "Teacher"; dlgChoose.Close(); };

            var btnAssistant = new Button { Text = "Assistant *", Bounds = new System.Drawing.Rectangle(256, 96, 118, 40), Font = AppFonts.Body, BackColor = AppColors.Borrowed, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAssistant.FlatAppearance.BorderSize = 0;
            btnAssistant.Click += (s2, e2) => { dlgChoose.Tag = "Assistant"; dlgChoose.Close(); };

            dlgChoose.Controls.AddRange(new System.Windows.Forms.Control[] { btnStudent, btnTeacher, btnAssistant });
            dlgChoose.ShowDialog();

            string chosen = dlgChoose.Tag?.ToString();
            if (chosen == "Student")
            {
                var dlg = new AddUserForm("Student");
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    lblError.Text = "";
                    MessageBox.Show("Account created successfully. You can now log in.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (chosen == "Teacher")
            {
                var dlg = new TeacherRegisterForm();
                dlg.ShowDialog();
            }
            else if (chosen == "Assistant")
            {
                var dlg = new AssistantRegisterForm();
                dlg.ShowDialog();
            }
        }

        private void lblFooter_Click(object sender, EventArgs e)
        {

        }
    }
}
