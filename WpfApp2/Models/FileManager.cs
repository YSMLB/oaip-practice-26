using System.IO;

namespace WpfApp2.Models
{
    internal static class FileManager
    {
        private static readonly string filePath = Path.Combine(AppContext.BaseDirectory, "books.txt");

        public static void SaveBooks(List<Book> books)
        {
            var lines = new List<string>();
            foreach (Book book in books)
            {
                lines.Add(book.Title + ";" + book.Author);
            }

            // Заменяем старый файл только после успешной записи всех строк.
            string tempPath = filePath + ".tmp";
            File.WriteAllLines(tempPath, lines);
            File.Move(tempPath, filePath, true);
        }

        public static void LoadBooks()
        {
            if (!File.Exists(filePath)) return;

            var books = new List<Book>();
            foreach (string line in File.ReadAllLines(filePath))
            {
                string[] parts = line.Split(';');
                if (parts.Length != 2 || parts[0].Trim() == "" || parts[1].Trim() == "")
                {
                    throw new InvalidDataException("Проверь формат books.txt: название;автор");
                }

                books.Add(new Book(parts[0].Trim(), parts[1].Trim()));
            }

            if (books.Count == 0)
            {
                throw new InvalidDataException("Файл books.txt пуст.");
            }

            BookStorage.Books.Clear();
            BookStorage.Books.AddRange(books);
        }
    }
}
