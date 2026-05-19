using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibTrack
{
    public partial class StudentDashboard : Form
    {
        private Button activeNavButton;

        private Label badgeMyFines;
        private Label badgeConsultation;
        private Label badgeChat;
        private System.Windows.Forms.Timer badgeTimer;

        public StudentDashboard()
        {
            InitializeComponent();
            ApplyFlatStyles();
            lblUserInfo.Text = $"Welcome, {Session.UserName}   |   {DateTime.Now:dddd, MMMM dd, yyyy}";
            ShowSummary();
            InitializeBadges();
            StartBadgeTimer();
        }

        private void ApplyFlatStyles()
        {
            Button[] btns = { btnDashboard, btnCatalog, btnBorrowings, btnMyFines, btnConsultation, btnChat, btnLogout };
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
        private void btnBorrowings_Click(object sender, EventArgs e){ SetActiveNav(btnBorrowings); OpenForm(new MyBorrowingsForm()); }

        private void btnMyFines_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnMyFines);
            SetBadge(badgeMyFines, 0);
            OpenForm(new MyFinesForm());
        }

        private void btnConsultation_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnConsultation);
            SetBadge(badgeConsultation, 0);
            OpenForm(new ConsultationForm());
        }

        private void btnChat_Click(object sender, EventArgs e)
        {
            SetActiveNav(btnChat);
            RefreshBadges();
            OpenForm(new ChatForm());
        }

        private void btnLogout_Click(object sender, EventArgs e) { Session.Clear(); this.Close(); }


        private void InitializeBadges()
        {
            badgeMyFines      = MakeBadge(192, 230 + 11);
            badgeConsultation = MakeBadge(192, 276 + 11);
            badgeChat         = MakeBadge(192, 322 + 11);

            panelSidebar.Controls.Add(badgeMyFines);
            panelSidebar.Controls.Add(badgeConsultation);
            panelSidebar.Controls.Add(badgeChat);

            badgeMyFines.BringToFront();
            badgeConsultation.BringToFront();
            badgeChat.BringToFront();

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
            int fineCount = GetBadgeCount(
                $"SELECT COUNT(*) FROM Fines WHERE StudentId={Session.UserId} AND IsPaid=False");
            SetBadge(badgeMyFines, fineCount);

            int consultPending = GetBadgeCount(
                $"SELECT COUNT(*) FROM Consultations WHERE StudentId={Session.UserId} AND Status='Pending'");
            SetBadge(badgeConsultation, consultPending);

            int unreadChat = GetBadgeCount(
                $"SELECT COUNT(*) FROM ChatMessages WHERE ReceiverId={Session.UserId} AND IsRead=False");
            SetBadge(badgeChat, unreadChat);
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
            panelContent.Controls.Add(new Label { Text = "My Overview", Font = AppFonts.Heading, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(24, 24) });

            string borrowed  = GetScalar($"SELECT COUNT(*) FROM BorrowRecords WHERE StudentId={Session.UserId} AND Status IN ('Active','Overdue','Pending')");
            string overdue   = GetScalar($"SELECT COUNT(*) FROM BorrowRecords WHERE StudentId={Session.UserId} AND (Status='Overdue' OR (Status='Active' AND DueDate < Date()))");
            string finesBal  = GetScalarCurrency($"SELECT SUM(TotalAmount-AmountPaid) FROM Fines WHERE StudentId={Session.UserId} AND IsPaid=False");
            string pending   = GetScalar($"SELECT COUNT(*) FROM BorrowRecords WHERE StudentId={Session.UserId} AND Status='Pending'");

            string[] titles  = { "Books Borrowed", "Books Overdue", "Outstanding Fine", "Pending Requests" };
            string[] values  = { borrowed, overdue, finesBal, pending };
            Color[]  accents = { AppColors.Gold, AppColors.Overdue, AppColors.Borrowed, AppColors.Available };
            for (int i = 0; i < titles.Length; i++)
                panelContent.Controls.Add(MakeSummaryCard(titles[i], values[i], accents[i], new Point(24 + i * 210, 65)));

            panelContent.Controls.Add(new Label { Text = "Currently Borrowed", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(24, 210) });

            string[] cols = { "Book Title", "Category", "Borrow Date", "Due Date", "Status" };
            int[]    colX = { 16, 290, 430, 580, 730 };

            int rowCount = 0;
            var rowPanels = new System.Collections.Generic.List<Panel>();
            try
            {
                var records = BorrowRecord.GetActiveForStudent(Session.UserId);
                for (int r = 0; r < records.Count && r < 4; r++)
                {
                    string status        = records[r].Status;
                    string displayStatus = (status == "Active" && records[r].IsOverdue()) ? "Overdue" : status;
                    Color  sc            = displayStatus == "Overdue" ? AppColors.Overdue : AppColors.Available;

                    var rowPanel = new Panel
                    {
                        Bounds    = new Rectangle(0, 35 + r * 44, 920, 44),
                        BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg
                    };

                    string[] cells =
                    {
                        records[r].BookTitle,
                        records[r].CategoryName,
                        records[r].BorrowDate.ToString("MMM dd, yyyy"),
                        records[r].DueDate.ToString("MMM dd, yyyy"),
                        displayStatus
                    };

                    for (int c = 0; c < cells.Length; c++)
                        rowPanel.Controls.Add(new Label
                        {
                            Text      = cells[c],
                            Font      = new Font("Segoe UI", 9.5f, c == 4 ? FontStyle.Bold : FontStyle.Regular),
                            ForeColor = c == 4 ? sc : (c == 1 ? AppColors.Gold : AppColors.DarkText),
                            AutoSize  = true,
                            Location  = new Point(colX[c], 12)
                        });

                    rowPanels.Add(rowPanel);
                    rowCount++;
                }
            }
            catch { }

            int tblHeight = 35 + rowCount * 44;
            var tbl = new Panel { Bounds = new Rectangle(24, 240, 920, tblHeight), BackColor = AppColors.White };
            tbl.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, tbl.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
            for (int c = 0; c < cols.Length; c++)
                tbl.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 12) });
            tbl.Controls.Add(new Panel { Bounds = new Rectangle(0, 34, 920, 1), BackColor = AppColors.Border });
            foreach (var rp in rowPanels)
                tbl.Controls.Add(rp);
            panelContent.Controls.Add(tbl);

            int qaTop = 240 + tblHeight + 24;
            panelContent.Controls.Add(new Label { Text = "Quick Actions", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(24, qaTop) });

            string[] actionLabels = { "Browse Catalog", "Request Consultation", "Chat with Librarian" };
            for (int i = 0; i < actionLabels.Length; i++)
            {
                var btn = new Button { Text = actionLabels[i], Bounds = new Rectangle(24 + i * 210, qaTop + 30, 190, 44), Font = AppFonts.Body, BackColor = AppColors.Gold, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btn.FlatAppearance.BorderSize = 0;
                if (i == 0)      btn.Click += (s, e) => OpenForm(new BookCatalogForm());
                else if (i == 1) btn.Click += (s, e) => OpenForm(new ConsultationForm());
                else             btn.Click += (s, e) => OpenForm(new ChatForm());
                panelContent.Controls.Add(btn);
            }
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
            var card = new Panel { Bounds = new Rectangle(loc.X, loc.Y, 190, 110), BackColor = AppColors.White };
            card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
            card.Controls.Add(new Label { Bounds = new Rectangle(0, 0, 190, 5), BackColor = accent });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(14, 22) });
            card.Controls.Add(new Label { Text = title, Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(14, 72) });
            return card;
        }
    }
}
