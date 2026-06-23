using System;
using System.Text;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class MemberForm : Form
    {
        private Member current;
        public MemberForm(Member member)
        {
            current = member;
            InitializeComponent();
            lblWelcome.Text = $"Welcome, {current.Name} (ID:{current.Id})";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var q = txtSearch.Text.Trim();
            var sb = new StringBuilder();
            foreach (var b in Program.Library.SearchBooks(q)) sb.AppendLine(b.ToString());
            txtOutput.Text = sb.ToString();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtBookId.Text.Trim(), out int id)) { MessageBox.Show("Enter numeric Book ID"); return; }
                Program.Library.BorrowBook(id, current);
                MessageBox.Show("Borrowed successfully");
                RefreshBorrowed();
            }
            catch (BookNotAvailableException ex) { MessageBox.Show(ex.Message); }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtBookId.Text.Trim(), out int id)) { MessageBox.Show("Enter numeric Book ID"); return; }
                Program.Library.ReturnBook(id, current);
                MessageBox.Show("Returned successfully");
                RefreshBorrowed();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void RefreshBorrowed()
        {
            var sb = new StringBuilder();
            foreach (var b in current.BorrowedBooks) sb.AppendLine(b.ToString());
            txtBorrowed.Text = sb.ToString();
        }
    }
}
