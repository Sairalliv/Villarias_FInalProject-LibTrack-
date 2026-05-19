using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibTrack
{
    public class BookDetailForm : Form
    {
        private readonly Book book;
        private readonly bool isEdit;

        public BookDetailForm(Book book, bool isEdit = false)
        {
            this.book = book;
            this.isEdit = isEdit;
            InitializeUI();
        }

        public BookDetailForm(string[] bookData, bool isEdit = false)
        {
            this.isEdit = isEdit;
            if (bookData != null)
            {
                this.book = new Book
                {
                    Title = bookData[0],
                    Author = bookData[1],
                    CategoryName = bookData[2],
                    ISBN = bookData.Length > 4 ? bookData[4] : "",
                    AvailableCopies = bookData[3] == "Available" ? 1 : 0
                };
            }
            InitializeUI();
        }

        private TextBox txtTitle, txtAuthor, txtISBN, txtYear, txtPublisher;
        private ComboBox cboCat;
        private NumericUpDown nudCopies;

        private void InitializeUI()
        {
            bool isNew = book == null;
            string title = isNew ? "" : book.Title;
            string author = isNew ? "" : book.Author;
            string category = isNew ? "" : book.CategoryName;
            string isbn = isNew ? "" : book.ISBN;
            string year = isNew ? "" : book.YearPublished;
            string pub = isNew ? "" : book.Publisher;
            bool avail = isNew ? true : book.IsAvailable();
            int copies = isNew ? 1 : book.TotalCopies;

            this.Text = isNew ? "Add New Book" : title;
            this.Size = new Size(600, 590);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = AppColors.White;

            var header = new Panel { Bounds = new Rectangle(0, 0, 600, 60), BackColor = AppColors.DarkMaroon };
            header.Controls.Add(new Label { Text = isNew ? "Add New Book" : "Book Details", Font = AppFonts.Heading, ForeColor = Color.White, AutoSize = true, Location = new Point(20, 18) });
            this.Controls.Add(header);

            var cover = new Panel { Bounds = new Rectangle(24, 80, 120, 160), BackColor = AppColors.Gold };
            cover.Controls.Add(new Label { Text = isNew ? "?" : (title.Length > 0 ? title[0].ToString() : "?"), Font = new Font("Segoe UI", 42f, FontStyle.Bold), ForeColor = Color.FromArgb(80, 255, 255, 255), AutoSize = true, Location = new Point(28, 52) });
            this.Controls.Add(cover);

            bool editable = isEdit || isNew || Session.Role == "Librarian" || Session.Role == "Assistant";
            int fx = 165;

            this.Controls.Add(new Label { Text = "Title", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 80) });
            txtTitle = new TextBox { Text = title, Bounds = new Rectangle(fx, 98, 390, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, ReadOnly = !editable };
            this.Controls.Add(txtTitle);

            this.Controls.Add(new Label { Text = "Author", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 136) });
            txtAuthor = new TextBox { Text = author, Bounds = new Rectangle(fx, 154, 390, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, ReadOnly = !editable };
            this.Controls.Add(txtAuthor);

            this.Controls.Add(new Label { Text = "ISBN", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 192) });
            txtISBN = new TextBox { Text = isbn, Bounds = new Rectangle(fx, 210, 180, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, ReadOnly = !editable };
            this.Controls.Add(txtISBN);

            this.Controls.Add(new Label { Text = "Year Published", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx + 200, 192) });
            txtYear = new TextBox { Text = year, Bounds = new Rectangle(fx + 200, 210, 188, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, ReadOnly = !editable };
            this.Controls.Add(txtYear);

            this.Controls.Add(new Label { Text = "Category", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 248) });
            if (editable)
            {
                cboCat = new ComboBox { Bounds = new Rectangle(fx, 266, 180, 28), Font = AppFonts.Body, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = AppColors.PageBg, FlatStyle = FlatStyle.Flat };
                try
                {
                    var cats = Category.GetAll();
                    foreach (var cat in cats) cboCat.Items.Add(cat.Name);
                }
                catch
                {
                    foreach (var n in new[] { "Programming", "Computer Sci", "Fiction", "History", "Psychology", "Sci-Fi", "Philosophy", "Science", "Mathematics", "Engineering", "Business" })
                        cboCat.Items.Add(n);
                }
                if (!string.IsNullOrEmpty(category)) cboCat.SelectedItem = category;
                else if (cboCat.Items.Count > 0) cboCat.SelectedIndex = 0;
                this.Controls.Add(cboCat);
            }
            else
            {
                var catTag = new Label { Text = category, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = AppColors.DarkMaroon, BackColor = AppColors.LightGold, AutoSize = true, Location = new Point(fx, 266), Padding = new Padding(6, 3, 6, 3) };
                this.Controls.Add(catTag);
            }

            this.Controls.Add(new Label { Text = "Publisher", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx + 200, 248) });
            txtPublisher = new TextBox { Text = pub, Bounds = new Rectangle(fx + 200, 266, 188, 28), Font = AppFonts.Body, BorderStyle = BorderStyle.FixedSingle, BackColor = AppColors.PageBg, ReadOnly = !editable };
            this.Controls.Add(txtPublisher);

            if (!isNew && (Session.Role == "Librarian" || Session.Role == "Assistant"))
            {
                this.Controls.Add(new Label { Text = "Status", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 308) });
                this.Controls.Add(new Label { Text = book.GetAvailabilityLabel(), Font = AppFonts.Badge, ForeColor = Color.White, BackColor = avail ? AppColors.Available : AppColors.Borrowed, AutoSize = true, Location = new Point(fx, 326), Padding = new Padding(8, 4, 8, 4) });
                int liveBorrowed = BorrowRecord.GetActiveBorrowCount(book.Id);
                int liveAvailable = Math.Max(0, book.TotalCopies - liveBorrowed);
                this.Controls.Add(new Label { Text = $"({liveAvailable} of {book.TotalCopies} available)", Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 352) });

                this.Controls.Add(new Label { Text = "Total Copies", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx + 220, 308) });
                nudCopies = new NumericUpDown { Bounds = new Rectangle(fx + 220, 326, 100, 28), Font = AppFonts.Body, Minimum = 1, Maximum = 100, Value = copies };
                this.Controls.Add(nudCopies);
            }
            else if (isNew && (Session.Role == "Librarian" || Session.Role == "Assistant"))
            {
                this.Controls.Add(new Label { Text = "Total Copies", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 308) });
                nudCopies = new NumericUpDown { Bounds = new Rectangle(fx, 326, 100, 28), Font = AppFonts.Body, Minimum = 1, Maximum = 100, Value = copies };
                this.Controls.Add(nudCopies);
            }
            else if (!isNew)
            {
                this.Controls.Add(new Label { Text = "Status", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx, 308) });
                this.Controls.Add(new Label { Text = book.GetAvailabilityLabel(), Font = AppFonts.Badge, ForeColor = Color.White, BackColor = avail ? AppColors.Available : AppColors.Borrowed, AutoSize = true, Location = new Point(fx, 326), Padding = new Padding(8, 4, 8, 4) });
                this.Controls.Add(new Label { Text = $"Copies: {book.AvailableCopies} available of {book.TotalCopies} total", Font = AppFonts.Small, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(fx + 100, 330) });
            }

            int btnY = 504;

            if (Session.Role == "Student" && !isEdit && avail && book != null && book.Id > 0)
            {
                var btnBorrow = MakeButton("Request to Borrow", new Rectangle(24, btnY, 200, 40), AppColors.Gold);
                btnBorrow.Click += (s, e) =>
                {
                    try
                    {
                        BorrowRecord.SubmitRequest(Session.UserId, book.Id, "Regular");
                        MessageBox.Show($"Borrow request for \"{book.Title}\" submitted.", "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                this.Controls.Add(btnBorrow);
            }

            if (Session.Role == "Teacher" && !isEdit && avail && book != null && book.Id > 0)
            {
                var typePanel = new Panel { Bounds = new Rectangle(24, btnY - 68, 540, 58), BackColor = AppColors.PageBg };
                typePanel.Paint += (s2, e2) => ControlPaint.DrawBorder(e2.Graphics, typePanel.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);
                typePanel.Controls.Add(new Label { Text = "Borrow Type:", Font = AppFonts.Badge, ForeColor = AppColors.GrayText, AutoSize = true, Location = new Point(10, 8) });

                var rbRegular = new RadioButton { Text = "Regular  (1 week)", Checked = true, Font = AppFonts.Body, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(10, 30) };
                var rbSemester = new RadioButton { Text = "Semester  (5 months)", Font = AppFonts.Body, ForeColor = AppColors.DarkText, AutoSize = true, Location = new Point(200, 30) };
                typePanel.Controls.AddRange(new Control[] { rbRegular, rbSemester });
                this.Controls.Add(typePanel);

                var btnBorrow = MakeButton("Request to Borrow", new Rectangle(24, btnY, 200, 40), AppColors.Gold);
                btnBorrow.Click += (s, e) =>
                {
                    try
                    {
                        string borrowType = rbSemester.Checked ? "Semester" : "Regular";
                        string dueInfo = rbSemester.Checked ? "5 months" : "1 week";
                        BorrowRecord.SubmitRequest(Session.UserId, book.Id, borrowType);
                        MessageBox.Show($"Borrow request for \"{book.Title}\" submitted ({dueInfo} loan).", "Request Sent", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };
                this.Controls.Add(btnBorrow);
            }

            if ((Session.Role == "Librarian" || Session.Role == "Assistant"))
            {
                var btnSave = MakeButton(isNew ? "Add Book" : "Save Changes", new Rectangle(24, btnY, 150, 40), AppColors.Available);
                btnSave.Click += (s, e) => SaveBook(isNew);
                this.Controls.Add(btnSave);

                if (!isNew && book != null && book.Id > 0)
                {
                    var btnDelete = MakeButton("Delete", new Rectangle(186, btnY, 100, 40), AppColors.Borrowed);
                    btnDelete.Click += (s, e) =>
                    {
                        if (MessageBox.Show($"Delete \"{book.Title}\"?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            try { Book.Delete(book.Id); this.Close(); }
                            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
                        }
                    };
                    this.Controls.Add(btnDelete);
                }
            }

            var btnClose = MakeButton("Close", new Rectangle(496, btnY, 80, 40), AppColors.PageBg);
            btnClose.ForeColor = AppColors.DarkText;
            btnClose.FlatAppearance.BorderColor = AppColors.Border;
            btnClose.Click += (s, e) => this.Close();
            this.Controls.Add(btnClose);
        }

        private void SaveBook(bool isNew)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text)) { MessageBox.Show("Title is required."); return; }
            if (string.IsNullOrWhiteSpace(txtAuthor.Text)) { MessageBox.Show("Author is required."); return; }

            int catId = 1;
            try
            {
                string selectedCat = cboCat?.SelectedItem?.ToString() ?? "";
                var cats = Category.GetAll();
                foreach (var c in cats)
                    if (c.Name == selectedCat) { catId = c.Id; break; }
            }
            catch { }

            int newTotal = (int)(nudCopies?.Value ?? 1);
            int borrowedCopies = isNew ? 0 : BorrowRecord.GetActiveBorrowCount(book?.Id ?? 0);
            int newAvailable = Math.Max(0, newTotal - borrowedCopies);

            if (!isNew && newTotal < borrowedCopies)
            {
                MessageBox.Show(
                    $"Cannot set total copies to {newTotal}. There are currently {borrowedCopies} cop{(borrowedCopies == 1 ? "y" : "ies")} out on loan.",
                    "Invalid Copy Count", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var b = new Book
            {
                Id = isNew ? 0 : (book?.Id ?? 0),
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                CategoryId = catId,
                ISBN = txtISBN?.Text.Trim() ?? "",
                YearPublished = txtYear?.Text.Trim() ?? "",
                Publisher = txtPublisher?.Text.Trim() ?? "",
                TotalCopies = newTotal,
                AvailableCopies = newAvailable,
                CoverImagePath = book?.CoverImagePath ?? ""
            };

            try
            {
                Book.Save(b);
                MessageBox.Show(isNew ? "Book added." : "Book updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving book: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Button MakeButton(string text, Rectangle bounds, Color backColor)
        {
            var btn = new Button { Text = text, Bounds = bounds, Font = AppFonts.Body, BackColor = backColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}