
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels;

public partial class LibraryViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;
    private List<Book> _allBooks = new();
    private bool _reloadRequested;

    public ObservableCollection<Book> Books { get; } = new();
    public ObservableCollection<string> Genres { get; } = new();

    public int TotalBooksCount => _allBooks.Count;

    public int VisibleBooksCount => Books.Count;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private string selectedStatus = "Todos";

    [ObservableProperty]
    private string selectedGenre = "Todos";

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public LibraryViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;

        Genres.Add("Todos");

        _databaseService.BooksChanged += OnBooksChanged;
    }

    private void OnBooksChanged(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await LoadBooksAsync();
        });
    }

    partial void OnSearchTextChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedStatusChanged(string value)
    {
        ApplyFilters();
    }

    partial void OnSelectedGenreChanged(string value)
    {
        ApplyFilters();
    }

    [RelayCommand]
    public async Task LoadBooksAsync()
    {
        if (IsBusy)
        {
            _reloadRequested = true;
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            _allBooks = await _databaseService.GetBooksAsync();

            UpdateGenres();
            ApplyFilters();

            OnPropertyChanged(nameof(TotalBooksCount));
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudo cargar la biblioteca: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }

        if (_reloadRequested)
        {
            _reloadRequested = false;
            await LoadBooksAsync();
        }
    }

    private void UpdateGenres()
    {
        string previousGenre = SelectedGenre;

        List<string> availableGenres = _allBooks
            .Select(book =>
                string.IsNullOrWhiteSpace(book.Genre)
                    ? "Sin género"
                    : book.Genre)
            .Distinct()
            .OrderBy(genre => genre)
            .ToList();

        Genres.Clear();
        Genres.Add("Todos");

        foreach (string genre in availableGenres)
        {
            Genres.Add(genre);
        }

        if (string.IsNullOrWhiteSpace(previousGenre) ||
            !Genres.Contains(previousGenre))
        {
            SelectedGenre = "Todos";
        }
    }

    private void ApplyFilters()
    {
        IEnumerable<Book> filtered = _allBooks;

        if (!string.IsNullOrWhiteSpace(SelectedStatus) &&
            SelectedStatus != "Todos")
        {
            if (SelectedStatus == "Leídos")
                filtered = filtered.Where(book => book.IsRead);

            else if (SelectedStatus == "Pendientes")
                filtered = filtered.Where(book => !book.IsRead);
        }

        if (!string.IsNullOrWhiteSpace(SelectedGenre) &&
            SelectedGenre != "Todos")
        {
            filtered = filtered.Where(book =>
            {
                string genre = string.IsNullOrWhiteSpace(book.Genre)
                    ? "Sin género"
                    : book.Genre;

                return genre == SelectedGenre;
            });
        }

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            string search = SearchText.Trim();

            filtered = filtered.Where(book =>
                book.Title.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase) ||
                book.Author.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase));
        }

        List<Book> results = filtered
            .OrderByDescending(book => book.DateAdded)
            .ToList();

        Books.Clear();

        foreach (Book book in results)
        {
            Books.Add(book);
        }

        OnPropertyChanged(nameof(TotalBooksCount));
        OnPropertyChanged(nameof(VisibleBooksCount));
    }

    [RelayCommand]
    private async Task OpenBookAsync(Book? book)
    {
        if (book == null)
            return;

        await Shell.Current.GoToAsync($"bookdetail?bookId={book.Id}");
    }

    [RelayCommand]
    private async Task AddBookAsync()
    {
        await Shell.Current.GoToAsync("addbook");
    }

    [RelayCommand]
    private async Task DeleteBookAsync(Book? book)
    {
        if (book == null)
            return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Eliminar libro",
            $"¿Deseas eliminar \"{book.Title}\" de tu biblioteca?",
            "Eliminar",
            "Cancelar");

        if (!confirm)
            return;

        try
        {
            await _databaseService.DeleteBookAsync(book);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudo eliminar el libro: {ex.Message}";
        }
    }
}
