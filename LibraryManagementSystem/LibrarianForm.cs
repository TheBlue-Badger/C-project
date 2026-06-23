using System;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class LibrarianForm : Form
    {
        private Librarian current;
        public LibrarianForm(Librarian librarian)
        {
            current = librarian;
            InitializeComponent();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            var af = new AddBookForm();
            af.ShowDialog();
        }

        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            foreach (var b in Program.Library.Books) sb.AppendLine(b.ToString());
            txtOutput.Text = sb.ToString();
        }

        private void btnViewMembers_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            foreach (var m in Program.Library.Members)
            {
                sb.AppendLine($"Member: {m.Name} (ID:{m.Id}) Joined: {m.JoinDate.ToShortDateString()}");
                sb.AppendLine("Borrowed:");
                foreach (var bk in m.BorrowedBooks) sb.AppendLine($" - {bk.Title} (ID:{bk.Id})");
                sb.AppendLine();
            }
            txtOutput.Text = sb.ToString();
        }
    }
}
