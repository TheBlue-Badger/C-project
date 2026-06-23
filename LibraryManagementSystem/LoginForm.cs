using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtUserId.Text.Trim(), out int id))
                {
                    MessageBox.Show("User ID must be a number.", "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var user = Program.Library.Authenticate(id, txtPassword.Text);
                if (user == null) { MessageBox.Show("Invalid ID or password."); return; }

                if (user is Librarian lib)
                {
                    var lf = new LibrarianForm(lib);
                    lf.Show();
                    this.Hide();
                }
                else if (user is Member mem)
                {
                    var mf = new MemberForm(mem);
                    mf.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var rf = new RegisterForm();
            rf.ShowDialog();
        }
    }
}
