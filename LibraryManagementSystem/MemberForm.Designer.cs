using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class MemberForm
    {
        private IContainer components = null;
        private Label lblWelcome;
        private TextBox txtSearch;
        private Button btnSearch;
        private TextBox txtOutput;
        private Label lblBookId;
        private TextBox txtBookId;
        private Button btnBorrow;
        private Button btnReturn;
        private TextBox txtBorrowed;
        private Label lblBorrowed;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            lblWelcome = new Label();
            txtSearch = new TextBox(); btnSearch = new Button(); txtOutput = new TextBox();
            lblBookId = new Label(); txtBookId = new TextBox(); btnBorrow = new Button(); btnReturn = new Button();
            txtBorrowed = new TextBox(); lblBorrowed = new Label();

            this.ClientSize = new Size(720, 460);
            this.Text = "Member Dashboard";
            this.StartPosition = FormStartPosition.CenterScreen;

            lblWelcome.Location = new Point(20, 12); lblWelcome.Size = new Size(500, 24);

            txtSearch.Location = new Point(20, 50); txtSearch.Size = new Size(420, 23);
            btnSearch.Text = "Search"; btnSearch.Location = new Point(460, 48); btnSearch.Size = new Size(80,24);
            btnSearch.Click += new EventHandler(this.btnSearch_Click);

            txtOutput.Location = new Point(20, 90); txtOutput.Size = new Size(540,240); txtOutput.Multiline = true; txtOutput.ScrollBars = ScrollBars.Vertical; txtOutput.ReadOnly = true;

            lblBookId.Text = "Book ID:"; lblBookId.Location = new Point(20, 350); lblBookId.AutoSize = true;
            txtBookId.Location = new Point(80, 346); txtBookId.Size = new Size(100,23);

            btnBorrow.Text = "Borrow"; btnBorrow.Location = new Point(200,344); btnBorrow.Size = new Size(80,26); btnBorrow.Click += new EventHandler(this.btnBorrow_Click);
            btnReturn.Text = "Return"; btnReturn.Location = new Point(300,344); btnReturn.Size = new Size(80,26); btnReturn.Click += new EventHandler(this.btnReturn_Click);

            lblBorrowed.Text = "My Borrowed Books:"; lblBorrowed.Location = new Point(580, 12); lblBorrowed.AutoSize = true;
            txtBorrowed.Location = new Point(580, 40); txtBorrowed.Size = new Size(120,360); txtBorrowed.Multiline = true; txtBorrowed.ReadOnly = true;

            this.Controls.Add(lblWelcome);
            this.Controls.Add(txtSearch); this.Controls.Add(btnSearch);
            this.Controls.Add(txtOutput);
            this.Controls.Add(lblBookId); this.Controls.Add(txtBookId);
            this.Controls.Add(btnBorrow); this.Controls.Add(btnReturn);
            this.Controls.Add(lblBorrowed); this.Controls.Add(txtBorrowed);
        }
    }
}
