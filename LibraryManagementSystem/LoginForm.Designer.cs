using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class LoginForm
    {
        private IContainer components = null;
        private TextBox txtUserId;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label label1;
        private Label label2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            this.txtUserId = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.btnRegister = new Button();
            this.label1 = new Label();
            this.label2 = new Label();
            //
            // LoginForm
            //
            this.ClientSize = new Size(420, 220);
            this.Text = "Library Management - Login";
            this.StartPosition = FormStartPosition.CenterScreen;
            //
            // label1
            //
            this.label1.Text = "User ID:";
            this.label1.Location = new Point(40, 40);
            this.label1.AutoSize = true;
            //
            // txtUserId
            //
            this.txtUserId.Location = new Point(120, 36);
            this.txtUserId.Size = new Size(220, 23);
            //
            // label2
            //
            this.label2.Text = "Password:";
            this.label2.Location = new Point(40, 80);
            this.label2.AutoSize = true;
            //
            // txtPassword
            //
            this.txtPassword.Location = new Point(120, 76);
            this.txtPassword.Size = new Size(220, 23);
            this.txtPassword.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            this.btnLogin.Text = "Login";
            this.btnLogin.Location = new Point(120, 120);
            this.btnLogin.Size = new Size(100, 30);
            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            //
            // btnRegister
            //
            this.btnRegister.Text = "Register";
            this.btnRegister.Location = new Point(240, 120);
            this.btnRegister.Size = new Size(100, 30);
            this.btnRegister.Click += new EventHandler(this.btnRegister_Click);
            //
            // Add controls
            //
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtUserId);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.btnRegister);
        }
    }
}
