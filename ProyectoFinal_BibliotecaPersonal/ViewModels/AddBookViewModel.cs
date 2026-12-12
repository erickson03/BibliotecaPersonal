
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels;

public partial class AddBookViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _databaseService;
    private int _bookId;

    [ObservableProperty] private string title = string.Empty;
    [ObservableProperty] private string author = string.Empty;
    [ObservableProperty] private string isbn = string.Empty;
    [ObservableProperty] private int year = DateTime.Now.Year;
    [ObservableProperty] private string genre = string.Empty;
    [ObservableProperty] private int pages;
    [ObservableProperty] private string coverUrl = string.Empty;
    [ObservableProperty] private bool isRead;
    [ObservableProperty] private int rating = 1;
    [ObservableProperty] private string notes = string.Empty;
    [ObservableProperty] private bool isBusy;
    [ObservableProperty] private string errorMessage = string.Empty;
    [ObservableProperty] private string pageTitle = "Agregar libro";

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public AddBookViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    partial void OnErrorMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasError));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("bookId", out object? value) &&
            int.TryParse(value?.ToString(), out int bookId) &&
            bookId > 0)
        {
            _ = LoadBookAsync(bookId);
        }
        else
        {
            ResetForm();
        }
    }

    private void ResetForm()
    {
        _bookId = 0;
        Title = string.Empty;
        Author = string.Empty;
        Isbn = string.Empty;
        Year = DateTime.Now.Year;
        Genre = string.Empty;
        Pages = 0;
        CoverUrl = string.Empty;
        IsRead = false;
        Rating = 1;
        Notes = string.Empty;
        ErrorMessage = string.Empty;
        PageTitle = "Agregar libro";
    }

    private async Task LoadBookAsync(int bookId)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;
            _bookId = bookId;

            List<Book> books = await _databaseService.GetBooksAsync();

            Book? book = books.FirstOrDefault(item => item.Id == bookId);

            if (book == null)
            {
                ErrorMessage = "No se encontró el libro.";
                return;
            }

            Title = book.Title;
            Author = book.Author;
            Isbn = book.ISBN;
            Year = book.Year;
            Genre = book.Genre;
            Pages = book.Pages;
            CoverUrl = book.CoverUrl;
            IsRead = book.IsRead;
            Rating = book.Rating;
            Notes = book.Notes;
            PageTitle = "Editar libro";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudo cargar el libro: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task SaveBookAsync()
    {
        if (IsBusy)
            return;

        ErrorMessage = string.Empty;

        string cleanTitle = Title.Trim();
        string cleanAuthor = Author.Trim();
        string cleanIsbn = Isbn.Trim();
        string cleanGenre = Genre.Trim();
        string cleanCoverUrl = CoverUrl.Trim();
        string cleanNotes = Notes.Trim();

        if (string.IsNullOrWhiteSpace(cleanTitle))
        {
            ErrorMessage = "El título es obligatorio.";
            return;
        }

        if (string.IsNullOrWhiteSpace(cleanAuthor))
        {
            ErrorMessage = "El autor es obligatorio.";
            return;
        }

        if (cleanTitle.Length > 200)
        {
            ErrorMessage = "El título no puede superar los 200 caracteres.";
            return;
        }

        if (cleanAuthor.Length > 100)
        {
            ErrorMessage = "El autor no puede superar los 100 caracteres.";
            return;
        }

        if (cleanIsbn.Length > 20)
        {
            ErrorMessage = "El ISBN no puede superar los 20 caracteres.";
            return;
        }

        if (cleanGenre.Length > 50)
        {
            ErrorMessage = "El género no puede superar los 50 caracteres.";
            return;
        }

        if (cleanCoverUrl.Length > 500)
        {
            ErrorMessage = "La dirección de la portada no puede superar los 500 caracteres.";
            return;
        }

        if (cleanNotes.Length > 1000)
        {
            ErrorMessage = "Las notas no pueden superar los 1000 caracteres.";
            return;
        }

        if (Year < 0 || Year > DateTime.Now.Year + 1)
        {
            ErrorMessage = "Introduce un año válido.";
            return;
        }

        if (Pages < 0)
        {
            ErrorMessage = "La cantidad de páginas no puede ser negativa.";
            return;
        }

        if (Rating < 1 || Rating > 5)
        {
            ErrorMessage = "La valoración debe estar entre 1 y 5.";
            return;
        }

        try
        {
            IsBusy = true;

            DateTime dateAdded = DateTime.Now;

            if (_bookId != 0)
            {
                List<Book> existingBooks =
                    await _databaseService.GetBooksAsync();

                Book? existingBook = existingBooks
                    .FirstOrDefault(item => item.Id == _bookId);

                if (existingBook == null)
                {
                    ErrorMessage = "El libro que intentas editar ya no existe.";
                    return;
                }

                dateAdded = existingBook.DateAdded;
            }

            Book book = new()
            {
                Id = _bookId,
                Title = cleanTitle,
                Author = cleanAuthor,
                ISBN = cleanIsbn,
                Year = Year,
                Genre = cleanGenre,
                Pages = Pages,
                CoverUrl = cleanCoverUrl,
                IsRead = IsRead,
                Rating = Rating,
                Notes = cleanNotes,
                DateAdded = dateAdded
            };

            int result = await _databaseService.SaveBookAsync(book);

            if (result <= 0)
            {
                ErrorMessage =
                    "La base de datos no confirmó el guardado. Inténtalo nuevamente.";
                return;
            }

            string message = _bookId == 0
                ? "El libro se agregó correctamente a tu biblioteca."
                : "Los cambios del libro se guardaron correctamente.";

            await Shell.Current.DisplayAlert(
                "Guardado correctamente",
                message,
                "Aceptar");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudo guardar el libro: {ex.Message}";

            await Shell.Current.DisplayAlert(
                "Error al guardar",
                ex.Message,
                "Aceptar");
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        if (IsBusy)
            return;

        await Shell.Current.GoToAsync("..");
    }
}
