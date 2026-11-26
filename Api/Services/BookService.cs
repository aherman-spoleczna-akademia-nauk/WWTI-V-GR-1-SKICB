using Api.Models;

namespace Api.Services;

public class BookService
{
    private List<Book> _books = new List<Book>();

    public BookService()
    {
        _books.Add(new Book
        {
            Title = "Ogniem i Mieczem",
            Authors = new List<string> { "Henryk Sienkiewicz" },
            ReleaseYear = 1919,
        });
    }

    public List<Book> GetBooks(string? title)
    {
        if (string.IsNullOrWhiteSpace(title))
            return _books;
        else
            return _books.Where(b => b.Title.ToLower().StartsWith(title.ToLower())).ToList();
    }

    public ApiResult AddNewBook(CreateBookCommand command)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(command.Title))
            errors.Add("Brak tytułu książki");

        if (command.ReleaseYear <= 1000)
            errors.Add("Nieprawidłowy rok wydania");

        if (command.Authors.Count == 0)
            errors.Add("Brak autora książki");
        else
        {
            foreach (var author in command.Authors)
            {
                if (string.IsNullOrWhiteSpace(author))
                {
                    errors.Add("Brak autora książki");
                    break;
                }
                    
            }
        }

        if (errors.Any())
            return new ApiResult { Success = false, Error = string.Join(", ", errors) };

        var book = new Book
        {
            Title = command.Title!,
            Authors = command.Authors,
            ReleaseYear = command.ReleaseYear
        };

        _books.Add(book);

        return new ApiResult { Success = true, Data = $"Dodano książkę: Id: {book.BookId.ToString()}" };

    }
}
