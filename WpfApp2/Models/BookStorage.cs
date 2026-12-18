namespace WpfApp2.Models
{
    internal static class BookStorage
    {
        public static List<Book> Books { get; private set; } = new List<Book>
        {
            new Book("Капитанская дочка", "А. С. Пушкин"),
            new Book("Ревизор", "Н. В. Гоголь"),
            new Book("Отцы и дети", "И. С. Тургенев")
        };

        public static void AddBook(string title, string author)
        {
            var updatedBooks = new List<Book>(Books);
            updatedBooks.Add(new Book(title, author));
            FileManager.SaveBooks(updatedBooks);
            Books = updatedBooks;
        }

        public static void EditBook(Book book, string title, string author)
        {
            var updatedBooks = new List<Book>(Books);
            int index = Books.IndexOf(book);
            updatedBooks[index] = new Book(title, author);
            FileManager.SaveBooks(updatedBooks);
            Books = updatedBooks;
        }
    }
}
