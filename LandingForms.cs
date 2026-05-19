using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.WinForms;
using SkiaSharp;

namespace LibTrack
{
    // ── BASE CLASS ────────────────────────────────────────────────
    public abstract class BaseContentForm : Form
    {
        protected BaseContentForm()
        {
            this.BackColor = AppColors.PageBg;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.AutoScroll = true;
        }

        protected Panel BuildSectionHeader(string title, string subtitle)
        {
            var panel = new Panel { Bounds = new Rectangle(0, 0, 920, 60), BackColor = AppColors.White };
            panel.Paint += (s, e) => e.Graphics.DrawLine(new Pen(AppColors.Border), 0, 59, 920, 59);
            panel.Controls.Add(new Label { Text = title, Font = AppFonts.Heading, ForeColor = AppColors.DarkMaroon, AutoSize = true, Location = new Point(16, 10) });
            panel.Controls.Add(new Label { Text = subtitle, Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 36) });
            return panel;
        }

        protected void AddFormField(string label, Point location, bool isDate = false)
        {
            this.Controls.Add(new Label { Text = label, Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = location });
            if (isDate)
                this.Controls.Add(new DateTimePicker { Bounds = new Rectangle(location.X, location.Y + 18, 340, 28), Font = AppFonts.Body, MinDate = DateTime.Today });
            else
                this.Controls.Add(new TextBox { Bounds = new Rectangle(location.X, location.Y + 18, 340, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg });
        }

        protected Button CreateActionButton(string text, Rectangle bounds, Color backColor)
        {
            var btn = new Button { Text = text, Bounds = bounds, Font = AppFonts.Badge, BackColor = backColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }


    // ── FINE TRACKER ──────────────────────────────────────────────
    public class FineTrackerForm : BaseContentForm
    {
        public FineTrackerForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("Fine Tracker", "First offense: PHP 1.00  |  Each overdue day: PHP 18.00"));

            List<Fine> fines;
            try { fines = Fine.GetAllOutstanding(); }
            catch { fines = new List<Fine>(); }

            double totalOutstanding = 0;
            foreach (var f in fines) totalOutstanding += f.GetBalance();

            if (fines.Count > 0)
            {
                var bar = new Panel { Bounds = new Rectangle(16, 64, 880, 48), BackColor = Color.FromArgb(255, 243, 230) };
                bar.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, bar.ClientRectangle, AppColors.Overdue, ButtonBorderStyle.Solid);
                bar.Controls.Add(new Label { Text = $"Total Outstanding Fines:   PHP {totalOutstanding:0.00}   across {fines.Count} student(s)", Font = AppFonts.SubHead, ForeColor = AppColors.Overdue, AutoSize = true, Location = new Point(16, 14) });
                this.Controls.Add(bar);
            }
            else
            {
                this.Controls.Add(new Label { Text = "No outstanding fines.", Font = AppFonts.Body, ForeColor = AppColors.Available, AutoSize = true, Location = new Point(16, 76) });
            }

            string[] cols = { "Student", "Book", "Overdue Days", "Fine Amount", "Paid", "Balance", "Action" };
            int[] colX = { 16, 180, 350, 454, 558, 650, 750 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 128) });

            for (int r = 0; r < fines.Count; r++)
            {
                int rowY = 152 + r * 40;
                var fine = fines[r];
                bool isPaid = fine.IsPaid;

                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 40), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                string[] cells = { fine.StudentName, fine.BookTitle, $"{fine.OverdueDays} day(s)", $"PHP {fine.TotalAmount:0.00}", $"PHP {fine.AmountPaid:0.00}", isPaid ? "PAID" : $"PHP {fine.GetBalance():0.00}" };
                Color[] colors = { AppColors.DarkText, AppColors.DarkText, AppColors.Overdue, AppColors.DarkText, AppColors.Available, isPaid ? AppColors.Available : AppColors.Borrowed };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, c == 5 ? FontStyle.Bold : FontStyle.Regular), ForeColor = colors[c], AutoSize = true, Location = new Point(colX[c], 4) });

                if (!isPaid)
                {
                    int fineId = fine.Id;
                    var btn = CreateActionButton("Record Pay", new Rectangle(colX[6], 2, 90, 26), AppColors.Gold);
                    btn.Click += (s, e) =>
                    {
                        try
                        {
                            Fine.RecordPayment(fineId, fine.GetBalance());
                            MessageBox.Show("Payment recorded.", "Payment", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Controls.Clear();
                            InitializeUI();
                        }
                        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    };
                    rowPanel.Controls.Add(btn);
                }
            }

            this.AutoScrollMinSize = new System.Drawing.Size(0, 152 + fines.Count * 40 + 20);
        }
    }


    // ── BORROW REQUESTS ───────────────────────────────────────────
    public class BorrowRequestForm : BaseContentForm
    {
        public BorrowRequestForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("Borrow Requests", "Approve or reject incoming requests from students and teachers."));

            List<BorrowRecord> requests;
            try { requests = BorrowRecord.GetPending(); }
            catch { requests = new List<BorrowRecord>(); }

            string[] cols = { "Student", "Book Title", "Category", "Borrow Type", "Request Date", "Action" };
            int[] colX = { 16, 200, 380, 510, 620, 740 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 80) });

            for (int r = 0; r < requests.Count; r++)
            {
                int rowY = 104 + r * 50;
                var req = requests[r];
                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 50), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                bool isSemester = req.BorrowType == "Semester";
                string[] cells = { req.StudentName, req.BookTitle, req.CategoryName, req.BorrowType, req.BorrowDate.ToString("MMM dd, yyyy") };
                Color[] cellColors = { AppColors.DarkText, AppColors.DarkText, AppColors.Gold, isSemester ? AppColors.Available : AppColors.DarkText, AppColors.DarkText };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = AppFonts.Body, ForeColor = cellColors[c], AutoSize = true, Location = new Point(colX[c], 4) });

                int reqId = req.Id;
                DateTime approvedDueDate = req.DueDate; // preserve the original due date set at request time
                var btnA = CreateActionButton("Approve", new Rectangle(colX[5], 2, 78, 28), AppColors.Available);
                btnA.Click += (s, e) =>
                {
                    try
                    {
                        BorrowRecord.ApproveBorrow(reqId, approvedDueDate);
                        MessageBox.Show($"Request approved.", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Controls.Clear(); InitializeUI();
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                };
                var btnR = CreateActionButton("Reject", new Rectangle(colX[5] + 88, 2, 78, 28), AppColors.Borrowed);
                btnR.Click += (s, e) =>
                {
                    try { BorrowRecord.RejectBorrow(reqId); this.Controls.Clear(); InitializeUI(); }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                };
                rowPanel.Controls.AddRange(new Control[] { btnA, btnR });
            }

            if (requests.Count == 0)
                this.Controls.Add(new Label { Text = "No pending borrow requests.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 104) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 104 + requests.Count * 50 + 20);
        }
    }


    // ── RETURN BOOKS ──────────────────────────────────────────────
    public class ReturnBooksForm : BaseContentForm
    {
        public ReturnBooksForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("Return Books", "Record book returns and apply fines if overdue."));

            List<BorrowRecord> loans;
            try { loans = BorrowRecord.GetActive(); }
            catch { loans = new List<BorrowRecord>(); }

            string[] cols = { "Student", "Book Title", "Due Date", "Days Overdue", "Est. Fine", "Action" };
            int[] colX = { 16, 200, 400, 530, 640, 760 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 80) });

            for (int r = 0; r < loans.Count; r++)
            {
                int rowY = 104 + r * 50;
                var loan = loans[r];
                int over = loan.GetOverdueDays();
                double fine = FineCalculator.Calculate(over);
                bool isOver = over > 0;

                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 50), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                string[] cells = { loan.StudentName, loan.BookTitle, loan.DueDate.ToString("MMM dd, yyyy"), isOver ? $"{over} day(s)" : "On time", isOver ? $"PHP {fine:0.00}" : "None" };
                Color[] colors = { AppColors.DarkText, AppColors.DarkText, AppColors.DarkText, isOver ? AppColors.Overdue : AppColors.Available, isOver ? AppColors.Borrowed : AppColors.GrayText };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, (c == 3 && isOver) ? FontStyle.Bold : FontStyle.Regular), ForeColor = colors[c], AutoSize = true, Location = new Point(colX[c], 4) });

                int loanId = loan.Id; bool hasF = isOver; double fAmt = fine; string sName = loan.StudentName;
                var btn = CreateActionButton("Process Return", new Rectangle(colX[5], 2, 120, 28), AppColors.Gold);
                btn.Click += (s, e) =>
                {
                    try
                    {
                        BorrowRecord.ProcessReturn(loanId);
                        string msg = hasF ? $"Return processed.\nFine of PHP {fAmt:0.00} applied to {sName}." : "Return processed. No fine.";
                        MessageBox.Show(msg, "Return Processed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Controls.Clear(); InitializeUI();
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                };
                rowPanel.Controls.Add(btn);
            }

            if (loans.Count == 0)
                this.Controls.Add(new Label { Text = "No active loans.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 104) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 104 + loans.Count * 50 + 20);
        }
    }


    // ── CONSULTATION ──────────────────────────────────────────────
    public class ConsultationForm : BaseContentForm
    {
        public ConsultationForm() { InitializeUI(); }

        private void InitializeUI()
        {
            bool isLib = Session.Role == "Librarian";
            this.Controls.Add(BuildSectionHeader("Consultations", isLib ? "Manage student consultation requests." : "Request a consultation with a librarian."));
            if (isLib) BuildLibrarianView(); else BuildStudentView();
        }

        private void BuildLibrarianView()
        {
            List<Consultation> rows;
            try { rows = Consultation.GetForLibrarian(Session.UserId); }
            catch { rows = new List<Consultation>(); }

            string[] cols = { "Student", "Preferred Date", "Topic", "Status", "Actions" };
            int[] colX = { 16, 170, 320, 560, 670 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 80) });

            for (int r = 0; r < rows.Count; r++)
            {
                int rowY = 104 + r * 50;
                var row = rows[r];
                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 50), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                Color sc = row.Status == "Approved" ? AppColors.Available : row.Status == "Rescheduled" ? AppColors.Overdue : AppColors.Gold;
                string[] cells = { row.StudentName, row.PreferredDate.ToString("MMM dd, yyyy"), row.Topic, row.Status };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, c == 3 ? FontStyle.Bold : FontStyle.Regular), ForeColor = c == 3 ? sc : AppColors.DarkText, AutoSize = true, Location = new Point(colX[c], 4) });

                int cid = row.Id;
                string sName = row.StudentName;

                if (row.Status == "Pending")
                {
                    var bA = CreateActionButton("Approve", new Rectangle(colX[4], 2, 72, 26), AppColors.Available);
                    bA.Click += (s, e) =>
                    {
                        try { Consultation.UpdateStatus(cid, "Approved"); this.Controls.Clear(); InitializeUI(); }
                        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    };
                    var bR = CreateActionButton("Reschedule", new Rectangle(colX[4] + 80, 2, 86, 26), AppColors.Overdue);
                    bR.Click += (s, e) =>
                    {
                        try { Consultation.UpdateStatus(cid, "Rescheduled"); this.Controls.Clear(); InitializeUI(); }
                        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    };
                    rowPanel.Controls.AddRange(new Control[] { bA, bR });
                }

                // Delete button visible for every row regardless of status
                var bD = CreateActionButton("Delete", new Rectangle(colX[4] + 174, 2, 60, 26), AppColors.Borrowed);
                bD.Click += (s, e) =>
                {
                    if (MessageBox.Show(
                            $"Delete consultation request from {sName}?",
                            "Confirm Delete",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        try
                        {
                            Consultation.Delete(cid);
                            this.Controls.Clear();
                            InitializeUI();
                        }
                        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    }
                };
                rowPanel.Controls.Add(bD);
            }

            if (rows.Count == 0)
                this.Controls.Add(new Label { Text = "No consultation requests.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 104) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 104 + rows.Count * 50 + 20);
        }

        private void BuildStudentView()
        {
            // ── My Requests table ────────────────────────────────────────────
            this.Controls.Add(new Label { Text = "My Consultation Requests", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(16, 80) });

            List<Consultation> myRequests;
            try { myRequests = Consultation.GetForStudent(Session.UserId); }
            catch { myRequests = new List<Consultation>(); }

            if (myRequests.Count == 0)
            {
                this.Controls.Add(new Label { Text = "No consultation requests yet.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 108) });
            }
            else
            {
                string[] reqCols = { "Librarian", "Preferred Date", "Topic", "Status" };
                int[] reqColX = { 16, 200, 370, 680 };
                for (int c = 0; c < reqCols.Length; c++)
                    this.Controls.Add(new Label { Text = reqCols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(reqColX[c], 108) });

                for (int r = 0; r < myRequests.Count; r++)
                {
                    int rowY = 132 + r * 44;
                    var req = myRequests[r];
                    var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 44), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                    this.Controls.Add(rowPanel);

                    Color sc = req.Status == "Approved"
                        ? AppColors.Available
                        : req.Status == "Rescheduled"
                            ? AppColors.Overdue
                            : AppColors.Gold;

                    string[] cells = { req.LibrarianName, req.PreferredDate.ToString("MMM dd, yyyy"), req.Topic, req.Status };
                    for (int c = 0; c < cells.Length; c++)
                        rowPanel.Controls.Add(new Label
                        {
                            Text = cells[c],
                            Font = new Font("Segoe UI", 9.5f, c == 3 ? FontStyle.Bold : FontStyle.Regular),
                            ForeColor = c == 3 ? sc : AppColors.DarkText,
                            AutoSize = true,
                            Location = new Point(reqColX[c], 12)
                        });
                }
            }

            // Offset all remaining controls below the requests table
            int requestsTableHeight = myRequests.Count == 0 ? 32 : 24 + myRequests.Count * 44;
            int tableBottom = 80 + requestsTableHeight + 24; // header + table + gap

            this.Controls.Add(new Label { Text = "Select a Librarian", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(16, tableBottom) });

            List<User> librarians;
            try { librarians = User.GetAllLibrarians(); }
            catch { librarians = new List<User>(); }

            // Fallback display names and specs if DB empty
            string[] fallbackSpecs = { "CEA: ARCH, CE, IE, CHE", "CEA: CpE, ME, CCS", "CEA: ECE, EM, EE" };
            Color[] bgs = { AppColors.DarkMaroon, AppColors.SidebarHover, Color.FromArgb(120, 30, 30) };

            int selectedLibrarianId = librarians.Count > 0 ? librarians[0].Id : 1;
            var selectedLabel = new Label { Text = $"Selected: {(librarians.Count > 0 ? librarians[0].Name : "None")}", Font = AppFonts.Small, ForeColor = AppColors.Gold, AutoSize = true, Location = new Point(16, tableBottom + 245) };
            this.Controls.Add(selectedLabel);

            for (int i = 0; i < librarians.Count && i < 3; i++)
            {
                var lib = librarians[i];
                string spec = i < fallbackSpecs.Length ? fallbackSpecs[i] : "";
                Color bg = bgs[i % bgs.Length];
                int libId = lib.Id; string libName = lib.Name;

                var card = new Panel { Bounds = new Rectangle(16 + i * 295, tableBottom + 28, 270, 205), BackColor = AppColors.White, Cursor = Cursors.Hand };
                card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
                var photo = new Panel { Bounds = new Rectangle(0, 0, 270, 110), BackColor = bg };
                var init = new Label { Text = lib.Name[0].ToString(), Font = new Font("Segoe UI", 36f, FontStyle.Bold), ForeColor = Color.FromArgb(80, 255, 255, 255), AutoSize = true };
                init.Location = new Point((270 - init.PreferredWidth) / 2, 30);
                photo.Controls.Add(init);
                card.Controls.AddRange(new Control[]
                {
                    photo,
                    new Label { Text = lib.Name, Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(10, 118) },
                    new Label { Text = spec, Font = AppFonts.Small, ForeColor = AppColors.GrayText, Size = new Size(250, 36), Location = new Point(10, 158) }
                });
                EventHandler click = (s, e) =>
                {
                    selectedLibrarianId = libId;
                    selectedLabel.Text = $"Selected: {libName}";
                };
                card.Click += click; photo.Click += click;
                this.Controls.Add(card);
            }

            this.Controls.Add(new Label { Text = "Consultation Details", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(16, tableBottom + 266) });

            var dtp = new DateTimePicker { Bounds = new Rectangle(16, tableBottom + 300, 340, 28), Font = AppFonts.Body, MinDate = DateTime.Today };
            var lblDateLabel = new Label { Text = "Preferred Date", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, tableBottom + 282) };
            var txtTopic = new TextBox { Bounds = new Rectangle(16, tableBottom + 354, 340, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            var lblTopic = new Label { Text = "Topic / Reason", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, tableBottom + 336) };

            this.Controls.AddRange(new Control[] { lblDateLabel, dtp, lblTopic, txtTopic });

            var btnSubmit = CreateActionButton("Submit Request", new Rectangle(16, tableBottom + 400, 180, 42), AppColors.Gold);
            btnSubmit.Font = AppFonts.Body;
            btnSubmit.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtTopic.Text)) { MessageBox.Show("Please enter a topic."); return; }
                try
                {
                    Consultation.Submit(Session.UserId, selectedLibrarianId, dtp.Value, txtTopic.Text.Trim());
                    MessageBox.Show("Consultation request submitted.", "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Controls.Clear();
                    InitializeUI();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            };
            this.Controls.Add(btnSubmit);

            this.AutoScrollMinSize = new System.Drawing.Size(0, tableBottom + 460);
        }
    }


    // ── MY BORROWINGS ─────────────────────────────────────────────
    public class MyBorrowingsForm : BaseContentForm
    {
        public MyBorrowingsForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("My Borrowings", $"Borrow history for {Session.UserName}"));

            var noteBar = new Panel { Bounds = new Rectangle(16, 64, 880, 38), BackColor = Color.FromArgb(214, 228, 240) };
            noteBar.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, noteBar.ClientRectangle, AppColors.Gold, ButtonBorderStyle.Solid);
            noteBar.Controls.Add(new Label { Text = "To return a book, bring it to the library counter. The librarian will process the return for you.", Font = AppFonts.Small, ForeColor = AppColors.DarkMaroon, AutoSize = true, Location = new Point(12, 10) });
            this.Controls.Add(noteBar);

            List<BorrowRecord> records;
            try { records = BorrowRecord.GetAllForStudent(Session.UserId); }
            catch { records = new List<BorrowRecord>(); }

            string[] cols = { "Book Title", "Category", "Borrow Date", "Due Date", "Return Date", "Status" };
            int[] colX = { 16, 230, 350, 490, 620, 740 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 118) });

            for (int r = 0; r < records.Count; r++)
            {
                int rowY = 142 + r * 42;
                var rec = records[r];
                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 42), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                string displayStatus = (rec.Status == "Active" && rec.IsOverdue()) ? "Overdue" : rec.Status;
                Color sc = displayStatus == "Overdue" ? AppColors.Overdue : displayStatus == "Returned" ? AppColors.Available : AppColors.Gold;
                string[] cells =
                {
                    rec.BookTitle, rec.CategoryName,
                    rec.BorrowDate.ToString("MMM dd, yyyy"),
                    rec.DueDate.ToString("MMM dd, yyyy"),
                    rec.ReturnDate.HasValue ? rec.ReturnDate.Value.ToString("MMM dd, yyyy") : "Pending",
                    displayStatus
                };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, c == 5 ? FontStyle.Bold : FontStyle.Regular), ForeColor = c == 5 ? sc : (c == 1 ? AppColors.Gold : AppColors.DarkText), AutoSize = true, Location = new Point(colX[c], 4) });
            }

            if (records.Count == 0)
                this.Controls.Add(new Label { Text = "No borrowing history.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 142) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 142 + records.Count * 42 + 20);
        }
    }


    // ── MY FINES ──────────────────────────────────────────────────
    public class MyFinesForm : BaseContentForm
    {
        public MyFinesForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("My Fines", "Fine rate: PHP 1.00 (1st offense) + PHP 18.00 per overdue day."));

            List<Fine> fines;
            try { fines = Fine.GetForStudent(Session.UserId); }
            catch { fines = new List<Fine>(); }

            double balance = 0;
            foreach (var f in fines) if (!f.IsPaid) balance += f.GetBalance();

            if (balance > 0)
            {
                var bar = new Panel { Bounds = new Rectangle(16, 64, 880, 48), BackColor = Color.FromArgb(255, 243, 230) };
                bar.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, bar.ClientRectangle, AppColors.Overdue, ButtonBorderStyle.Solid);
                bar.Controls.Add(new Label { Text = $"Outstanding Balance:   PHP {balance:0.00}", Font = AppFonts.SubHead, ForeColor = AppColors.Overdue, AutoSize = true, Location = new Point(16, 14) });
                this.Controls.Add(bar);
            }
            else
            {
                var bar = new Panel { Bounds = new Rectangle(16, 64, 880, 48), BackColor = Color.FromArgb(230, 255, 230) };
                bar.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, bar.ClientRectangle, AppColors.Available, ButtonBorderStyle.Solid);
                bar.Controls.Add(new Label { Text = "No outstanding balance. You are clear!", Font = AppFonts.SubHead, ForeColor = AppColors.Available, AutoSize = true, Location = new Point(16, 14) });
                this.Controls.Add(bar);
            }

            string[] cols = { "Book Title", "Overdue Days", "Total Fine", "Amount Paid", "Balance", "Status" };
            int[] colX = { 16, 280, 390, 500, 600, 700 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 128) });

            for (int r = 0; r < fines.Count; r++)
            {
                int rowY = 152 + r * 42;
                var fine = fines[r];
                bool isPaid = fine.IsPaid;
                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 42), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                string[] cells = { fine.BookTitle, $"{fine.OverdueDays} day(s)", $"PHP {fine.TotalAmount:0.00}", $"PHP {fine.AmountPaid:0.00}", isPaid ? "None" : $"PHP {fine.GetBalance():0.00}", isPaid ? "Paid" : "Outstanding" };
                Color[] colors = { AppColors.DarkText, AppColors.Overdue, AppColors.DarkText, AppColors.Available, AppColors.Borrowed, isPaid ? AppColors.Available : AppColors.Borrowed };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, c == 5 ? FontStyle.Bold : FontStyle.Regular), ForeColor = colors[c], AutoSize = true, Location = new Point(colX[c], 4) });
            }

            if (fines.Count == 0)
                this.Controls.Add(new Label { Text = "No fines on record.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 152) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 152 + fines.Count * 42 + 20);
        }
    }


    // ── INVENTORY FORM ────────────────────────────────────────────
    public class InventoryForm : BaseContentForm
    {
        private TextBox _txtSearch;
        private ComboBox _cboCat;

        public InventoryForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("Inventory", "Stock levels for all books in the library."));

            string totalTitles = GetScalar("SELECT COUNT(*) FROM Books");
            string totalCopies = GetScalar("SELECT SUM(TotalCopies) FROM Books");
            string available = GetScalar("SELECT SUM(AvailableCopies) FROM Books");
            string borrowed = GetScalar($"SELECT COUNT(*) FROM BorrowRecords WHERE Status IN ('Active','Overdue')");
            string lowStock = GetScalar("SELECT COUNT(*) FROM Books WHERE AvailableCopies <= 1");

            var strip = new Panel { Bounds = new Rectangle(16, 64, 880, 48), BackColor = AppColors.White };
            strip.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, strip.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
            AddStripStat(strip, "Total Titles", totalTitles, AppColors.DarkMaroon, 16);
            AddStripStat(strip, "Total Copies", totalCopies, AppColors.Gold, 160);
            AddStripStat(strip, "Available", available, AppColors.Available, 304);
            AddStripStat(strip, "Borrowed", borrowed, AppColors.Borrowed, 448);
            AddStripStat(strip, "Low Stock (<=1)", lowStock, AppColors.Overdue, 592);
            this.Controls.Add(strip);

            this.Controls.Add(new Label { Text = "Search:", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 122) });
            _txtSearch = new TextBox { Bounds = new Rectangle(70, 118, 280, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            _txtSearch.TextChanged += (s, e) => RenderBooks();
            this.Controls.Add(_txtSearch);

            this.Controls.Add(new Label { Text = "Category:", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(368, 122) });
            _cboCat = new ComboBox { Bounds = new Rectangle(440, 118, 180, 28), Font = AppFonts.Body, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = AppColors.PageBg, FlatStyle = FlatStyle.Flat };
            _cboCat.Items.Add("All Categories");
            try { foreach (var cat in Category.GetAll()) _cboCat.Items.Add(cat.Name); } catch { }
            _cboCat.SelectedIndex = 0;
            _cboCat.SelectedIndexChanged += (s, e) => RenderBooks();
            this.Controls.Add(_cboCat);

            string[] cols = { "Title", "Author", "Category", "Total", "Available", "Borrowed", "Status" };
            int[] colX = { 16, 230, 400, 530, 600, 670, 740 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 158) });

            RenderBooks();
        }

        private Panel _scrollPanel;

        private void RenderBooks()
        {
            if (_scrollPanel != null) this.Controls.Remove(_scrollPanel);

            string search = _txtSearch?.Text ?? "";
            string catFilter = _cboCat?.SelectedItem?.ToString() ?? "All Categories";

            _scrollPanel = new Panel
            {
                Bounds = new Rectangle(0, 178, 920, 460),
                BackColor = AppColors.PageBg,
                AutoScroll = true
            };

            List<Book> books;
            try { books = Book.GetAll(catFilter == "All Categories" ? null : catFilter, string.IsNullOrWhiteSpace(search) ? null : search); }
            catch { books = new List<Book>(); }

            int[] colX = { 16, 230, 400, 530, 600, 670, 740 };
            _scrollPanel.AutoScrollMinSize = new System.Drawing.Size(0, books.Count * 40 + 20);

            for (int r = 0; r < books.Count; r++)
            {
                int rowY = r * 40;
                var book = books[r];
                int borrow = book.TotalCopies - book.AvailableCopies;
                bool lowS = book.AvailableCopies <= 1;
                string statusLbl = book.AvailableCopies == 0 ? "Out of Stock" : lowS ? "Low Stock" : "In Stock";
                Color sc = book.AvailableCopies == 0 ? AppColors.Borrowed : lowS ? AppColors.Overdue : AppColors.Available;

                var rowBg = new Panel { Bounds = new Rectangle(0, rowY, 920, 38), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };

                string[] cells = { book.Title.Length > 24 ? book.Title.Substring(0, 22) + "..." : book.Title, book.Author.Length > 16 ? book.Author.Substring(0, 14) + "..." : book.Author, book.CategoryName, book.TotalCopies.ToString(), book.AvailableCopies.ToString(), borrow.ToString(), statusLbl };

                for (int c = 0; c < cells.Length; c++)
                    rowBg.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, c == 6 ? FontStyle.Bold : FontStyle.Regular), ForeColor = c == 6 ? sc : AppColors.DarkText, AutoSize = true, Location = new Point(colX[c], 10) });

                _scrollPanel.Controls.Add(rowBg);
            }

            if (books.Count == 0)
                _scrollPanel.Controls.Add(new Label { Text = "No books found.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 10) });

            this.Controls.Add(_scrollPanel);
            this.AutoScrollMinSize = new System.Drawing.Size(0, 178 + _scrollPanel.Height + 20);
        }

        private string GetScalar(string sql)
        {
            try { var v = DatabaseHelper.Scalar(sql); return v == null || v == DBNull.Value ? "0" : v.ToString(); }
            catch { return "0"; }
        }

        private void AddStripStat(Panel strip, string label, string value, Color accent, int x)
        {
            strip.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(x + 4, 4) });
            strip.Controls.Add(new Label { Text = label, Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(x + 4, 28) });
        }
    }


    // ── CHAT FORM ─────────────────────────────────────────────────
    public class ChatForm : BaseContentForm
    {
        private Panel chatArea;
        private Panel chatBox;
        private Panel chatHeader;
        private TextBox txtMessage;
        private int messageY = 10;
        private int selectedContact = 0;
        private string selectedName = "";
        private Panel contactPanel;
        private ListBox contactList;
        private TextBox txtSearch;
        private List<User> _contacts = new List<User>();

        public ChatForm()
        {
            this.AutoScroll = false;
            InitializeUI();
        }

        private void InitializeUI()
        {
            bool isStaff = Session.Role == "Librarian" || Session.Role == "Assistant";
            this.Controls.Add(BuildSectionHeader("Chat", isStaff ? "Quick Q&A with borrowers." : "Quick Q&A with library staff."));

            contactPanel = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(220, 580),
                BackColor = AppColors.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            contactPanel.Paint += (s, e) => e.Graphics.DrawLine(new Pen(AppColors.Border), 219, 0, 219, contactPanel.Height);

            contactPanel.Controls.Add(new Label
            {
                Text = isStaff ? "Borrowers" : "Library Staff",
                Font = AppFonts.SubHead,
                ForeColor = AppColors.DarkMaroon,
                AutoSize = true,
                Location = new Point(12, 12)
            });

            txtSearch = new TextBox
            {
                Bounds = new Rectangle(8, 38, 204, 28),
                Font = AppFonts.Body,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = AppColors.PageBg,
                ForeColor = AppColors.GrayText,
                Text = "Search...",
                Name = "txtSearch"
            };
            txtSearch.GotFocus += (s, e) => { if (txtSearch.Text == "Search...") { txtSearch.Text = ""; txtSearch.ForeColor = AppColors.DarkText; } };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) { txtSearch.Text = "Search..."; txtSearch.ForeColor = AppColors.GrayText; } };
            txtSearch.TextChanged += (s, e) => FilterContacts(txtSearch.Text == "Search..." ? "" : txtSearch.Text);
            contactPanel.Controls.Add(txtSearch);

            contactList = new ListBox
            {
                Bounds = new Rectangle(0, 72, 220, 508),
                Font = AppFonts.Body,
                ForeColor = AppColors.DarkText,
                BackColor = AppColors.White,
                BorderStyle = BorderStyle.None,
                ScrollAlwaysVisible = true,
                IntegralHeight = false,
                ItemHeight = 46,
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
                DrawMode = DrawMode.OwnerDrawFixed,
                Name = "contactList"
            };

            try { _contacts = isStaff ? User.GetAllBorrowers() : User.GetAllStaff(); }
            catch { _contacts = new List<User>(); }

            foreach (var u in _contacts) contactList.Items.Add(u);

            contactList.DrawItem += (s, e) =>
            {
                if (e.Index < 0) return;
                var user = (User)contactList.Items[e.Index];
                bool selected = (e.State & DrawItemState.Selected) != 0;

                e.Graphics.FillRectangle(new SolidBrush(selected ? AppColors.LightGold : AppColors.White), e.Bounds);

                bool hasUnread = false;
                try
                {
                    var v = DatabaseHelper.Scalar(
                        "SELECT COUNT(*) FROM ChatMessages WHERE SenderId=? AND ReceiverId=? AND IsRead=False",
                        DatabaseHelper.PInt("s", user.Id),
                        DatabaseHelper.PInt("r", Session.UserId));
                    hasUnread = v != null && Convert.ToInt32(v) > 0;
                }
                catch { }

                var font = hasUnread ? new Font("Segoe UI", 10f, FontStyle.Bold) : AppFonts.Body;
                var color = hasUnread ? AppColors.DarkMaroon : AppColors.DarkText;
                e.Graphics.DrawString("   " + user.Name, font, new SolidBrush(color),
                    e.Bounds.X, e.Bounds.Y + (e.Bounds.Height - font.Height) / 2);

                if (hasUnread)
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    e.Graphics.FillEllipse(new SolidBrush(AppColors.Gold),
                        e.Bounds.Right - 20, e.Bounds.Y + (e.Bounds.Height - 12) / 2, 12, 12);
                }

                e.Graphics.DrawLine(new Pen(AppColors.Border), e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            };

            contactList.SelectedIndexChanged += (s, e) =>
            {
                if (contactList.SelectedItem is User u)
                    SelectContact(u, null);
            };

            contactPanel.Controls.Add(contactList);

            this.Controls.Add(contactPanel);

            chatBox = new Panel
            {
                Location = new Point(220, 60),
                Size = new Size(700, 580),
                BackColor = AppColors.PageBg,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            var lblPlaceholder = new Label { Name = "ph", Text = "Select a contact to start chatting.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(180, 260) };
            chatBox.Controls.Add(lblPlaceholder);

            chatHeader = new Panel { Name = "ch", Bounds = new Rectangle(0, 0, 700, 50), BackColor = AppColors.White, Visible = false };
            chatHeader.Paint += (s, e) => e.Graphics.DrawLine(new Pen(AppColors.Border), 0, 49, 700, 49);
            var lblChatName = new Label { Name = "cn", Text = "", Font = AppFonts.SubHead, ForeColor = AppColors.DarkMaroon, AutoSize = true, Location = new Point(16, 14) };
            var lblChatRole = new Label { Name = "cr", Text = isStaff ? "Borrower" : "Library Staff", Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 32) };
            chatHeader.Controls.AddRange(new Control[] { lblChatName, lblChatRole });
            chatBox.Controls.Add(chatHeader);

            chatArea = new Panel { Name = "ca", Bounds = new Rectangle(0, 50, 700, 474), BackColor = AppColors.PageBg, AutoScroll = true, Visible = false };
            chatBox.Controls.Add(chatArea);

            var inputRow = new Panel { Name = "ir", Bounds = new Rectangle(0, 526, 700, 54), BackColor = AppColors.White, Visible = false };
            inputRow.Paint += (s, e) => e.Graphics.DrawLine(new Pen(AppColors.Border), 0, 0, 700, 0);

            txtMessage = new TextBox { Bounds = new Rectangle(12, 12, 570, 30), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            txtMessage.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; SendMessage(); } };

            var btnSend = CreateActionButton("Send", new Rectangle(592, 12, 90, 30), AppColors.Gold);
            btnSend.Font = AppFonts.Body;
            btnSend.Click += (s, e) => SendMessage();
            inputRow.Controls.AddRange(new Control[] { txtMessage, btnSend });
            chatBox.Controls.Add(inputRow);
            this.Controls.Add(chatBox);
        }

        private void FilterContacts(string query)
        {
            contactList.BeginUpdate();
            contactList.Items.Clear();
            foreach (var u in _contacts)
            {
                if (string.IsNullOrWhiteSpace(query) || u.Name.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                    contactList.Items.Add(u);
            }
            contactList.EndUpdate();
        }

        private void SelectContact(User user, Panel rowPanel)
        {
            selectedContact = user.Id;
            selectedName = user.Name;
            messageY = 10;

            contactList.Invalidate();

            chatArea.Controls.Clear();
            chatArea.Visible = true;

            foreach (Control c in chatBox.Controls)
            {
                if (c.Name == "ph") c.Visible = false;
                if (c.Name == "ir") c.Visible = true;
                if (c.Name == "ch")
                {
                    c.Visible = true;
                    foreach (Control lbl in c.Controls)
                    {
                        if (lbl.Name == "cn") lbl.Text = user.Name;
                    }
                }
            }

            try
            {
                var msgs = ChatMessage.GetConversation(Session.UserId, selectedContact);
                foreach (var msg in msgs)
                    AddBubble(msg.Message, msg.SenderName, msg.SenderId == Session.UserId, msg.SentAt);
                ChatMessage.MarkRead(selectedContact, Session.UserId);
            }
            catch (Exception ex)
            {
                this.Controls.Add(new Label
                {
                    Text = "Chat error: " + ex.Message + "\nMake sure the ChatMessages table exists in LibTrack.accdb.",
                    Font = AppFonts.Small,
                    ForeColor = AppColors.Borrowed,
                    AutoSize = true,
                    Location = new Point(240, 200)
                });
            }

            txtMessage.Focus();
        }

        private void SendMessage()
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text) || selectedContact == 0) return;
            string msg = txtMessage.Text.Trim();
            DateTime now = DateTime.Now;
            txtMessage.Clear();

            try
            {
                ChatMessage.Send(Session.UserId, selectedContact, msg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not send message: " + ex.Message +
                    "\n\nMake sure the ChatMessages table exists in your database.\n" +
                    "Run Block 7 from LibTrack_Setup.sql in MS Access.",
                    "Send Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AddBubble(msg, Session.UserName, isOwn: true, sentAt: now);
        }

        private void AddBubble(string text, string sender, bool isOwn, DateTime sentAt)
        {
            int bw = 420;
            int x = isOwn ? chatArea.Width - bw - 16 : 16;

            var bubble = new Panel { Bounds = new Rectangle(x, messageY, bw, 10), BackColor = isOwn ? AppColors.DarkMaroon : AppColors.White };
            bubble.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, bubble.ClientRectangle, isOwn ? AppColors.DarkMaroon : AppColors.Border, ButtonBorderStyle.Solid);

            var lblSender = new Label { Text = sender, Font = AppFonts.Badge, ForeColor = isOwn ? AppColors.LightGold : AppColors.DarkMaroon, AutoSize = true, Location = new Point(10, 8) };
            var lblText = new Label { Text = text, Font = AppFonts.Body, ForeColor = isOwn ? Color.White : AppColors.DarkText, MaximumSize = new Size(bw - 20, 0), AutoSize = true, Location = new Point(10, 26) };
            var lblTime = new Label { Text = sentAt.ToString("hh:mm tt"), Font = new Font("Segoe UI", 7.5f), ForeColor = isOwn ? Color.FromArgb(180, 255, 255, 255) : AppColors.GrayText, AutoSize = true };

            bubble.Controls.AddRange(new Control[] { lblSender, lblText, lblTime });
            bubble.Height = lblText.Bottom + 22;
            lblTime.Location = new Point(bw - lblTime.PreferredWidth - 10, bubble.Height - 18);

            chatArea.Controls.Add(bubble);
            messageY += bubble.Height + 8;
            chatArea.AutoScrollPosition = new Point(0, messageY);
        }
    }

    // ── ANALYTICS FORM ────────────────────────────────────────────
    public class AnalyticsForm : BaseContentForm
    {
        public AnalyticsForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Add(BuildSectionHeader("Analytics", "Borrowing trends, popular categories, and student activity."));

            // ── STAT CARDS ────────────────────────────────────────
            string mostActive = GetScalar("SELECT TOP 1 Format(BorrowDate,'mmmm yyyy') FROM BorrowRecords GROUP BY Format(BorrowDate,'mmmm yyyy') ORDER BY COUNT(*) DESC");
            string avgBorrow = GetScalarFormat("SELECT AVG(cnt) FROM (SELECT COUNT(*) AS cnt FROM BorrowRecords GROUP BY StudentId) AS t");
            string fineTotal = GetScalarCurrency("SELECT SUM(AmountPaid) FROM Fines");

            string[] cardTitles = { "Most Active Month", "Avg. Borrows / Student", "Total Fines Collected" };
            string[] cardValues = { string.IsNullOrEmpty(mostActive) ? "N/A" : mostActive, string.IsNullOrEmpty(avgBorrow) ? "0" : avgBorrow, string.IsNullOrEmpty(fineTotal) ? "PHP 0.00" : fineTotal };
            Color[] cardColors = { AppColors.DarkMaroon, AppColors.Gold, AppColors.Available };
            for (int i = 0; i < cardTitles.Length; i++)
                this.Controls.Add(MakeStatCard(cardTitles[i], cardValues[i], cardColors[i], new Point(16 + i * 295, 68)));

            // ── CHART: BORROWS BY CATEGORY ────────────────────────
            this.Controls.Add(new Label { Text = "Borrows by Category", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(16, 196) });

            try
            {
                var dtCat = DatabaseHelper.Query(
                    @"SELECT TOP 7 c.Name, COUNT(*) AS Cnt
                      FROM (BorrowRecords br
                      LEFT JOIN Books b ON br.BookId = b.Id)
                      LEFT JOIN Categories c ON b.CategoryId = c.Id
                      GROUP BY c.Name ORDER BY COUNT(*) DESC");

                var catLabels = new List<string>();
                var catValues = new List<double>();
                foreach (System.Data.DataRow row in dtCat.Rows)
                {
                    catLabels.Add(row["Name"].ToString());
                    catValues.Add(Convert.ToDouble(row["Cnt"]));
                }

                var catChart = BuildBarChart(catLabels, catValues,
                    System.Drawing.Color.FromArgb(107, 0, 0));   // maroon
                catChart.Bounds = new Rectangle(16, 220, 430, 220);
                this.Controls.Add(catChart);
            }
            catch { }

            // ── CHART: BORROWS BY COURSE ──────────────────────────
            this.Controls.Add(new Label { Text = "Borrows by Course", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(470, 196) });

            try
            {
                var dtCourse = DatabaseHelper.Query(
                    @"SELECT TOP 7 u.Course, COUNT(*) AS Cnt
                      FROM BorrowRecords br LEFT JOIN Users u ON br.StudentId = u.Id
                      WHERE u.Course IS NOT NULL AND u.Course <> ''
                      GROUP BY u.Course ORDER BY COUNT(*) DESC");

                var courseLabels = new List<string>();
                var courseValues = new List<double>();
                foreach (System.Data.DataRow row in dtCourse.Rows)
                {
                    courseLabels.Add(row["Course"].ToString());
                    courseValues.Add(Convert.ToDouble(row["Cnt"]));
                }

                var courseChart = BuildBarChart(courseLabels, courseValues,
                    System.Drawing.Color.FromArgb(201, 162, 39));  // gold
                courseChart.Bounds = new Rectangle(470, 220, 430, 220);
                this.Controls.Add(courseChart);
            }
            catch { }

            // ── MOST BORROWED BOOKS TABLE ─────────────────────────
            this.Controls.Add(new Label { Text = "Most Borrowed Books", Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(16, 462) });

            try
            {
                var dt3 = DatabaseHelper.Query(
                    @"SELECT TOP 5 b.Title, c.Name AS Cat, COUNT(*) AS Cnt, b.AvailableCopies
                      FROM (BorrowRecords br
                      LEFT JOIN Books b ON br.BookId = b.Id)
                      LEFT JOIN Categories c ON b.CategoryId = c.Id
                      GROUP BY b.Title, c.Name, b.AvailableCopies
                      ORDER BY COUNT(*) DESC");

                string[] cols = { "Rank", "Title", "Category", "Borrows", "Availability" };
                int[] colX = { 16, 80, 380, 530, 660 };
                for (int c = 0; c < cols.Length; c++)
                    this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 488) });

                for (int r = 0; r < dt3.Rows.Count; r++)
                {
                    int rowY = 510 + r * 34;
                    bool avail = Convert.ToInt32(dt3.Rows[r]["AvailableCopies"]) > 0;

                    var rowPanel = new Panel
                    {
                        Bounds = new Rectangle(0, rowY - 4, 900, 34),
                        BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg
                    };
                    this.Controls.Add(rowPanel);

                    string[] cells = { (r + 1).ToString(), dt3.Rows[r]["Title"].ToString(), dt3.Rows[r]["Cat"].ToString(), dt3.Rows[r]["Cnt"].ToString(), avail ? "Available" : "Borrowed" };
                    Color sc = avail ? AppColors.Available : AppColors.Borrowed;
                    for (int c = 0; c < cells.Length; c++)
                        rowPanel.Controls.Add(new Label
                        {
                            Text = cells[c],
                            Font = new Font("Segoe UI", 9.5f, (c == 0 || c == 4) ? FontStyle.Bold : FontStyle.Regular),
                            ForeColor = c == 4 ? sc : (c == 0 ? AppColors.DarkMaroon : AppColors.DarkText),
                            AutoSize = true,
                            Location = new Point(colX[c], 4)
                        });
                }
            }
            catch { }

            this.AutoScrollMinSize = new System.Drawing.Size(0, 700);
        }

        private CartesianChart BuildBarChart(
            List<string> labels, List<double> values, System.Drawing.Color barColor)
        {
            var skColor = new SKColor(barColor.R, barColor.G, barColor.B, barColor.A);

            var series = new ColumnSeries<double>
            {
                Values = values.ToArray(),
                Fill = new SolidColorPaint(skColor),
                Stroke = null,
                MaxBarWidth = 28,
                DataLabelsPaint = new SolidColorPaint(new SKColor(34, 34, 34)),
                DataLabelsSize = 11,
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString("0")
            };

            var chart = new CartesianChart
            {
                Series = new ISeries[] { series },
                XAxes = new[]
                {
                    new Axis
                    {
                        Labels          = labels.ToArray(),
                        LabelsPaint     = new SolidColorPaint(new SKColor(89, 89, 89)),
                        LabelsRotation  = -30,
                        TextSize        = 11,
                        SeparatorsPaint = null
                    }
                },
                YAxes = new[]
                {
                    new Axis
                    {
                        LabelsPaint     = new SolidColorPaint(new SKColor(89, 89, 89)),
                        TextSize        = 10,
                        SeparatorsPaint = new SolidColorPaint(new SKColor(220, 210, 185))
                    }
                },
                LegendPosition = LiveChartsCore.Measure.LegendPosition.Hidden,
                BackColor = System.Drawing.Color.White,
                TooltipPosition = LiveChartsCore.Measure.TooltipPosition.Top
            };

            return chart;
        }

        // ── SCALAR HELPERS ────────────────────────────────────────
        private string GetScalar(string sql)
        {
            try { var v = DatabaseHelper.Scalar(sql); return v == null || v == DBNull.Value ? "" : v.ToString(); }
            catch { return ""; }
        }
        private string GetScalarFormat(string sql)
        {
            try { var v = DatabaseHelper.Scalar(sql); return v == null || v == DBNull.Value ? "0" : Convert.ToDouble(v).ToString("0.0"); }
            catch { return "0"; }
        }
        private string GetScalarCurrency(string sql)
        {
            try { var v = DatabaseHelper.Scalar(sql); return v == null || v == DBNull.Value ? "PHP 0.00" : $"PHP {Convert.ToDouble(v):0.00}"; }
            catch { return "PHP 0.00"; }
        }

        private Panel MakeStatCard(string title, string value, Color accent, Point loc)
        {
            var card = new Panel { Bounds = new Rectangle(loc.X, loc.Y, 270, 100), BackColor = AppColors.White };
            card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
            card.Controls.Add(new Label { Bounds = new Rectangle(0, 0, 270, 5), BackColor = accent });
            card.Controls.Add(new Label { Text = value, Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(14, 20) });
            card.Controls.Add(new Label { Text = title, Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(14, 66) });
            return card;
        }
    }


    // ── MANAGE USERS ──────────────────────────────────────────────
    public class ManageUsersForm : BaseContentForm
    {
        private string _activeTab = "Active";  
        private string _roleFilter = "All";
        private TextBox _txtSearch;

        public ManageUsersForm() { InitializeUI(); }

        private void InitializeUI()
        {
            this.Controls.Clear();
            this.Controls.Add(BuildSectionHeader("Manage Users", "Create and manage all user accounts."));

            var btnAdd = CreateActionButton("+ Add User", new Rectangle(760, 20, 120, 32), AppColors.Available);
            btnAdd.Click += (s, e) =>
            {
                var dlg = new AddUserForm();
                if (dlg.ShowDialog() == DialogResult.OK) { this.Controls.Clear(); InitializeUI(); }
            };
            this.Controls.Add(btnAdd);

            this.Controls.Add(new Label { Text = "Search:", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 72) });
            _txtSearch = new TextBox { Bounds = new Rectangle(70, 68, 240, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            _txtSearch.TextChanged += (s, e) => RenderTable();
            this.Controls.Add(_txtSearch);

            this.Controls.Add(new Label { Text = "Role:", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(326, 72) });
            string[] roles = { "All", "Student", "Teacher", "Assistant" };
            int rx = 364;
            foreach (var role in roles)
            {
                string r = role; string rCopy = r;
                var rb = CreateActionButton(r, new Rectangle(rx, 66, 76, 28),
                    _roleFilter == r ? AppColors.DarkMaroon : Color.FromArgb(200, 200, 200));
                rb.ForeColor = _roleFilter == r ? Color.White : AppColors.DarkText;
                rb.Click += (s, e) => { _roleFilter = rCopy; InitializeUI(); };
                this.Controls.Add(rb);
                rx += 82;
            }

            var tabActive = CreateActionButton("Active Users", new Rectangle(16, 104, 130, 32),
                _activeTab == "Active" ? AppColors.DarkMaroon : Color.FromArgb(210, 210, 210));
            tabActive.ForeColor = _activeTab == "Active" ? Color.White : AppColors.DarkText;
            tabActive.Click += (s, e) => { _activeTab = "Active"; InitializeUI(); };
            this.Controls.Add(tabActive);

            int pendingCount = 0;
            try { pendingCount = User.GetPendingApproval().Count; } catch { }
            string pendingLabel = pendingCount > 0 ? $"Pending Approval ({pendingCount})" : "Pending Approval";
            var tabPending = CreateActionButton(pendingLabel, new Rectangle(156, 104, 180, 32),
                _activeTab == "Pending" ? AppColors.Gold : Color.FromArgb(210, 210, 210));
            tabPending.ForeColor = _activeTab == "Pending" ? Color.White : AppColors.DarkText;
            tabPending.Click += (s, e) => { _activeTab = "Pending"; InitializeUI(); };
            this.Controls.Add(tabPending);

            RenderTable();
        }

        private void RenderTable()
        {
            var toRemove = new List<Control>();
            foreach (Control c in this.Controls)
                if (c.Location.Y >= 148) toRemove.Add(c);
            foreach (var c in toRemove) this.Controls.Remove(c);

            string search = _txtSearch?.Text ?? "";

            if (_activeTab == "Active")
                RenderActiveTab(search);
            else
                RenderPendingTab(search);
        }

        private void RenderActiveTab(string search)
        {
            string[] cols = { "Name", "Username", "Role", "Course", "Status", "Action" };
            int[] colX = { 16, 220, 380, 520, 680, 754 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 148) });

            List<User> users = new List<User>();
            try
            {
                string sql = _roleFilter == "All"
                    ? "SELECT * FROM Users WHERE IsActive=True ORDER BY Role, Name"
                    : "SELECT * FROM Users WHERE Role=? AND IsActive=True ORDER BY Name";
                var parms = _roleFilter == "All"
                    ? new OleDbParameter[0]
                    : new[] { DatabaseHelper.PText("r", _roleFilter) };
                var dt = DatabaseHelper.Query(sql, parms);
                foreach (System.Data.DataRow row in dt.Rows)
                    users.Add(User.FromRow(row));
            }
            catch { }

            if (!string.IsNullOrWhiteSpace(search))
                users = users.FindAll(u => u.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                                        || u.Username.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            for (int r = 0; r < users.Count; r++)
            {
                int rowY = 172 + r * 46;
                var user = users[r];

                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 46), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                Color roleColor = user.Role == "Librarian" ? AppColors.DarkMaroon
                                : user.Role == "Assistant" ? AppColors.Borrowed
                                : user.Role == "Teacher"   ? Color.FromArgb(0, 120, 180)
                                : AppColors.Available;

                string[] cells = { user.Name, user.Username, user.Role, user.Course ?? "" };
                Color[] fg = { AppColors.DarkText, AppColors.GrayText, roleColor, AppColors.Gold };
                for (int c = 0; c < cells.Length; c++)
                    rowPanel.Controls.Add(new Label { Text = cells[c], Font = new Font("Segoe UI", 9.5f, c == 2 ? FontStyle.Bold : FontStyle.Regular), ForeColor = fg[c], AutoSize = true, Location = new Point(colX[c], 4) });

                rowPanel.Controls.Add(new Label { Text = "Active", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = AppColors.Available, AutoSize = true, Location = new Point(colX[4], 4) });

                int uid = user.Id;
                var btnDeact = CreateActionButton("Deactivate", new Rectangle(colX[5], 2, 88, 26), AppColors.Borrowed);
                btnDeact.Click += (s, e) =>
                {
                    try { DatabaseHelper.Execute("UPDATE Users SET IsActive=? WHERE Id=?", DatabaseHelper.PBool("a", false), DatabaseHelper.PInt("id", uid)); this.Controls.Clear(); InitializeUI(); }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                };
                rowPanel.Controls.Add(btnDeact);
            }

            if (users.Count == 0)
                this.Controls.Add(new Label { Text = "No active users found.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 172) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 172 + users.Count * 46 + 20);
        }

        private void RenderPendingTab(string search)
        {
            this.Controls.Add(new Label { Text = "Accounts awaiting librarian approval (Teacher / Assistant registrations).", Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 148) });

            string[] cols = { "Name", "Username", "Role", "Actions" };
            int[] colX = { 16, 220, 380, 520 };
            for (int c = 0; c < cols.Length; c++)
                this.Controls.Add(new Label { Text = cols[c], Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[c], 170) });

            List<User> pending = new List<User>();
            try { pending = User.GetPendingApproval(); } catch { }

            if (!string.IsNullOrWhiteSpace(search))
                pending = pending.FindAll(u => u.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                                            || u.Username.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);

            for (int r = 0; r < pending.Count; r++)
            {
                int rowY = 194 + r * 46;
                var user = pending[r];
                var rowPanel = new Panel { Bounds = new Rectangle(0, rowY - 4, 920, 46), BackColor = r % 2 == 0 ? AppColors.White : AppColors.PageBg };
                this.Controls.Add(rowPanel);

                Color roleColor = user.Role == "Teacher" ? Color.FromArgb(0, 120, 180) : AppColors.Borrowed;
                rowPanel.Controls.Add(new Label { Text = user.Name, Font = AppFonts.Body, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(colX[0], 4) });
                rowPanel.Controls.Add(new Label { Text = user.Username, Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(colX[1], 4) });
                rowPanel.Controls.Add(new Label { Text = user.Role, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = roleColor, AutoSize = true, Location = new Point(colX[2], 4) });

                int uid = user.Id; string uName = user.Name;
                var btnApprove = CreateActionButton("Approve", new Rectangle(colX[3], 2, 78, 26), AppColors.Available);
                btnApprove.Click += (s, e) =>
                {
                    try
                    {
                        DatabaseHelper.Execute("UPDATE Users SET IsActive=? WHERE Id=?", DatabaseHelper.PBool("a", true), DatabaseHelper.PInt("id", uid));
                        MessageBox.Show($"\"{uName}\" approved and can now log in.", "Approved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Controls.Clear(); InitializeUI();
                    }
                    catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                };
                var btnReject = CreateActionButton("Reject", new Rectangle(colX[3] + 86, 2, 78, 26), AppColors.Borrowed);
                btnReject.Click += (s, e) =>
                {
                    if (MessageBox.Show($"Reject and delete \"{uName}\"?", "Confirm Reject", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        try { User.Delete(uid); this.Controls.Clear(); InitializeUI(); }
                        catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                    }
                };
                rowPanel.Controls.AddRange(new Control[] { btnApprove, btnReject });
            }

            if (pending.Count == 0)
                this.Controls.Add(new Label { Text = "No pending approval requests.", Font = AppFonts.Body, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(16, 194) });

            this.AutoScrollMinSize = new System.Drawing.Size(0, 194 + pending.Count * 46 + 20);
        }
    }

    // ── ADD USER FORM (Librarian adds any user type) ───────────────
    public class AddUserForm : Form
    {
        private TextBox txtName, txtUsername, txtPassword, txtConfirm;
        private ComboBox cboCourse, cboRole;
        private Label lblError, lblCourse;
        private readonly string _lockedRole;  

        public AddUserForm(string lockedRole = null)
        {
            _lockedRole = lockedRole;
            this.Text = lockedRole != null ? $"Register as {lockedRole}" : "Add New User";
            this.Size = new System.Drawing.Size(480, 540);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.White;

            Color headerColor = lockedRole == "Teacher" ? System.Drawing.Color.FromArgb(0, 100, 160) : AppColors.DarkMaroon;
            var header = new Panel { Bounds = new System.Drawing.Rectangle(0, 0, 480, 56), BackColor = headerColor };
            header.Controls.Add(new Label { Text = this.Text, Font = AppFonts.Heading, ForeColor = System.Drawing.Color.White, AutoSize = true, Location = new System.Drawing.Point(18, 14) });
            this.Controls.Add(header);

            int fy = 72, gap = 58;

            AddField("Role", 24, fy);
            if (_lockedRole != null)
            {
                cboRole = new ComboBox { Bounds = new System.Drawing.Rectangle(24, fy + 18, 200, 28), Font = AppFonts.Body, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = AppColors.PageBg, FlatStyle = FlatStyle.Flat };
                cboRole.Items.Add(_lockedRole);
                cboRole.SelectedIndex = 0;
                cboRole.Enabled = false;
            }
            else
            {
                cboRole = new ComboBox { Bounds = new System.Drawing.Rectangle(24, fy + 18, 200, 28), Font = AppFonts.Body, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = AppColors.PageBg, FlatStyle = FlatStyle.Flat };
                foreach (var role in new[] { "Student", "Teacher", "Assistant" }) cboRole.Items.Add(role);
                cboRole.SelectedIndex = 0;
            }
            cboRole.SelectedIndexChanged += (s, e) => UpdateCourseVisibility();
            this.Controls.Add(cboRole);

            AddField("Full Name", 24, fy + gap);
            txtName = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap + 18, 420, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            this.Controls.Add(txtName);

            AddField("Username", 24, fy + gap * 2);
            txtUsername = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap * 2 + 18, 420, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            this.Controls.Add(txtUsername);

            lblCourse = new Label { Text = "Course", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new System.Drawing.Point(24, fy + gap * 3) };
            this.Controls.Add(lblCourse);
            cboCourse = new ComboBox { Bounds = new System.Drawing.Rectangle(24, fy + gap * 3 + 18, 200, 28), Font = AppFonts.Body, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = AppColors.PageBg, FlatStyle = FlatStyle.Flat };
            foreach (var c in new[] { "BSARCH", "BSCHE", "BSCE", "BSCpE", "BSEE", "BSECE", "BSIE", "BSME", "BSEM" }) cboCourse.Items.Add(c);
            cboCourse.SelectedIndex = 0;
            this.Controls.Add(cboCourse);

            AddField("Password", 24, fy + gap * 4);
            txtPassword = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap * 4 + 18, 200, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, PasswordChar = '*' };
            this.Controls.Add(txtPassword);

            AddField("Confirm Password", 234, fy + gap * 4);
            txtConfirm = new TextBox { Bounds = new System.Drawing.Rectangle(234, fy + gap * 4 + 18, 200, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, PasswordChar = '*' };
            this.Controls.Add(txtConfirm);

            lblError = new Label { Text = "", Font = AppFonts.Small, ForeColor = AppColors.Borrowed, AutoSize = true, Location = new System.Drawing.Point(24, fy + gap * 5 + 4) };
            this.Controls.Add(lblError);

            var btnSave = new Button { Text = "Save User", Bounds = new System.Drawing.Rectangle(24, 430, 140, 40), Font = AppFonts.Body, BackColor = AppColors.Available, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Cancel", Bounds = new System.Drawing.Rectangle(178, 430, 100, 40), Font = AppFonts.Body, BackColor = AppColors.PageBg, ForeColor = AppColors.DarkText, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, DialogResult = DialogResult.Cancel };
            btnCancel.FlatAppearance.BorderColor = AppColors.Border;
            this.Controls.Add(btnCancel);

            UpdateCourseVisibility();
        }

        private void UpdateCourseVisibility()
        {
            bool hasCourse = cboRole.SelectedItem?.ToString() != "Assistant";
            lblCourse.Visible = hasCourse;
            cboCourse.Visible = hasCourse;
        }

        private void AddField(string label, int x, int y)
            => this.Controls.Add(new Label { Text = label, Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new System.Drawing.Point(x, y) });

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            string role = cboRole.SelectedItem?.ToString() ?? "Student";

            if (string.IsNullOrWhiteSpace(txtName.Text))     { lblError.Text = "Full name is required."; return; }
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { lblError.Text = "Username is required."; return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { lblError.Text = "Password is required."; return; }
            if (txtPassword.Text != txtConfirm.Text)          { lblError.Text = "Passwords do not match."; return; }

            try
            {
                var check = DatabaseHelper.Scalar("SELECT COUNT(*) FROM Users WHERE Username=?", DatabaseHelper.PText("u", txtUsername.Text.Trim()));
                if (check != null && Convert.ToInt32(check) > 0) { lblError.Text = "Username already exists."; return; }

                string course = (role != "Assistant") ? (cboCourse.SelectedItem?.ToString() ?? "") : "";

                DatabaseHelper.Execute(
                    "INSERT INTO Users (Name,Username,PasswordHash,Role,Course,ProfileImagePath,IsActive) VALUES (?,?,?,?,?,?,?)",
                    DatabaseHelper.PText("n", txtName.Text.Trim()),
                    DatabaseHelper.PText("u", txtUsername.Text.Trim()),
                    DatabaseHelper.PText("pw", txtPassword.Text),
                    DatabaseHelper.PText("r", role),
                    DatabaseHelper.PText("c", course),
                    DatabaseHelper.PText("img", ""),
                    DatabaseHelper.PBool("ia", true));

                string msg = _lockedRole != null
                    ? $"Account created successfully. You can now log in."
                    : $"{role} \"{txtName.Text.Trim()}\" added successfully.";
                MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { lblError.Text = "Error: " + ex.Message; }
        }
    }

    // ── ASSISTANT SELF-REGISTER FORM ─────────────────────────────
    public class AssistantRegisterForm : Form
    {
        private TextBox txtName, txtUsername, txtPassword, txtConfirm;
        private Label lblError;

        public AssistantRegisterForm()
        {
            this.Text = "Register as Library Assistant";
            this.Size = new System.Drawing.Size(460, 470);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.White;

            var header = new Panel { Bounds = new System.Drawing.Rectangle(0, 0, 460, 56), BackColor = AppColors.Borrowed };
            header.Controls.Add(new Label { Text = "Register as Library Assistant", Font = AppFonts.Heading, ForeColor = System.Drawing.Color.White, AutoSize = true, Location = new System.Drawing.Point(18, 14) });
            this.Controls.Add(header);

            int fy = 72, gap = 58;
            AddField("Full Name", 24, fy);
            txtName = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + 18, 400, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            this.Controls.Add(txtName);

            AddField("Username", 24, fy + gap);
            txtUsername = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap + 18, 400, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            this.Controls.Add(txtUsername);

            AddField("Password", 24, fy + gap * 2);
            txtPassword = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap * 2 + 18, 190, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, PasswordChar = '*' };
            this.Controls.Add(txtPassword);

            AddField("Confirm Password", 234, fy + gap * 2);
            txtConfirm = new TextBox { Bounds = new System.Drawing.Rectangle(234, fy + gap * 2 + 18, 190, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, PasswordChar = '*' };
            this.Controls.Add(txtConfirm);

            var noteBar = new Panel { Bounds = new System.Drawing.Rectangle(24, fy + gap * 3 + 8, 400, 44), BackColor = Color.FromArgb(255, 240, 240) };
            noteBar.Paint += (s2, e2) => ControlPaint.DrawBorder(e2.Graphics, noteBar.ClientRectangle, AppColors.Borrowed, ButtonBorderStyle.Solid);
            noteBar.Controls.Add(new Label { Text = "Your account requires librarian approval before you can log in.", Font = AppFonts.Small, ForeColor = AppColors.DarkMaroon, AutoSize = true, Location = new System.Drawing.Point(10, 12) });
            this.Controls.Add(noteBar);

            lblError = new Label { Text = "", Font = AppFonts.Small, ForeColor = AppColors.Borrowed, AutoSize = true, Location = new System.Drawing.Point(24, fy + gap * 4 + 4) };
            this.Controls.Add(lblError);

            var btnSave = new Button { Text = "Submit Registration", Bounds = new System.Drawing.Rectangle(24, 390, 180, 40), Font = AppFonts.Body, BackColor = AppColors.Borrowed, ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Cancel", Bounds = new System.Drawing.Rectangle(214, 390, 100, 40), Font = AppFonts.Body, BackColor = AppColors.PageBg, ForeColor = AppColors.DarkText, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, DialogResult = DialogResult.Cancel };
            btnCancel.FlatAppearance.BorderColor = AppColors.Border;
            this.Controls.Add(btnCancel);
        }

        private void AddField(string label, int x, int y)
            => this.Controls.Add(new Label { Text = label, Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new System.Drawing.Point(x, y) });

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text))     { lblError.Text = "Full name is required."; return; }
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { lblError.Text = "Username is required."; return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { lblError.Text = "Password is required."; return; }
            if (txtPassword.Text != txtConfirm.Text)          { lblError.Text = "Passwords do not match."; return; }

            try
            {
                var check = DatabaseHelper.Scalar("SELECT COUNT(*) FROM Users WHERE Username=?", DatabaseHelper.PText("u", txtUsername.Text.Trim()));
                if (check != null && Convert.ToInt32(check) > 0) { lblError.Text = "Username already exists."; return; }

                DatabaseHelper.Execute(
                    "INSERT INTO Users (Name,Username,PasswordHash,Role,Course,ProfileImagePath,IsActive) VALUES (?,?,?,?,?,?,?)",
                    DatabaseHelper.PText("n", txtName.Text.Trim()),
                    DatabaseHelper.PText("u", txtUsername.Text.Trim()),
                    DatabaseHelper.PText("pw", txtPassword.Text),
                    DatabaseHelper.PText("r", "Assistant"),
                    DatabaseHelper.PText("c", ""),
                    DatabaseHelper.PText("img", ""),
                    DatabaseHelper.PBool("ia", false));

                MessageBox.Show("Registration submitted!\n\nA librarian will review and approve your account.\nYou will be able to log in once approved.", "Registration Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { lblError.Text = "Error: " + ex.Message; }
        }
    }

    public class TeacherRegisterForm : Form
    {
        private TextBox txtName, txtUsername, txtPassword, txtConfirm;
        private ComboBox cboCourse;
        private Label lblError;

        public TeacherRegisterForm()
        {
            this.Text = "Register as Teacher";
            this.Size = new System.Drawing.Size(460, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.White;

            var header = new Panel { Bounds = new System.Drawing.Rectangle(0, 0, 460, 56), BackColor = Color.FromArgb(0, 100, 160) };
            header.Controls.Add(new Label { Text = "Register as Teacher", Font = AppFonts.Heading, ForeColor = System.Drawing.Color.White, AutoSize = true, Location = new System.Drawing.Point(18, 14) });
            this.Controls.Add(header);

            int fy = 72, gap = 58;
            AddField("Full Name", 24, fy);
            txtName = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + 18, 400, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            this.Controls.Add(txtName);

            AddField("Username", 24, fy + gap);
            txtUsername = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap + 18, 400, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg };
            this.Controls.Add(txtUsername);

            AddField("Department / Course", 24, fy + gap * 2);
            cboCourse = new ComboBox { Bounds = new System.Drawing.Rectangle(24, fy + gap * 2 + 18, 190, 28), Font = AppFonts.Body, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = AppColors.PageBg, FlatStyle = FlatStyle.Flat };
            foreach (var c in new[] { "BSARCH", "BSCHE", "BSCE", "BSCpE", "BSEE", "BSECE", "BSIE", "BSME", "BSEM" }) cboCourse.Items.Add(c);
            cboCourse.SelectedIndex = 0;
            this.Controls.Add(cboCourse);

            AddField("Password", 24, fy + gap * 3);
            txtPassword = new TextBox { Bounds = new System.Drawing.Rectangle(24, fy + gap * 3 + 18, 190, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, PasswordChar = '*' };
            this.Controls.Add(txtPassword);

            AddField("Confirm Password", 234, fy + gap * 3);
            txtConfirm = new TextBox { Bounds = new System.Drawing.Rectangle(234, fy + gap * 3 + 18, 190, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, PasswordChar = '*' };
            this.Controls.Add(txtConfirm);

            var noteBar = new Panel { Bounds = new System.Drawing.Rectangle(24, fy + gap * 4 + 8, 400, 44), BackColor = Color.FromArgb(255, 248, 220) };
            noteBar.Paint += (s2, e2) => System.Windows.Forms.ControlPaint.DrawBorder(e2.Graphics, noteBar.ClientRectangle, AppColors.Gold, ButtonBorderStyle.Solid);
            noteBar.Controls.Add(new Label { Text = "Your account requires librarian approval before you can log in.", Font = AppFonts.Small, ForeColor = AppColors.DarkMaroon, AutoSize = true, Location = new System.Drawing.Point(10, 12) });
            this.Controls.Add(noteBar);

            lblError = new Label { Text = "", Font = AppFonts.Small, ForeColor = AppColors.Borrowed, AutoSize = true, Location = new System.Drawing.Point(24, fy + gap * 5 + 4) };
            this.Controls.Add(lblError);

            var btnSave = new Button { Text = "Submit Registration", Bounds = new System.Drawing.Rectangle(24, 430, 180, 40), Font = AppFonts.Body, BackColor = Color.FromArgb(0, 100, 160), ForeColor = System.Drawing.Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            var btnCancel = new Button { Text = "Cancel", Bounds = new System.Drawing.Rectangle(214, 430, 100, 40), Font = AppFonts.Body, BackColor = AppColors.PageBg, ForeColor = AppColors.DarkText, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, DialogResult = DialogResult.Cancel };
            btnCancel.FlatAppearance.BorderColor = AppColors.Border;
            this.Controls.Add(btnCancel);
        }

        private void AddField(string label, int x, int y)
            => this.Controls.Add(new Label { Text = label, Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new System.Drawing.Point(x, y) });

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text))     { lblError.Text = "Full name is required."; return; }
            if (string.IsNullOrWhiteSpace(txtUsername.Text)) { lblError.Text = "Username is required."; return; }
            if (string.IsNullOrWhiteSpace(txtPassword.Text)) { lblError.Text = "Password is required."; return; }
            if (txtPassword.Text != txtConfirm.Text)          { lblError.Text = "Passwords do not match."; return; }

            try
            {
                var check = DatabaseHelper.Scalar("SELECT COUNT(*) FROM Users WHERE Username=?", DatabaseHelper.PText("u", txtUsername.Text.Trim()));
                if (check != null && Convert.ToInt32(check) > 0) { lblError.Text = "Username already exists."; return; }

                // IsActive=False → pending approval
                DatabaseHelper.Execute(
                    "INSERT INTO Users (Name,Username,PasswordHash,Role,Course,ProfileImagePath,IsActive) VALUES (?,?,?,?,?,?,?)",
                    DatabaseHelper.PText("n", txtName.Text.Trim()),
                    DatabaseHelper.PText("u", txtUsername.Text.Trim()),
                    DatabaseHelper.PText("pw", txtPassword.Text),
                    DatabaseHelper.PText("r", "Teacher"),
                    DatabaseHelper.PText("c", cboCourse.SelectedItem?.ToString() ?? ""),
                    DatabaseHelper.PText("img", ""),
                    DatabaseHelper.PBool("ia", false));

                MessageBox.Show("Registration submitted!\n\nA librarian will review and approve your account.\nYou will be able to log in once approved.", "Registration Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex) { lblError.Text = "Error: " + ex.Message; }
        }
    }
}