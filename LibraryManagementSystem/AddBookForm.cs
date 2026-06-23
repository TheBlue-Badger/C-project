using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class AddBookForm : Form
    {
        public AddBookForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text.Trim(), out int id)) { MessageBox.Show("ID must be numeric"); return; }
                var title = txtTitle.Text.Trim();
                var author = txtAuthor.Text.Trim();
                Program.Library.AddBook(new Book(id, title, author));
                MessageBox.Show("Book added.");
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }
    }
}
