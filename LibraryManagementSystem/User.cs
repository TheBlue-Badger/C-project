namespace LibraryManagementSystem
{
    public abstract class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        private string password;

        public string Password
        {
            get => password;
            set => password = value;
        }

        public User(int id, string name, string password)
        {
            Id = id; Name = name; Password = password;
        }

        public abstract string GetRole();
    }
}
