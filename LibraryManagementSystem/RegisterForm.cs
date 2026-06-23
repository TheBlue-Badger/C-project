using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            comboRole.SelectedIndex = 0; // default Member
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtId.Text.Trim(), out int id))
                {
                    MessageBox.Show("ID must be a number.");
                    return;
                }
                var name = txtName.Text.Trim();
                var pass = txtPass.Text;

                if (comboRole.SelectedItem.ToString() == "Member")
                {
                    var m = new Member(id, name, pass);
                    Program.Library.AddMember(m);
                    MessageBox.Show("Member registered.");
                }
                else
                {
                    var l = new Librarian(id, name, pass);
                    Program.Library.AddLibrarian(l);
                    MessageBox.Show("Librarian registered.");
                }
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }
    }
}
