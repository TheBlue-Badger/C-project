using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    partial class AddBookForm
    {
        private IContainer components = null;
        private TextBox txtId, txtTitle, txtAuthor;
        private Button btnAdd;
        private Label lbl1, lbl2, lbl3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            txtId = new TextBox(); txtTitle = new TextBox(); txtAuthor = new TextBox();
            btnAdd = new Button(); lbl1 = new Label(); lbl2 = new Label(); lbl3 = new Label();

            this.ClientSize = new Size(380, 220);
            this.Text = "Add Book";
            this.StartPosition = FormStartPosition.CenterParent;

            lbl1.Text = "ID:"; lbl1.Location = new Point(20, 20); lbl1.AutoSize = true;
            txtId.Location = new Point(120, 16); txtId.Size = new Size(230, 23);

            lbl2.Text = "Title:"; lbl2.Location = new Point(20, 60); lbl2.AutoSize = true;
            txtTitle.Location = new Point(120, 56); txtTitle.Size = new Size(230, 23);

            lbl3.Text = "Author:"; lbl3.Location = new Point(20, 100); lbl3.AutoSize = true;
            txtAuthor.Location = new Point(120, 96); txtAuthor.Size = new Size(230, 23);

            btnAdd.Text = "Add"; btnAdd.Location = new Point(120, 140); btnAdd.Size = new Size(100,30);
            btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.Controls.Add(lbl1); this.Controls.Add(txtId);
            this.Controls.Add(lbl2); this.Controls.Add(txtTitle);
            this.Controls.Add(lbl3); this.Controls.Add(txtAuthor);
            this.Controls.Add(btnAdd);
        }
    }
}
