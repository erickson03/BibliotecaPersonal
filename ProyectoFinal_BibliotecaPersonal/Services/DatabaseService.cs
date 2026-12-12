
using ProyectoFinal_BibliotecaPersonal.Models;
using SQLite;

namespace ProyectoFinal_BibliotecaPersonal.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _database;
    private readonly Task _initializationTask;

    // Notifica cuando cambia el contenido de la biblioteca.
    public event EventHandler? BooksChanged;

    public DatabaseService()
    {
        string databasePath = Path.Combine(
            FileSystem.AppDataDirectory,
            "BibliotecaPersonal.db3");

        _database = new SQLiteAsyncConnection(databasePath);
        _initializationTask = InitializeDatabaseAsync(databasePath);
    }

    private async Task InitializeDatabaseAsync(string databasePath)
    {
        // Si todavía no existe una base de datos local,
        // copiar la base de datos inicial incluida en la aplicación.
        if (!File.Exists(databasePath))
        {
            using Stream source =
                await FileSystem.OpenAppPackageFileAsync(
                    "BibliotecaPersonal.db3");

            using FileStream destination = File.Create(databasePath);

            await source.CopyToAsync(destination);
        }

        // Garantizar que la tabla exista.
        await _database.CreateTableAsync<Book>();
    }

    private Task EnsureInitializedAsync()
    {
        return _initializationTask;
    }

    private void NotifyBooksChanged()
    {
        BooksChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task<int> SaveBookAsync(Book book)
    {
        await EnsureInitializedAsync();

        int result;

        if (book.Id == 0)
        {
            if (book.DateAdded == default)
                book.DateAdded = DateTime.Now;

            result = await _database.InsertAsync(book);
        }
        else
        {
            result = await _database.UpdateAsync(book);
        }

        if (result > 0)
            NotifyBooksChanged();

        return result;
    }

    public async Task<List<Book>> GetBooksAsync()
    {
        await EnsureInitializedAsync();

        return await _database.Table<Book>()
            .OrderByDescending(book => book.DateAdded)
            .ToListAsync();
    }

    public async Task<List<Book>> GetBooksByGenreAsync(string genre)
    {
        await EnsureInitializedAsync();

        if (string.IsNullOrWhiteSpace(genre) ||
            genre.Equals("Todos", StringComparison.OrdinalIgnoreCase))
        {
            return await GetBooksAsync();
        }

        return await _database.Table<Book>()
            .Where(book => book.Genre == genre)
            .OrderByDescending(book => book.DateAdded)
            .ToListAsync();
    }

    public async Task<List<Book>> GetReadBooksAsync()
    {
        await EnsureInitializedAsync();

        return await _database.Table<Book>()
            .Where(book => book.IsRead)
            .OrderByDescending(book => book.DateAdded)
            .ToListAsync();
    }

    public async Task<List<Book>> GetUnreadBooksAsync()
    {
        await EnsureInitializedAsync();

        return await _database.Table<Book>()
            .Where(book => !book.IsRead)
            .OrderByDescending(book => book.DateAdded)
            .ToListAsync();
    }

    public async Task<int> DeleteBookAsync(Book book)
    {
        await EnsureInitializedAsync();

        int result = await _database.DeleteAsync(book);

        if (result > 0)
            NotifyBooksChanged();

        return result;
    }

    public async Task<int> UpdateReadStatusAsync(int bookId, bool isRead)
    {
        await EnsureInitializedAsync();

        Book? book = await _database.FindAsync<Book>(bookId);

        if (book == null)
            return 0;

        book.IsRead = isRead;

        int result = await _database.UpdateAsync(book);

        if (result > 0)
            NotifyBooksChanged();

        return result;
    }

    public async Task<LibraryStatistics> GetStatisticsAsync()
    {
        await EnsureInitializedAsync();

        List<Book> books = await GetBooksAsync();

        return new LibraryStatistics
        {
            TotalBooks = books.Count,
            ReadBooks = books.Count(book => book.IsRead),
            UnreadBooks = books.Count(book => !book.IsRead),
            TotalPages = books.Sum(book => book.Pages),

            GenreStatistics = books
                .GroupBy(book =>
                    string.IsNullOrWhiteSpace(book.Genre)
                        ? "Sin género"
                        : book.Genre)
                .Select(group => new GenreStatistic
                {
                    Genre = group.Key,
                    BookCount = group.Count()
                })
                .OrderByDescending(statistic => statistic.BookCount)
                .ToList()
        };
    }
}
