
namespace ProyectoFinal_BibliotecaPersonal.Models;

public class LibraryStatistics
{
    public int TotalBooks { get; set; }

    public int ReadBooks { get; set; }

    public int UnreadBooks { get; set; }

    public int TotalPages { get; set; }

    public double ReadPercentage =>
        TotalBooks > 0
            ? (double)ReadBooks / TotalBooks * 100
            : 0;

    public List<GenreStatistic> GenreStatistics { get; set; } = new();
}

public class GenreStatistic
{
    public string Genre { get; set; } = string.Empty;

    public int BookCount { get; set; }
}
