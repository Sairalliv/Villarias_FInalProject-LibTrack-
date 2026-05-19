namespace LibTrack
{
    partial class BookCatalogForm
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
            this.panelToolbar = new System.Windows.Forms.Panel();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.txtSearch    = new System.Windows.Forms.TextBox();
            this.btnSearch    = new System.Windows.Forms.Button();
            this.cboCategory  = new System.Windows.Forms.ComboBox();
            this.btnAddBook   = new System.Windows.Forms.Button();
            this.flowPanel    = new System.Windows.Forms.FlowLayoutPanel();
            this.panelToolbar.SuspendLayout();
            this.SuspendLayout();

            // ── panelToolbar ──────────────────────────────────────
            this.panelToolbar.BackColor = System.Drawing.Color.White;
            this.panelToolbar.Controls.Add(this.btnAddBook);
            this.panelToolbar.Controls.Add(this.cboCategory);
            this.panelToolbar.Controls.Add(this.btnSearch);
            this.panelToolbar.Controls.Add(this.txtSearch);
            this.panelToolbar.Controls.Add(this.lblTitle);
            this.panelToolbar.Dock     = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Location = new System.Drawing.Point(0, 0);
            this.panelToolbar.Name     = "panelToolbar";
            this.panelToolbar.Size     = new System.Drawing.Size(920, 56);
            this.panelToolbar.TabIndex = 0;

            // ── lblTitle ──────────────────────────────────────────
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(107, 0, 0);
            this.lblTitle.Location  = new System.Drawing.Point(16, 15);
            this.lblTitle.Name      = "lblTitle";
            this.lblTitle.Size      = new System.Drawing.Size(110, 25);
            this.lblTitle.TabIndex  = 0;
            this.lblTitle.Text      = "Book Catalog";

            // ── txtSearch ─────────────────────────────────────────
            this.txtSearch.BackColor   = System.Drawing.Color.FromArgb(250, 247, 242);
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Font        = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location    = new System.Drawing.Point(175, 15);
            this.txtSearch.Name        = "txtSearch";
            this.txtSearch.Size        = new System.Drawing.Size(220, 28);
            this.txtSearch.TabIndex    = 0;
            this.txtSearch.Text        = "Search by title or author...";

            // ── btnSearch ─────────────────────────────────────────
            this.btnSearch.BackColor             = System.Drawing.Color.FromArgb(201, 162, 39);
            this.btnSearch.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font                  = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnSearch.ForeColor             = System.Drawing.Color.White;
            this.btnSearch.Location              = new System.Drawing.Point(400, 15);
            this.btnSearch.Name                  = "btnSearch";
            this.btnSearch.Size                  = new System.Drawing.Size(70, 28);
            this.btnSearch.TabIndex              = 1;
            this.btnSearch.Text                  = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Cursor                = System.Windows.Forms.Cursors.Hand;

            // ── cboCategory ───────────────────────────────────────
            this.cboCategory.BackColor            = System.Drawing.Color.FromArgb(250, 247, 242);
            this.cboCategory.DropDownStyle        = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCategory.Font                 = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboCategory.FlatStyle            = System.Windows.Forms.FlatStyle.Flat;
            this.cboCategory.Location             = new System.Drawing.Point(480, 15);
            this.cboCategory.Name                 = "cboCategory";
            this.cboCategory.Size                 = new System.Drawing.Size(160, 28);
            this.cboCategory.TabIndex             = 2;

            // ── btnAddBook (hidden by default, shown for Librarian) 
            this.btnAddBook.BackColor             = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnAddBook.FlatStyle             = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBook.Font                  = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnAddBook.ForeColor             = System.Drawing.Color.White;
            this.btnAddBook.Location              = new System.Drawing.Point(800, 13);
            this.btnAddBook.Name                  = "btnAddBook";
            this.btnAddBook.Size                  = new System.Drawing.Size(104, 30);
            this.btnAddBook.TabIndex              = 3;
            this.btnAddBook.Text                  = "+ Add Book";
            this.btnAddBook.UseVisualStyleBackColor = false;
            this.btnAddBook.Visible               = false;
            this.btnAddBook.Cursor                = System.Windows.Forms.Cursors.Hand;

            // ── flowPanel ─────────────────────────────────────────
            this.flowPanel.AutoScroll    = true;
            this.flowPanel.BackColor     = System.Drawing.Color.FromArgb(250, 247, 242);
            this.flowPanel.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowPanel.Dock          = System.Windows.Forms.DockStyle.Fill;
            this.flowPanel.Name          = "flowPanel";
            this.flowPanel.Padding       = new System.Windows.Forms.Padding(10);
            this.flowPanel.TabIndex      = 1;
            this.flowPanel.WrapContents  = true;

            // ── BookCatalogForm ───────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(250, 247, 242);
            this.ClientSize          = new System.Drawing.Size(920, 640);
            this.Controls.Add(this.flowPanel);
            this.Controls.Add(this.panelToolbar);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.None;
            this.Name                = "BookCatalogForm";
            this.Text                = "Book Catalog";
            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel           panelToolbar;
        private System.Windows.Forms.Label           lblTitle;
        private System.Windows.Forms.TextBox         txtSearch;
        private System.Windows.Forms.Button          btnSearch;
        private System.Windows.Forms.ComboBox        cboCategory;
        private System.Windows.Forms.Button          btnAddBook;
        private System.Windows.Forms.FlowLayoutPanel flowPanel;
    }
}
