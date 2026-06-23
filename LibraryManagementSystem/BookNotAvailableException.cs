using System;

namespace LibraryManagementSystem
{
    public class BookNotAvailableException : Exception
    {
        public BookNotAvailableException() { }
        public BookNotAvailableException(string message) : base(message) { }
    }
}
