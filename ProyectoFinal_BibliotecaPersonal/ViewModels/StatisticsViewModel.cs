
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinal_BibliotecaPersonal.Drawables;
using ProyectoFinal_BibliotecaPersonal.Models;
using ProyectoFinal_BibliotecaPersonal.Services;

namespace ProyectoFinal_BibliotecaPersonal.ViewModels;

public partial class StatisticsViewModel : ObservableObject
{
    private readonly DatabaseService _databaseService;

    [ObservableProperty]
    private LibraryStatistics statistics = new();

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private string errorMessage = string.Empty;

    public ObservableCollection<GenreStatistic> GenreStatistics { get; }
        = new();

    public ReadingChartDrawable ReadingChart { get; } = new();

    public GenreChartDrawable GenreChart { get; } = new();

    public StatisticsViewModel(DatabaseService databaseService)
    {
        _databaseService = databaseService;
    }

    [RelayCommand]
    public async Task LoadStatisticsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            Statistics = await _databaseService.GetStatisticsAsync();

            GenreStatistics.Clear();

            foreach (GenreStatistic genre in Statistics.GenreStatistics)
            {
                GenreStatistics.Add(genre);
            }

            ReadingChart.Update(
                Statistics.ReadBooks,
                Statistics.UnreadBooks);

            GenreChart.Update(GenreStatistics);
        }
        catch (Exception ex)
        {
            ErrorMessage =
                $"No se pudieron cargar las estadísticas: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
