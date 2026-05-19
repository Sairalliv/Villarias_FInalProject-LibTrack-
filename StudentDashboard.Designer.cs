namespace LibTrack
{
    partial class StudentDashboard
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
            this.panelSidebar      = new System.Windows.Forms.Panel();
            this.lblAppName        = new System.Windows.Forms.Label();
            this.lblRole           = new System.Windows.Forms.Label();
            this.lblDivider        = new System.Windows.Forms.Label();
            this.btnDashboard      = new System.Windows.Forms.Button();
            this.btnCatalog        = new System.Windows.Forms.Button();
            this.btnBorrowings     = new System.Windows.Forms.Button();
            this.btnMyFines        = new System.Windows.Forms.Button();
            this.btnConsultation   = new System.Windows.Forms.Button();
            this.btnChat           = new System.Windows.Forms.Button();
            this.btnLogout         = new System.Windows.Forms.Button();
            this.panelHeader       = new System.Windows.Forms.Panel();
            this.lblHeaderTitle    = new System.Windows.Forms.Label();
            this.lblUserInfo       = new System.Windows.Forms.Label();
            this.panelHeaderBorder = new System.Windows.Forms.Label();
            this.panelContent      = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();

            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(107, 0, 0);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.btnChat);
            this.panelSidebar.Controls.Add(this.btnConsultation);
            this.panelSidebar.Controls.Add(this.btnMyFines);
            this.panelSidebar.Controls.Add(this.btnBorrowings);
            this.panelSidebar.Controls.Add(this.btnCatalog);
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.lblDivider);
            this.panelSidebar.Controls.Add(this.lblRole);
            this.panelSidebar.Controls.Add(this.lblAppName);
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name     = "panelSidebar";
            this.panelSidebar.Size     = new System.Drawing.Size(230, 760);
            this.panelSidebar.TabIndex = 0;

            this.lblAppName.AutoSize  = true;
            this.lblAppName.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location  = new System.Drawing.Point(20, 24);
            this.lblAppName.Name      = "lblAppName";
            this.lblAppName.Size      = new System.Drawing.Size(120, 32);
            this.lblAppName.TabIndex  = 0;
            this.lblAppName.Text      = "LibTrack";

            this.lblRole.AutoSize  = true;
            this.lblRole.Font      = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(245, 230, 180);
            this.lblRole.Location  = new System.Drawing.Point(22, 58);
            this.lblRole.Name      = "lblRole";
            this.lblRole.Size      = new System.Drawing.Size(60, 14);
            this.lblRole.TabIndex  = 1;
            this.lblRole.Text      = "STUDENT";

            this.lblDivider.BackColor = System.Drawing.Color.FromArgb(201, 162, 39);
            this.lblDivider.Location  = new System.Drawing.Point(15, 80);
            this.lblDivider.Name      = "lblDivider";
            this.lblDivider.Size      = new System.Drawing.Size(200, 1);
            this.lblDivider.TabIndex  = 2;

            this.btnDashboard.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnDashboard.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor             = System.Drawing.Color.White;
            this.btnDashboard.Location              = new System.Drawing.Point(0, 92);
            this.btnDashboard.Name                  = "btnDashboard";
            this.btnDashboard.Size                  = new System.Drawing.Size(230, 44);
            this.btnDashboard.TabIndex              = 3;
            this.btnDashboard.Text                  = "   Dashboard";
            this.btnDashboard.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.Click                += new System.EventHandler(this.btnDashboard_Click);

            this.btnCatalog.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnCatalog.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatalog.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCatalog.ForeColor             = System.Drawing.Color.White;
            this.btnCatalog.Location              = new System.Drawing.Point(0, 138);
            this.btnCatalog.Name                  = "btnCatalog";
            this.btnCatalog.Size                  = new System.Drawing.Size(230, 44);
            this.btnCatalog.TabIndex              = 4;
            this.btnCatalog.Text                  = "   Browse Catalog";
            this.btnCatalog.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCatalog.UseVisualStyleBackColor = false;
            this.btnCatalog.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnCatalog.Click                += new System.EventHandler(this.btnCatalog_Click);

            this.btnBorrowings.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnBorrowings.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowings.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBorrowings.ForeColor             = System.Drawing.Color.White;
            this.btnBorrowings.Location              = new System.Drawing.Point(0, 184);
            this.btnBorrowings.Name                  = "btnBorrowings";
            this.btnBorrowings.Size                  = new System.Drawing.Size(230, 44);
            this.btnBorrowings.TabIndex              = 5;
            this.btnBorrowings.Text                  = "   My Borrowings";
            this.btnBorrowings.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowings.UseVisualStyleBackColor = false;
            this.btnBorrowings.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnBorrowings.Click                += new System.EventHandler(this.btnBorrowings_Click);

            this.btnMyFines.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnMyFines.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyFines.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnMyFines.ForeColor             = System.Drawing.Color.White;
            this.btnMyFines.Location              = new System.Drawing.Point(0, 230);
            this.btnMyFines.Name                  = "btnMyFines";
            this.btnMyFines.Size                  = new System.Drawing.Size(230, 44);
            this.btnMyFines.TabIndex              = 6;
            this.btnMyFines.Text                  = "   My Fines";
            this.btnMyFines.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMyFines.UseVisualStyleBackColor = false;
            this.btnMyFines.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnMyFines.Click                += new System.EventHandler(this.btnMyFines_Click);

            this.btnConsultation.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnConsultation.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultation.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnConsultation.ForeColor             = System.Drawing.Color.White;
            this.btnConsultation.Location              = new System.Drawing.Point(0, 276);
            this.btnConsultation.Name                  = "btnConsultation";
            this.btnConsultation.Size                  = new System.Drawing.Size(230, 44);
            this.btnConsultation.TabIndex              = 7;
            this.btnConsultation.Text                  = "   Request Consultation";
            this.btnConsultation.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConsultation.UseVisualStyleBackColor = false;
            this.btnConsultation.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnConsultation.Click                += new System.EventHandler(this.btnConsultation_Click);

            this.btnChat.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnChat.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnChat.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnChat.ForeColor             = System.Drawing.Color.White;
            this.btnChat.Location              = new System.Drawing.Point(0, 322);
            this.btnChat.Name                  = "btnChat";
            this.btnChat.Size                  = new System.Drawing.Size(230, 44);
            this.btnChat.TabIndex              = 8;
            this.btnChat.Text                  = "   Chat";
            this.btnChat.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChat.UseVisualStyleBackColor = false;
            this.btnChat.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnChat.Click                += new System.EventHandler(this.btnChat_Click);

            this.btnLogout.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnLogout.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor             = System.Drawing.Color.FromArgb(255, 150, 150);
            this.btnLogout.Location              = new System.Drawing.Point(0, 380);
            this.btnLogout.Name                  = "btnLogout";
            this.btnLogout.Size                  = new System.Drawing.Size(230, 44);
            this.btnLogout.TabIndex              = 9;
            this.btnLogout.Text                  = "   Logout";
            this.btnLogout.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click                += new System.EventHandler(this.btnLogout_Click);

            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.panelHeaderBorder);
            this.panelHeader.Controls.Add(this.lblUserInfo);
            this.panelHeader.Controls.Add(this.lblHeaderTitle);
            this.panelHeader.Location  = new System.Drawing.Point(230, 0);
            this.panelHeader.Name      = "panelHeader";
            this.panelHeader.Size      = new System.Drawing.Size(920, 60);
            this.panelHeader.TabIndex  = 1;

            this.lblHeaderTitle.AutoSize  = true;
            this.lblHeaderTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.FromArgb(107, 0, 0);
            this.lblHeaderTitle.Location  = new System.Drawing.Point(20, 18);
            this.lblHeaderTitle.Name      = "lblHeaderTitle";
            this.lblHeaderTitle.Size      = new System.Drawing.Size(160, 25);
            this.lblHeaderTitle.TabIndex  = 0;
            this.lblHeaderTitle.Text      = "Student Dashboard";

            this.lblUserInfo.AutoSize  = true;
            this.lblUserInfo.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblUserInfo.Location  = new System.Drawing.Point(560, 22);
            this.lblUserInfo.Name      = "lblUserInfo";
            this.lblUserInfo.Size      = new System.Drawing.Size(80, 15);
            this.lblUserInfo.TabIndex  = 1;
            this.lblUserInfo.Text      = "Welcome, User";

            this.panelHeaderBorder.BackColor = System.Drawing.Color.FromArgb(224, 210, 185);
            this.panelHeaderBorder.Location  = new System.Drawing.Point(0, 59);
            this.panelHeaderBorder.Name      = "panelHeaderBorder";
            this.panelHeaderBorder.Size      = new System.Drawing.Size(920, 1);
            this.panelHeaderBorder.TabIndex  = 2;

            this.panelContent.BackColor = System.Drawing.Color.FromArgb(250, 247, 242);
            this.panelContent.Location  = new System.Drawing.Point(230, 60);
            this.panelContent.Name      = "panelContent";
            this.panelContent.Size      = new System.Drawing.Size(920, 640);
            this.panelContent.TabIndex  = 2;

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(250, 247, 242);
            this.ClientSize          = new System.Drawing.Size(1150, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.Name                = "StudentDashboard";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "LibTrack - Student Dashboard";
            this.panelSidebar.ResumeLayout(false);
            this.panelSidebar.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel  panelSidebar;
        private System.Windows.Forms.Label  lblAppName;
        private System.Windows.Forms.Label  lblRole;
        private System.Windows.Forms.Label  lblDivider;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCatalog;
        private System.Windows.Forms.Button btnBorrowings;
        private System.Windows.Forms.Button btnMyFines;
        private System.Windows.Forms.Button btnConsultation;
        private System.Windows.Forms.Button btnChat;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel  panelHeader;
        private System.Windows.Forms.Label  lblHeaderTitle;
        private System.Windows.Forms.Label  lblUserInfo;
        private System.Windows.Forms.Label  panelHeaderBorder;
        private System.Windows.Forms.Panel  panelContent;
    }
}
