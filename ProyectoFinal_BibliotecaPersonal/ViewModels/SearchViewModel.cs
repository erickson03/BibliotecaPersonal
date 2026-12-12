using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels;

public partial class SearchViewModel : ObservableObject
{
    private readonly GoogleBooksService _googleBooksService;
    private readonly DatabaseService _databaseService;

    public ObservableCollection<GoogleBook> Results { get; } = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private bool hasSearched;

    [ObservableProperty]
    private bool hasSearchError;

    public string EmptyTitle =>
        HasSearchError
            ? "No se pudo completar la búsqueda."
            : HasSearched
                ? "No se encontraron resultados."
                : "Explora el catálogo.";

    public string EmptyMessage =>
        HasSearchError
            ? "Comprueba tu conexión e inténtalo nuevamente."
            : HasSearched
                ? "Intenta con otro título, autor o ISBN."
                : "Escribe el título, autor o ISBN de un libro para comenzar tu búsqueda.";

    public string EmptyIcon =>
        HasSearchError ? "⚠️" : HasSearched ? "📚" : "🔎";

    public SearchViewModel(
        GoogleBooksService googleBooksService,
        DatabaseService databaseService)
    {
        _googleBooksService = googleBooksService;
        _databaseService = databaseService;
    }

    [RelayCommand]
    private async Task SearchBooksAsync()
    {
        if (string.IsNullOrWhiteSpace(SearchText))
        {
            StatusMessage =
                "Escribe un título, autor o ISBN para buscar.";
            return;
        }

        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            HasSearchError = false;
            RefreshEmptyView();

            StatusMessage = "Buscando libros...";
            Results.Clear();

            List<GoogleBook> books =
                await _googleBooksService.SearchBooksAsync(SearchText);

            HasSearched = true;
            RefreshEmptyView();

            foreach (GoogleBook book in books)
            {
                Results.Add(book);
            }

            StatusMessage = books.Count == 0
                ? "No se encontraron libros. Intenta con otro título o autor."
                : $"Se encontraron {books.Count} resultados.";
        }
        catch (HttpRequestException ex)
        {
            HasSearchError = true;
            RefreshEmptyView();
            StatusMessage = ex.Message;
        }
        catch (TaskCanceledException)
        {
            HasSearchError = true;
            RefreshEmptyView();

            StatusMessage =
                "La solicitud tardó demasiado. Comprueba tu conexión e inténtalo nuevamente.";
        }
        catch (Exception ex)
        {
            HasSearchError = true;
            RefreshEmptyView();

            StatusMessage =
                $"No se pudo completar la búsqueda: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task AddToLibraryAsync(GoogleBook? googleBook)
    {
        if (googleBook == null || IsBusy)
            return;

        try
        {
            IsBusy = true;

            Book book = googleBook.ToBook();

            List<Book> existingBooks =
                await _databaseService.GetBooksAsync();

            bool alreadyExists = existingBooks.Any(existing =>
                (!string.IsNullOrWhiteSpace(book.ISBN) &&
                 existing.ISBN.Equals(
                     book.ISBN,
                     StringComparison.OrdinalIgnoreCase))
                ||
                (existing.Title.Equals(
                     book.Title,
                     StringComparison.OrdinalIgnoreCase) &&
                 existing.Author.Equals(
                     book.Author,
                     StringComparison.OrdinalIgnoreCase)));

            if (alreadyExists)
            {
                StatusMessage =
                    "Este libro ya está en tu biblioteca.";
                return;
            }

            await _databaseService.SaveBookAsync(book);

            StatusMessage =
                $"«{book.Title}» se agregó a tu biblioteca.";
        }
        catch (Exception ex)
        {
            StatusMessage =
                $"No se pudo agregar el libro: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void RefreshEmptyView()
    {
        OnPropertyChanged(nameof(EmptyTitle));
        OnPropertyChanged(nameof(EmptyMessage));
        OnPropertyChanged(nameof(EmptyIcon));
    }
}