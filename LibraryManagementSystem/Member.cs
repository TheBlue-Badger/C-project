using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    public class Member : User
    {
        public DateTime JoinDate { get; }
        public List<Book> BorrowedBooks { get; }

        public Member(int id, string name, string password) : base(id, name, password)
        {
            JoinDate = DateTime.Now;
            BorrowedBooks = new List<Book>();
        }

        public override string GetRole() => "Member";
    }
}
