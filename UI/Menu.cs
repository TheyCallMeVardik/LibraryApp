using LibraryApp.Services;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public static class Menu
    {
        public static void Show(Library library)
        {
            while (true)
            {
                Console.WriteLine("\n=== Библиотека ===");
                Console.WriteLine("1. Показать все книги");
                Console.WriteLine("2. Добавить книгу");
                Console.WriteLine("3. Удалить книгу");
                Console.WriteLine("4. Найти книгу по названию");
                Console.WriteLine("5. Выдать книгу");
                Console.WriteLine("6. Вернуть книгу");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                var choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ListAllBooks(library); break;
                    case "2": AddBook(library); break;
                    case "3": RemoveBook(library); break;
                    case "4": FindBook(library); break;
                    case "5": BorrowBook(library); break;
                    case "6": ReturnBook(library); break;
                    case "0": return;
                    default: Console.WriteLine("Некорректный выбор."); break;
                }
            }
        }

        private static void ListAllBooks(Library library)
        {
            var books = library.GetAllBooks();
            if (books.Count == 0)
                Console.WriteLine("Библиотека пуста.");
            else
                books.ForEach(b => Console.WriteLine(b));
        }

        private static void AddBook(Library library)
        {
            try
            {
                Console.Write("Введите ID: ");
                int id = int.Parse(Console.ReadLine() ?? "0");
                Console.Write("Введите название: ");
                string title = Console.ReadLine() ?? "";
                Console.Write("Введите автора: ");
                string author = Console.ReadLine() ?? "";
                Console.Write("Введите год: ");
                int year = int.Parse(Console.ReadLine() ?? "0");

                library.AddBook(new Book(id, title, author, year));
                Console.WriteLine("Книга добавлена.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        private static void RemoveBook(Library library)
        {
            Console.Write("Введите ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    library.RemoveBook(id);
                    Console.WriteLine("Книга удалена.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private static void FindBook(Library library)
        {
            Console.Write("Введите часть названия: ");
            string query = Console.ReadLine() ?? "";
            var results = library.FindByTitle(query);

            if (results.Count == 0)
                Console.WriteLine("Ничего не найдено.");
            else
                results.ForEach(b => Console.WriteLine(b));
        }

        private static void BorrowBook(Library library)
        {
            Console.Write("Введите ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    library.BorrowBook(id);
                    Console.WriteLine("Книга выдана.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private static void ReturnBook(Library library)
        {
            Console.Write("Введите ID: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    library.ReturnBook(id);
                    Console.WriteLine("Книга возвращена.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}
