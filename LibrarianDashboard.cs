using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibTrack
{
    public partial class LibrarianDashboard : Form
    {
        private Button activeNavButton;

        private Label badgeBorrowReq;
        private Label badgeConsultations;
        private Label badgeChat;
        private Label badgePendingUsers;
        private System.Windows.Forms.Timer badgeTimer;

        public LibrarianDashboard()
        {
            InitializeComponent();
            ApplyFlatStyles();
            lblUserInfo.Text = $"Welcome, {Session.UserName}   |   {DateTime.Now:dddd, MMMM dd, yyyy}";
            lblRole.Text = Session.Role;   

            if (Session.Role == "Assistant")
            {
                btnConsultations.Visible = false;
                btnStudents.Text = "   Manage Users";
            }
            else
            {
                btnStudents.Text = "   Manage Users";
            }

            ShowSummary();
            InitializeBadges();
            StartBadgeTimer();
        }

        private void ApplyFlatStyles()
        {
            Button[] btns = { btnDashboard, btnCatalog, btnBorrowReq, btnReturnBooks,
                              btnFines, btnConsultations, btnInventory, btnChat, btnAnalytics, btnStudents, btnLogout };
            foreach (var b in btns)
            {
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = AppColors.SidebarHover;
            }
        }

        private void SetActiveNav(Button btn)
        {
            if (activeNavButton != null)
                activeNavButton.BackColor = AppColors.DarkMaroon;
            btn.BackColor = AppColors.Gold;
            activeNavButton = btn;
        }

        private void OpenForm(Form form)
        {
            panelContent.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.BackColor = AppColors.PageBg;
            panelContent.Controls.Add(form);
            form.Show();
        }

        private void btnDashboard_Click(object sender, EventArgs e) { SetActiveNav(btnDashboard); ShowSummary(); }
        private void btnCatalog_Click(object sender, EventArgs e)   { SetActiveNav(btnCatalog);   OpenForm(new BookCatalogForm()); }

        private void btnBorrowReq_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnBorrowReq);
            SetBadge(badgeBorrowReq, 0);
            OpenForm(new BorrowRequestForm());
        }

        private void btnReturnBooks_Click(object sender, EventArgs e) { SetActiveNav(btnReturnBooks); OpenForm(new ReturnBooksForm()); }
        private void btnFines_Click(object sender, EventArgs e)       { SetActiveNav(btnFines);       OpenForm(new FineTrackerForm()); }

        private void btnConsultations_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnConsultations);
            SetBadge(badgeConsultations, 0);
            OpenForm(new ConsultationForm());
        }

        private void btnInventory_Click(object sender, EventArgs e) { SetActiveNav(btnInventory); OpenForm(new InventoryForm()); }

        private void btnChat_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnChat);
            RefreshBadges();
            OpenForm(new ChatForm());
        }

        private void btnAnalytics_Click(object sender, EventArgs e) { SetActiveNav(btnAnalytics); OpenForm(new AnalyticsForm()); }
        private void btnStudents_Click(object sender, EventArgs e)  { SetActiveNav(btnStudents);  OpenForm(new ManageUsersForm()); }
        private void btnLogout_Click(object sender, EventArgs e)    { Session.Clear(); this.Close(); }


        private void InitializeBadges()
        {
            badgeBorrowReq     = MakeBadge(192, 184 + 11);
            badgeConsultations = MakeBadge(192, 322 + 11);
            badgeChat          = MakeBadge(192, 414 + 11);
            badgePendingUsers  = MakeBadge(192, 506 + 11);

            panelSidebar.Controls.Add(badgeBorrowReq);
            panelSidebar.Controls.Add(badgeConsultations);
            panelSidebar.Controls.Add(badgeChat);
            panelSidebar.Controls.Add(badgePendingUsers);

            badgeBorrowReq.BringToFront();
            badgeConsultations.BringToFront();
            badgeChat.BringToFront();
            badgePendingUsers.BringToFront();

            RefreshBadges();
        }

        private Label MakeBadge(int x, int y)
        {
            return new Label
            {
                Bounds    = new Rectangle(x, y, 26, 22),
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible   = false,
                Padding   = new Padding(0)
            };
        }

        private void RefreshBadges()
        {
            int borrowPending = GetBadgeCount(
                "SELECT COUNT(*) FROM BorrowRecords WHERE Status='Pending'");
            SetBadge(badgeBorrowReq, borrowPending);

            if (Session.Role == "Librarian")
            {
                int consultPending = GetBadgeCount(
                    $"SELECT COUNT(*) FROM Consultations WHERE LibrarianId={Session.UserId} AND Status='Pending'");
                SetBadge(badgeConsultations, consultPending);
            }

            int unreadChat = GetBadgeCount(
                $"SELECT COUNT(*) FROM ChatMessages WHERE ReceiverId={Session.UserId} AND IsRead=False");
            SetBadge(badgeChat, unreadChat);

            if (Session.Role == "Librarian")
            {
                int pendingUsers = GetBadgeCount(
                    "SELECT COUNT(*) FROM Users WHERE Role IN ('Teacher','Assistant') AND IsActive=False");
                SetBadge(badgePendingUsers, pendingUsers);
            }
        }

        private void SetBadge(Label badge, int count)
        {
            badge.Text    = count > 99 ? "99+" : count.ToString();
            badge.Visible = count > 0;
        }

        private int GetBadgeCount(string sql)
        {
            try
            {
                var v = DatabaseHelper.Scalar(sql);
                return v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);
            }
            catch { return 0; }
        }

        private void StartBadgeTimer()
        {
            badgeTimer       = new System.Windows.Forms.Timer { Interval = 15000 };
            badgeTimer.Tick += (s, e) => RefreshBadges();
            badgeTimer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            badgeTimer?.Stop();
            badgeTimer?.Dispose();
            base.OnFormClosed(e);
        }

        private void ShowSummary()
        {
            panelContent.Controls.Clear();
            panelContent.Controls.Add(new Label { Text = "Overview", Font = AppFonts.Heading, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(24, 24) });

            string totalBooks  = GetScalar("SELECT COUNT(*) FROM Books");
            string activeBorrow= GetScalar("SELECT COUNT(*) FROM BorrowRecords WHERE Status IN ('Active','Overdue')");
            string overdue     = GetScalar("SELECT COUNT(*) FROM BorrowRecords WHERE Status='Overdue'");
            string unpaidFines = GetScalarCurrency("SELECT SUM(TotalAmount-AmountPaid) FROM Fines WHERE IsPaid=False");
            string pendingCon  = GetScalar("SELECT COUNT(*) FROM Consultations WHERE Status='Pending'");

            string[] titles  = { "Total Books", "Active Borrows", "Overdue Books", "Unpaid Fines", "Pending Consults" };
            string[] values  = { totalBooks, activeBorrow, overdue, unpaidFines, pendingCon };
            Color[]  accents = { AppColors.Gold, AppColors.Available, AppColors.Overdue, AppColors.Borrowed, AppColors.DarkMaroon };
            for (int i = 0; i < titles.Length; i++)
                panelContent.Controls.Add(MakeSummaryCard(titles[i], values[i], accents[i], new Point(24 + i * 172, 65)));

            panelContent.Controls.Add(new Label { Text = "Recent Borrow Activity", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(24, 210) });

            var tbl = new Panel { Bounds = new Rectangle(24, 240, 920, 400), BackColor = AppColors.White };
            tbl.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, tbl.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);

            string[] cols = { "Student", "Book Title", "Borrow Date", "Due Date", "Status" };
            int[]    colX = { 16, 220, 460, 610, 760 };
            for (int c = 0; c < cols.Length; c++)
                tbl.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 12) });

            tbl.Controls.Add(new Panel { Bounds = new Rectangle(0, 34, 920, 1), BackColor = AppColors.Border });

            try
            {
                var dt = DatabaseHelper.Query(
                    @"SELECT TOP 8 u.Name AS StudentName, b.Title AS BookTitle,
                             br.BorrowDate, br.DueDate, br.Status
                      FROM ((BorrowRecords br
                      LEFT JOIN Users u ON br.StudentId = u.Id)
                      LEFT JOIN Books b ON br.BookId = b.Id)
                      ORDER BY br.BorrowDate DESC");

                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    string status = dt.Rows[r]["Status"].ToString();
                    Color sc = status == "Overdue"  ? AppColors.Overdue
                             : status == "Returned" ? AppColors.Available
                             : AppColors.Gold;

                    var rowPanel = new Panel
                    {
                        Bounds    = new Rectangle(0, 35 + r * 44, 920, 44),
                        BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg
                    };

                    string[] cells =
                    {
                        dt.Rows[r]["StudentName"].ToString(),
                        dt.Rows[r]["BookTitle"].ToString(),
                        Convert.ToDateTime(dt.Rows[r]["BorrowDate"]).ToString("MMM dd, yyyy"),
                        Convert.ToDateTime(dt.Rows[r]["DueDate"]).ToString("MMM dd, yyyy"),
                        status
                    };

                    for (int c = 0; c < cells.Length; c++)
                        rowPanel.Controls.Add(new Label
                        {
                            Text      = cells[c],
                            Font      = new Font("Segoe UI", 9.5f, c == 4 ? FontStyle.Bold : FontStyle.Regular),
                            ForeColor = c == 4 ? sc : AppColors.DarkText,
                            AutoSize  = true,
                            Location  = new Point(colX[c], 12)
                        });

                    tbl.Controls.Add(rowPanel);
                }
            }
            catch { /* DB not ready yet */ }

            panelContent.Controls.Add(tbl);
        }


        private string GetScalar(string sql)
        {
            try { var v = DatabaseHelper.Scalar(sql); return v == null || v == DBNull.Value ? "0" : v.ToString(); }
            catch { return "0"; }
        }

        private string GetScalarCurrency(string sql)
        {
            try
            {
                var v = DatabaseHelper.Scalar(sql);
                if (v == null || v == DBNull.Value) return "P0.00";
                return $"P{Convert.ToDouble(v):0.00}";
            }
            catch { return "P0.00"; }
        }

        private Panel MakeSummaryCard(string title, string value, Color accent, Point loc)
        {
            var card = new Panel { Bounds = new Rectangle(loc.X, loc.Y, 158, 110), BackColor = AppColors.White };
            card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
            card.Controls.Add(new Label { Bounds = new Rectangle(0, 0, 158, 5), BackColor = accent });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(14, 22) });
            card.Controls.Add(new Label { Text = title, Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(14, 72) });
            return card;
        }
    }
}
