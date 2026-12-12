
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels;

public partial class BookDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _databaseService;
    private int _bookId;

    [ObservableProperty]
    private Book? book;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public string ReadStatusText =>
        Book == null
            ? string.Empty
            : Book.IsRead ? "Terminado de leer" : "Pendiente de lectura";

    public BookDetailViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    partial void OnErrorMessageChanged(string value)
    {
        OnPropertyChanged(nameof(HasError));
    }

    partial void OnBookChanged(Book? value)
    {
        OnPropertyChanged(nameof(ReadStatusText));
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("bookId", out object? value) &&
            int.TryParse(value?.ToString(), out int bookId))
        {
            _bookId = bookId;
            _ = RefreshAsync();
        }
    }

    public async Task RefreshAsync()
    {
        if (_bookId <= 0 || IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            List<Book> books = await _databaseService.GetBooksAsync();

            Book? selectedBook = books.FirstOrDefault(
                item => item.Id == _bookId);

            if (selectedBook == null)
            {
                Book = null;
                ErrorMessage = "No se encontró el libro solicitado.";
                return;
            }

            Book = selectedBook;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudieron cargar los detalles: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ToggleReadStatusAsync()
    {
        if (Book == null || IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            bool newReadStatus = !Book.IsRead;

            int result = await _databaseService.UpdateReadStatusAsync(
                Book.Id,
                newReadStatus);

            if (result <= 0)
            {
                ErrorMessage = "No se pudo actualizar el estado del libro.";
                return;
            }

            Book.IsRead = newReadStatus;

            OnPropertyChanged(nameof(Book));
            OnPropertyChanged(nameof(ReadStatusText));

            string message = newReadStatus
                ? "El libro se marcó como leído."
                : "El libro se marcó como pendiente.";

            await Shell.Current.DisplayAlert(
                "Estado actualizado",
                message,
                "Aceptar");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudo actualizar el estado: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task EditBookAsync()
    {
        if (Book == null || IsBusy)
            return;

        await Shell.Current.GoToAsync($"addbook?bookId={Book.Id}");
    }

    [RelayCommand]
    private async Task DeleteBookAsync()
    {
        if (Book == null || IsBusy)
            return;

        bool confirm = await Shell.Current.DisplayAlert(
            "Eliminar libro",
            $"¿Estás seguro de que deseas eliminar \"{Book.Title}\" de tu biblioteca?",
            "Eliminar",
            "Cancelar");

        if (!confirm)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            int result = await _databaseService.DeleteBookAsync(Book);

            if (result <= 0)
            {
                ErrorMessage = "No se pudo eliminar el libro.";
                return;
            }

            await Shell.Current.DisplayAlert(
                "Libro eliminado",
                "El libro se eliminó correctamente de tu biblioteca.",
                "Aceptar");

            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"No se pudo eliminar el libro: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
