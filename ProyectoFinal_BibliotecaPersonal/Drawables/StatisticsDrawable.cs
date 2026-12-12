
using Microsoft.Maui.Graphics;
using ProyectoFinal_BibliotecaPersonal.Models;

namespace ProyectoFinal_BibliotecaPersonal.Drawables;

public class ReadingChartDrawable : IDrawable
{
    private int _readBooks;
    private int _unreadBooks;

    public void Update(int readBooks, int unreadBooks)
    {
        _readBooks = readBooks;
        _unreadBooks = unreadBooks;
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        bool isDark =
            Application.Current?.RequestedTheme == AppTheme.Dark;

        Color backgroundColor = isDark
            ? Color.FromArgb("#574633")
            : Color.FromArgb("#E8DCCB");

        Color readColor = isDark
            ? Color.FromArgb("#DEB887")
            : Color.FromArgb("#8B4513");

        Color textColor = isDark
            ? Color.FromArgb("#FFF4E5")
            : Color.FromArgb("#30251E");

        float total = _readBooks + _unreadBooks;

        float diameter = Math.Min(
            dirtyRect.Width * 0.65f,
            dirtyRect.Height * 0.85f);

        float x = (dirtyRect.Width - diameter) / 2;
        float y = (dirtyRect.Height - diameter) / 2;

        canvas.StrokeSize = 24;
        canvas.StrokeColor = backgroundColor;

        canvas.DrawCircle(
            dirtyRect.Width / 2,
            dirtyRect.Height / 2,
            diameter / 2 - 12);

        if (total > 0 && _readBooks > 0)
        {
            float percentage = _readBooks / total;
            float endAngle = -90 + (360 * percentage);

            canvas.StrokeColor = readColor;

            canvas.DrawArc(
                x + 12,
                y + 12,
                diameter - 24,
                diameter - 24,
                -90,
                endAngle,
                true,
                false);
        }

        canvas.FontSize = 27;
        canvas.FontColor = textColor;

        canvas.DrawString(
            total == 0 ? "0" : $"{total:N0}",
            x,
            y + diameter * 0.34f,
            diameter,
            38,
            HorizontalAlignment.Center,
            VerticalAlignment.Center);

        canvas.FontSize = 12;

        canvas.DrawString(
            "Libros",
            x,
            y + diameter * 0.52f,
            diameter,
            25,
            HorizontalAlignment.Center,
            VerticalAlignment.Center);
    }
}

public class GenreChartDrawable : IDrawable
{
    private List<GenreStatistic> _genres = new();

    public void Update(IEnumerable<GenreStatistic> genres)
    {
        _genres = genres
            .OrderByDescending(genre => genre.BookCount)
            .Take(6)
            .ToList();
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        bool isDark =
            Application.Current?.RequestedTheme == AppTheme.Dark;

        Color barColor = isDark
            ? Color.FromArgb("#DEB887")
            : Color.FromArgb("#D2691E");

        Color textColor = isDark
            ? Color.FromArgb("#FFF4E5")
            : Color.FromArgb("#30251E");

        Color trackColor = isDark
            ? Color.FromArgb("#574633")
            : Color.FromArgb("#E8DCCB");

        if (_genres.Count == 0)
        {
            canvas.FontColor = textColor;
            canvas.FontSize = 14;

            canvas.DrawString(
                "Todavía no hay géneros registrados.",
                0,
                0,
                dirtyRect.Width,
                dirtyRect.Height,
                HorizontalAlignment.Center,
                VerticalAlignment.Center);

            return;
        }

        int maximum = Math.Max(
            1,
            _genres.Max(genre => genre.BookCount));

        float labelWidth = Math.Min(105, dirtyRect.Width * 0.30f);
        float countWidth = 35;
        float barX = labelWidth + 8;
        float availableBarWidth = Math.Max(
            20,
            dirtyRect.Width - barX - countWidth - 8);

        float rowHeight = dirtyRect.Height / _genres.Count;
        float barHeight = Math.Min(13, rowHeight * 0.35f);

        canvas.FontSize = 11;
        canvas.FontColor = textColor;

        for (int i = 0; i < _genres.Count; i++)
        {
            GenreStatistic genre = _genres[i];

            float centerY = rowHeight * i + rowHeight / 2;
            float barY = centerY - barHeight / 2;

            string genreName = genre.Genre ?? "Sin género";

            canvas.DrawString(
                genreName,
                0,
                centerY - 12,
                labelWidth,
                24,
                HorizontalAlignment.Left,
                VerticalAlignment.Center);

            canvas.FillColor = trackColor;

            canvas.FillRoundedRectangle(
                barX,
                barY,
                availableBarWidth,
                barHeight,
                6);

            float barWidth =
                availableBarWidth * genre.BookCount / maximum;

            if (barWidth > 0)
            {
                canvas.FillColor = barColor;

                canvas.FillRoundedRectangle(
                    barX,
                    barY,
                    Math.Max(barWidth, 5),
                    barHeight,
                    6);
            }

            canvas.FontSize = 12;

            canvas.DrawString(
                genre.BookCount.ToString(),
                barX + availableBarWidth + 5,
                centerY - 12,
                countWidth,
                24,
                HorizontalAlignment.Left,
                VerticalAlignment.Center);

            canvas.FontSize = 11;
        }
    }
}
