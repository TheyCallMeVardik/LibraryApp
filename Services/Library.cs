using LibraryApp.Models;

namespace LibraryApp.Services
{
    public class Library
    {
        private readonly Dictionary<int, Book> _books = new();

        public void AddBook(Book book)
        {
            if (_books.ContainsKey(book.Id))
                throw new ArgumentException($"Книга с ID {book.Id} уже существует.");
            _books[book.Id] = book;
        }

        public void RemoveBook(int id)
        {
            if (!_books.Remove(id))
                throw new KeyNotFoundException($"Книга с ID {id} не найдена.");
        }

        public List<Book> GetAllBooks()
        {
            return _books.Values
                         .OrderBy(b => b.Title)
                         .ToList();
        }

        public List<Book> FindByTitle(string title)
        {
            return _books.Values
                         .Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase))
                         .OrderBy(b => b.Title)
                         .ToList();
        }

        public void BorrowBook(int id)
        {
            if (!_books.TryGetValue(id, out var book))
                throw new KeyNotFoundException($"Книга с ID {id} не найдена.");

            book.Borrow();
        }

        public void ReturnBook(int id)
        {
            if (!_books.TryGetValue(id, out var book))
                throw new KeyNotFoundException($"Книга с ID {id} не найдена.");

            book.Return();
        }
    }
}
