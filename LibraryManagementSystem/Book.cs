using System.Text;

namespace LibraryManagementSystem
{
    public class Book
    {
        public int Id { get; }
        public string Title { get; }
        public string Author { get; }
        public bool IsAvailable { get; internal set; }

        public Book(int id, string title, string author)
        {
            Id = id;
            Title = title;
            Author = author;
            IsAvailable = true;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            sb.Append($"ID: {Id} | {Title} by {Author} | ");
            sb.Append(IsAvailable ? "Available" : "Not Available");
            return sb.ToString();
        }
    }
}
