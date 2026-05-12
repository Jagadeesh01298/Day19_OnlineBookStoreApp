using OnlineBookStoreApp.Models;

namespace OnlineBookStoreApp.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> _books = new List<Book>
        {
            new Book
            {
                Id = 1,
                Title = "C# Basics",
                Author = "John Smith",
                ISBN = "1234567890",
                Price = 499
            },
            new Book
            {
                Id = 2,
                Title = "ASP.NET Core MVC",
                Author = "Mary Johnson",
                ISBN = "9781234567897",
                Price = 799
            },
            new Book
            {
                Id = 3,
                Title = "Razor Pages Guide",
                Author = "David Miller",
                ISBN = "9876543210",
                Price = 599
            }
        };

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public Book? GetBookById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }

        public void AddBook(Book book)
        {
            if (_books.Any())
            {
                book.Id = _books.Max(b => b.Id) + 1;
            }
            else
            {
                book.Id = 1;
            }

            _books.Add(book);
        }

        public void UpdateBook(Book book)
        {
            Book? existingBook = GetBookById(book.Id);

            if (existingBook != null)
            {
                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.ISBN = book.ISBN;
                existingBook.Price = book.Price;
            }
        }

        public void DeleteBook(int id)
        {
            Book? book = GetBookById(id);

            if (book != null)
            {
                _books.Remove(book);
            }
        }
    }
}
