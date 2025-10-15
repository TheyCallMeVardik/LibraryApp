namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; }
        public string Title { get; }
        public string Author { get; }
        public int Year { get; }
        public bool IsAvailable { get; private set; }

        public Book(int id, string title, string author, int year)
        {
            Id = id;
            Title = title;
            Author = author;
            Year = year;
            IsAvailable = true;
        }

        public void Borrow()
        {
            if (!IsAvailable)
                throw new InvalidOperationException($"Книга \"{Title}\" уже выдана.");
            IsAvailable = false;
        }

        public void Return()
        {
            if (IsAvailable)
                throw new InvalidOperationException($"Книга \"{Title}\" уже находится в библиотеке.");
            IsAvailable = true;
        }

        public override string ToString()
        {
            string status = IsAvailable ? "доступна" : "выдана";
            return $"[{Id}] {Title} — {Author}, {Year} ({status})";
        }
    }
}
