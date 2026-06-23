using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class LibrarianForm
    {
        private IContainer components = null;
        private Button btnAddBook;
        private Button btnViewBooks;
        private Button btnViewMembers;
        private TextBox txtOutput;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            btnAddBook = new Button(); btnViewBooks = new Button(); btnViewMembers = new Button();
            txtOutput = new TextBox();

            this.ClientSize = new Size(700, 420);
            this.Text = "Librarian Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;

            btnAddBook.Text = "Add Book"; btnAddBook.Location = new Point(20, 20); btnAddBook.Size = new Size(120, 30);
            btnAddBook.Click += new EventHandler(this.btnAddBook_Click);

            btnViewBooks.Text = "View All Books"; btnViewBooks.Location = new Point(160,20); btnViewBooks.Size = new Size(120,30);
            btnViewBooks.Click += new EventHandler(this.btnViewBooks_Click);

            btnViewMembers.Text = "View Members"; btnViewMembers.Location = new Point(300,20); btnViewMembers.Size = new Size(120,30);
            btnViewMembers.Click += new EventHandler(this.btnViewMembers_Click);

            txtOutput.Location = new Point(20, 70); txtOutput.Size = new Size(650,320); txtOutput.Multiline = true;
            txtOutput.ScrollBars = ScrollBars.Vertical; txtOutput.ReadOnly = true;

            this.Controls.Add(btnAddBook); this.Controls.Add(btnViewBooks); this.Controls.Add(btnViewMembers);
            this.Controls.Add(txtOutput);
        }
    }
}
