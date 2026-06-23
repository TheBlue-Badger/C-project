namespace LibraryManagementSystem
{
    public class Librarian : User
    {
        public Librarian(int id, string name, string password) : base(id, name, password) { }
        public override string GetRole() => "Librarian";
    }
}
