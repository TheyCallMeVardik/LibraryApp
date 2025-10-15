using LibraryApp.Services;
using LibraryApp.UI;

namespace LibraryApp
{
    internal class Program
    {
        static void Main()
        {
            var library = new Library();
            Menu.Show(library);
        }
    }
}
