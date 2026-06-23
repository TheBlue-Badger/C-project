using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem
{
    public class Library
    {
        public List<Book> Books { get; } = new();
        public List<Member> Members { get; } = new();
        public List<Librarian> Librarians { get; } = new();

        public void AddBook(Book b) => Books.Add(b);
        public void AddMember(Member m) => Members.Add(m);
        public void AddLibrarian(Librarian l) => Librarians.Add(l);

        public IEnumerable<Book> SearchBooks(string q) =>
            Books.Where(b => b.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                             b.Author.Contains(q, StringComparison.OrdinalIgnoreCase));

        public void BorrowBook(int bookId, Member member)
        {
            var book = Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) throw new ArgumentException("Book not found.");
            if (!book.IsAvailable) throw new BookNotAvailableException($"'{book.Title}' is not available.");
            book.IsAvailable = false;
            member.BorrowedBooks.Add(book);
        }

        public void ReturnBook(int bookId, Member member)
        {
            var book = member.BorrowedBooks.FirstOrDefault(b => b.Id == bookId);
            if (book == null) throw new ArgumentException("This member hasn't borrowed that book.");
            book.IsAvailable = true;
            member.BorrowedBooks.Remove(book);
        }

        public User? Authenticate(int id, string password)
        {
            var lib = Librarians.FirstOrDefault(l => l.Id == id && l.Password == password);
            if (lib != null) return lib;
            var mem = Members.FirstOrDefault(m => m.Id == id && m.Password == password);
            return mem;
        }
    }
}
