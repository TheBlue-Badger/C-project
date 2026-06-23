using System;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    static class Program
    {
        public static Library Library = new Library();

        [STAThread]
        static void Main()
        {
            // Add a default librarian for first login: ID=1, password=admin
            Library.AddLibrarian(new Librarian(1, "admin", "admin"));

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
