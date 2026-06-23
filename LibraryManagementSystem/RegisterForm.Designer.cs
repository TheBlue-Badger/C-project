using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class RegisterForm
    {
        private IContainer components = null;
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtPass;
        private Button btnRegister;
        private ComboBox comboRole;
        private Label lblId, lblName, lblPass, lblRole;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            txtId = new TextBox(); txtName = new TextBox(); txtPass = new TextBox();
            btnRegister = new Button(); comboRole = new ComboBox();
            lblId = new Label(); lblName = new Label(); lblPass = new Label(); lblRole = new Label();

            this.ClientSize = new Size(380, 260);
            this.Text = "Register User";
            this.StartPosition = FormStartPosition.CenterParent;

            lblId.Text = "ID:"; lblId.Location = new Point(30, 30); lblId.AutoSize = true;
            txtId.Location = new Point(120, 26); txtId.Size = new Size(200, 23);

            lblName.Text = "Name:"; lblName.Location = new Point(30, 70); lblName.AutoSize = true;
            txtName.Location = new Point(120, 66); txtName.Size = new Size(200, 23);

            lblPass.Text = "Password:"; lblPass.Location = new Point(30, 110); lblPass.AutoSize = true;
            txtPass.Location = new Point(120, 106); txtPass.Size = new Size(200, 23);
            txtPass.UseSystemPasswordChar = true;

            lblRole.Text = "Role:"; lblRole.Location = new Point(30,150); lblRole.AutoSize = true;
            comboRole.Location = new Point(120,146); comboRole.Size = new Size(200,23);
            comboRole.Items.AddRange(new string[] { "Member", "Librarian" });

            btnRegister.Text = "Register"; btnRegister.Location = new Point(120, 190); btnRegister.Size = new Size(100,30);
            btnRegister.Click += new EventHandler(this.btnRegister_Click);

            this.Controls.Add(lblId); this.Controls.Add(txtId);
            this.Controls.Add(lblName); this.Controls.Add(txtName);
            this.Controls.Add(lblPass); this.Controls.Add(txtPass);
            this.Controls.Add(lblRole); this.Controls.Add(comboRole);
            this.Controls.Add(btnRegister);
        }
    }
}
