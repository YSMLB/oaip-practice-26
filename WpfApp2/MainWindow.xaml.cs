using System.Data;
using System.IO;
using System.Windows;
using WpfApp2.Models;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        Client client = new Client("client", "client123");
        Employee employee = new Employee("employee", "employee123");
        bool employeeLoggedIn;
        Book? selectedBook;

        public MainWindow()
        {
            InitializeComponent();
            LoadCatalog();
        }

        private bool LoadCatalog()
        {
            try
            {
                FileManager.LoadBooks();
                return true;
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is InvalidDataException)
            {
                MessageBox.Show("Не удалось загрузить книги. " + error.Message);
                return false;
            }
        }

        private void LogIn_Btn_Click(object sender, RoutedEventArgs e)
        {
            var login = LogBlock.Text;
            var password = PassBlock.Password;

            bool clientLoggedIn = client.Auth(login, password);
            employeeLoggedIn = employee.Auth(login, password);
            if ((clientLoggedIn || employeeLoggedIn) && !LoadCatalog()) return;

            if (clientLoggedIn)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                ClientPanel.Visibility = Visibility.Visible;
                ShowClientBooks();
            }
            else if (employeeLoggedIn)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                EmployeePanel.Visibility = Visibility.Visible;
                ShowEmployeeBooks();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void ShowClientBooks()
        {
            ClientBooks.Items.Clear();
            foreach (Book book in BookStorage.Books)
            {
                ClientBooks.Items.Add($"{book.Title} - {book.Author}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            if (LoadCatalog()) ShowClientBooks();
        }

        private void ShowEmployeeBooks()
        {
            var bookTable = new DataTable();
            bookTable.Columns.Add("Название");
            bookTable.Columns.Add("Автор");

            foreach (Book book in BookStorage.Books)
            {
                bookTable.Rows.Add(book.Title, book.Author);
            }

            EmployeeBooks.ItemsSource = bookTable.DefaultView;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (!employeeLoggedIn) return;

            selectedBook = null;
            BookTitle.Clear();
            BookAuthor.Clear();
            EmployeePanel.Visibility = Visibility.Collapsed;
            BookPanel.Visibility = Visibility.Visible;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (!employeeLoggedIn) return;

            if (EmployeeBooks.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Выбери книгу в таблице");
                return;
            }

            int index = row.Row.Table.Rows.IndexOf(row.Row);
            selectedBook = BookStorage.Books[index];
            BookTitle.Text = selectedBook.Title;
            BookAuthor.Text = selectedBook.Author;
            EmployeePanel.Visibility = Visibility.Collapsed;
            BookPanel.Visibility = Visibility.Visible;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (!employeeLoggedIn) return;

            string title = BookTitle.Text.Trim();
            string author = BookAuthor.Text.Trim();
            if (title == "" || author == "")
            {
                MessageBox.Show("Введи название и автора");
                return;
            }

            if (title.Contains(';') || author.Contains(';'))
            {
                MessageBox.Show("Убери точку с запятой. Она разделяет название и автора в файле.");
                return;
            }

            try
            {
                if (selectedBook == null)
                {
                    BookStorage.AddBook(title, author);
                }
                else
                {
                    BookStorage.EditBook(selectedBook, title, author);
                }
            }
            catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
            {
                MessageBox.Show("Не удалось сохранить книгу. " + error.Message);
                return;
            }

            ShowEmployeeBooks();
            CloseBookPanel();
        }

        private void CloseBookPanel()
        {
            selectedBook = null;
            BookPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Visible;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            CloseBookPanel();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            employeeLoggedIn = false;
            ClientPanel.Visibility = Visibility.Collapsed;
            EmployeePanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
            LogBlock.Clear();
            PassBlock.Clear();
        }
    }
}
