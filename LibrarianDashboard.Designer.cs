namespace LibTrack
{
    partial class LibrarianDashboard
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
            this.btnBorrowReq      = new System.Windows.Forms.Button();
            this.btnReturnBooks    = new System.Windows.Forms.Button();
            this.btnFines          = new System.Windows.Forms.Button();
            this.btnConsultations  = new System.Windows.Forms.Button();
            this.btnInventory      = new System.Windows.Forms.Button();
            this.btnChat           = new System.Windows.Forms.Button();
            this.btnAnalytics      = new System.Windows.Forms.Button();
            this.btnStudents       = new System.Windows.Forms.Button();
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
            this.panelSidebar.Controls.Add(this.btnStudents);
            this.panelSidebar.Controls.Add(this.btnAnalytics);
            this.panelSidebar.Controls.Add(this.btnChat);
            this.panelSidebar.Controls.Add(this.btnInventory);
            this.panelSidebar.Controls.Add(this.btnConsultations);
            this.panelSidebar.Controls.Add(this.btnFines);
            this.panelSidebar.Controls.Add(this.btnReturnBooks);
            this.panelSidebar.Controls.Add(this.btnBorrowReq);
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
            this.lblRole.Size      = new System.Drawing.Size(70, 14);
            this.lblRole.TabIndex  = 1;
            this.lblRole.Text      = "LIBRARIAN";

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
            this.btnCatalog.Text                  = "   Manage Catalog";
            this.btnCatalog.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCatalog.UseVisualStyleBackColor = false;
            this.btnCatalog.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnCatalog.Click                += new System.EventHandler(this.btnCatalog_Click);

            this.btnBorrowReq.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnBorrowReq.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrowReq.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnBorrowReq.ForeColor             = System.Drawing.Color.White;
            this.btnBorrowReq.Location              = new System.Drawing.Point(0, 184);
            this.btnBorrowReq.Name                  = "btnBorrowReq";
            this.btnBorrowReq.Size                  = new System.Drawing.Size(230, 44);
            this.btnBorrowReq.TabIndex              = 5;
            this.btnBorrowReq.Text                  = "   Borrow Requests";
            this.btnBorrowReq.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBorrowReq.UseVisualStyleBackColor = false;
            this.btnBorrowReq.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnBorrowReq.Click                += new System.EventHandler(this.btnBorrowReq_Click);

            this.btnReturnBooks.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnReturnBooks.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnBooks.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnReturnBooks.ForeColor             = System.Drawing.Color.White;
            this.btnReturnBooks.Location              = new System.Drawing.Point(0, 230);
            this.btnReturnBooks.Name                  = "btnReturnBooks";
            this.btnReturnBooks.Size                  = new System.Drawing.Size(230, 44);
            this.btnReturnBooks.TabIndex              = 6;
            this.btnReturnBooks.Text                  = "   Return Books";
            this.btnReturnBooks.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReturnBooks.UseVisualStyleBackColor = false;
            this.btnReturnBooks.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnReturnBooks.Click                += new System.EventHandler(this.btnReturnBooks_Click);

            this.btnFines.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnFines.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnFines.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFines.ForeColor             = System.Drawing.Color.White;
            this.btnFines.Location              = new System.Drawing.Point(0, 276);
            this.btnFines.Name                  = "btnFines";
            this.btnFines.Size                  = new System.Drawing.Size(230, 44);
            this.btnFines.TabIndex              = 7;
            this.btnFines.Text                  = "   Fine Tracker";
            this.btnFines.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnFines.UseVisualStyleBackColor = false;
            this.btnFines.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnFines.Click                += new System.EventHandler(this.btnFines_Click);

            this.btnConsultations.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnConsultations.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnConsultations.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnConsultations.ForeColor             = System.Drawing.Color.White;
            this.btnConsultations.Location              = new System.Drawing.Point(0, 322);
            this.btnConsultations.Name                  = "btnConsultations";
            this.btnConsultations.Size                  = new System.Drawing.Size(230, 44);
            this.btnConsultations.TabIndex              = 8;
            this.btnConsultations.Text                  = "   Consultations";
            this.btnConsultations.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnConsultations.UseVisualStyleBackColor = false;
            this.btnConsultations.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnConsultations.Click                += new System.EventHandler(this.btnConsultations_Click);

            this.btnInventory.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnInventory.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnInventory.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnInventory.ForeColor             = System.Drawing.Color.White;
            this.btnInventory.Location              = new System.Drawing.Point(0, 368);
            this.btnInventory.Name                  = "btnInventory";
            this.btnInventory.Size                  = new System.Drawing.Size(230, 44);
            this.btnInventory.TabIndex              = 9;
            this.btnInventory.Text                  = "   Inventory";
            this.btnInventory.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnInventory.UseVisualStyleBackColor = false;
            this.btnInventory.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnInventory.Click                += new System.EventHandler(this.btnInventory_Click);

            this.btnChat.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnChat.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnChat.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnChat.ForeColor             = System.Drawing.Color.White;
            this.btnChat.Location              = new System.Drawing.Point(0, 414);
            this.btnChat.Name                  = "btnChat";
            this.btnChat.Size                  = new System.Drawing.Size(230, 44);
            this.btnChat.TabIndex              = 10;
            this.btnChat.Text                  = "   Chat";
            this.btnChat.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnChat.UseVisualStyleBackColor = false;
            this.btnChat.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnChat.Click                += new System.EventHandler(this.btnChat_Click);

            this.btnAnalytics.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnAnalytics.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalytics.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnAnalytics.ForeColor             = System.Drawing.Color.White;
            this.btnAnalytics.Location              = new System.Drawing.Point(0, 460);
            this.btnAnalytics.Name                  = "btnAnalytics";
            this.btnAnalytics.Size                  = new System.Drawing.Size(230, 44);
            this.btnAnalytics.TabIndex              = 11;
            this.btnAnalytics.Text                  = "   Analytics";
            this.btnAnalytics.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnalytics.UseVisualStyleBackColor = false;
            this.btnAnalytics.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnAnalytics.Click                += new System.EventHandler(this.btnAnalytics_Click);

            this.btnStudents.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnStudents.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnStudents.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnStudents.ForeColor             = System.Drawing.Color.White;
            this.btnStudents.Location              = new System.Drawing.Point(0, 506);
            this.btnStudents.Name                  = "btnStudents";
            this.btnStudents.Size                  = new System.Drawing.Size(230, 44);
            this.btnStudents.TabIndex              = 12;
            this.btnStudents.Text                  = "   Manage Students";
            this.btnStudents.TextAlign             = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStudents.UseVisualStyleBackColor = false;
            this.btnStudents.Cursor                = System.Windows.Forms.Cursors.Hand;
            this.btnStudents.Click                += new System.EventHandler(this.btnStudents_Click);

            this.btnLogout.BackColor             = System.Drawing.Color.FromArgb(107, 0, 0);
            this.btnLogout.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font                  = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor             = System.Drawing.Color.FromArgb(255, 150, 150);
            this.btnLogout.Location              = new System.Drawing.Point(0, 568);
            this.btnLogout.Name                  = "btnLogout";
            this.btnLogout.Size                  = new System.Drawing.Size(230, 44);
            this.btnLogout.TabIndex              = 13;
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
            this.lblHeaderTitle.Size      = new System.Drawing.Size(180, 25);
            this.lblHeaderTitle.TabIndex  = 0;
            this.lblHeaderTitle.Text      = "Librarian Dashboard";

            this.lblUserInfo.AutoSize  = true;
            this.lblUserInfo.Font      = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblUserInfo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblUserInfo.Location  = new System.Drawing.Point(540, 22);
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
            this.Name                = "LibrarianDashboard";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "LibTrack - Librarian Dashboard";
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
        private System.Windows.Forms.Button btnBorrowReq;
        private System.Windows.Forms.Button btnReturnBooks;
        private System.Windows.Forms.Button btnFines;
        private System.Windows.Forms.Button btnConsultations;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnChat;
        private System.Windows.Forms.Button btnAnalytics;
        private System.Windows.Forms.Button btnStudents;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel  panelHeader;
        private System.Windows.Forms.Label  lblHeaderTitle;
        private System.Windows.Forms.Label  lblUserInfo;
        private System.Windows.Forms.Label  panelHeaderBorder;
        private System.Windows.Forms.Panel  panelContent;
    }
}
