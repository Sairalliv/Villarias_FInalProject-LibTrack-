using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LibTrack
{
    public partial class BookCatalogForm : Form
    {
        private readonly Color[] coverColors =
        {
            Color.FromArgb(52,  73,  94),  Color.FromArgb(142, 68,  173),
            Color.FromArgb(22,  160, 133), Color.FromArgb(41,  128, 185),
            Color.FromArgb(39,  174, 96),  Color.FromArgb(211, 84,  0),
            Color.FromArgb(192, 57,  43),  Color.FromArgb(26,  188, 156),
            Color.FromArgb(243, 156, 18),  Color.FromArgb(44,  62,  80),
            Color.FromArgb(127, 140, 141), Color.FromArgb(155, 89,  182),
            Color.FromArgb(52,  152, 219), Color.FromArgb(22,  160, 133),
            Color.FromArgb(231, 76,  60),  Color.FromArgb(149, 165, 166),
            Color.FromArgb(52,  73,  94),  Color.FromArgb(243, 156, 18),
        };

        public BookCatalogForm()
        {
            InitializeComponent();

            if (Session.Role == "Librarian" || Session.Role == "Assistant")
            {
                btnAddBook.Visible = true;
                btnAddBook.Click  += (s, e) =>
                {
                    var dlg = new BookDetailForm((Book)null, isEdit: true);
                    dlg.ShowDialog();
                    LoadBooks();
                };
            }

            cboCategory.Items.Add("All Categories");
            try
            {
                var categories = Category.GetAll();
                foreach (var cat in categories)
                    cboCategory.Items.Add(cat.Name);
            }
            catch
            {
                foreach (var name in new[] { "Programming", "Computer Sci", "Fiction", "History", "Psychology", "Sci-Fi", "Philosophy", "Science", "Mathematics", "Engineering", "Business" })
                    cboCategory.Items.Add(name);
            }
            cboCategory.SelectedIndex = 0;
            cboCategory.SelectedIndexChanged += (s, e) => LoadBooks();

            txtSearch.GotFocus  += (s, e) => { if (txtSearch.Text.StartsWith("Search")) txtSearch.Clear(); };
            txtSearch.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(txtSearch.Text)) txtSearch.Text = "Search by title or author..."; };
            txtSearch.TextChanged += (s, e) => LoadBooks();

            LoadBooks();
        }

        private void LoadBooks()
        {
            string search   = txtSearch.Text.StartsWith("Search") ? "" : txtSearch.Text.Trim();
            string category = cboCategory.SelectedItem?.ToString();

            List<Book> books;
            try
            {
                books = Book.GetAll(category, search);
            }
            catch
            {
                books = new List<Book>();
            }

            flowPanel.Controls.Clear();
            for (int i = 0; i < books.Count; i++)
                flowPanel.Controls.Add(CreateBookCard(books[i], coverColors[i % coverColors.Length]));
        }

        private Panel CreateBookCard(Book book, Color coverColor)
        {
            bool avail = book.IsAvailable();

            var card = new Panel { Size = new Size(168, 286), Margin = new Padding(10), BackColor = AppColors.White, Cursor = Cursors.Hand };
            card.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, AppColors.Border, ButtonBorderStyle.Solid);

            var cover = new Panel { Bounds = new System.Drawing.Rectangle(0, 0, 168, 130), BackColor = coverColor };
            cover.Controls.Add(new Label { Text = book.CategoryName?.ToUpper() ?? "", Font = new Font("Segoe UI", 7f, FontStyle.Bold), ForeColor = Color.FromArgb(200, 255, 255, 255), AutoSize = true, Location = new System.Drawing.Point(8, 8) });
            var initLbl = new Label { Text = book.Title.Length > 0 ? book.Title[0].ToString() : "?", Font = new Font("Segoe UI", 36f, FontStyle.Bold), ForeColor = Color.FromArgb(60, 255, 255, 255), AutoSize = true };
            initLbl.Location = new System.Drawing.Point((168 - initLbl.PreferredWidth) / 2, 44);
            cover.Controls.Add(initLbl);

            string dt = book.Title.Length  > 22 ? book.Title.Substring(0, 20)  + "..." : book.Title;
            string da = book.Author.Length > 20 ? book.Author.Substring(0, 18) + "..." : book.Author;

            var catTag = new Label { Text = book.CategoryName ?? "", Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), ForeColor = AppColors.DarkMaroon, BackColor = AppColors.LightGold, AutoSize = true, Location = new System.Drawing.Point(9, 138), Padding = new System.Windows.Forms.Padding(4, 2, 4, 2) };
            var badge  = new Label { Text = book.GetAvailabilityLabel(), Font = AppFonts.Badge, ForeColor = Color.White, BackColor = avail ? AppColors.Available : AppColors.Borrowed, AutoSize = true, Location = new System.Drawing.Point(9, 248), Padding = new System.Windows.Forms.Padding(6, 3, 6, 3) };

            card.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                cover, catTag,
                new Label { Text = dt, Font = AppFonts.SubHead, ForeColor = AppColors.DarkText, Size = new Size(150, 38), Location = new System.Drawing.Point(9, 158) },
                new Label { Text = da, Font = AppFonts.Small,   ForeColor = AppColors.GrayText,  AutoSize = true,           Location = new System.Drawing.Point(9, 200) },
                badge
            });

            int bookId = book.Id;
            EventHandler click = (s, e) =>
            {
                var dlg = new BookDetailForm(book);
                dlg.ShowDialog();
                LoadBooks();   
            };
            card.Click    += click;
            cover.Click   += click;
            badge.Click   += click;
            catTag.Click  += click;
            initLbl.Click += click;

            return card;
        }
    }
}
