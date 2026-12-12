using System.Text.Json.Serialization;

namespace ProyectoFinal_BibliotecaPersonal.Models;

public class GoogleBooksResponse
{
    [JsonPropertyName("items")]
    public List<GoogleBook> Items { get; set; } = new();
}

public class GoogleBook
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("volumeInfo")]
    public GoogleBookVolumeInfo VolumeInfo { get; set; } = new();

    // Propiedades para presentar los resultados en la interfaz.

    [JsonIgnore]
    public string AuthorText =>
        VolumeInfo.Authors != null && VolumeInfo.Authors.Count > 0
            ? "Por " + string.Join(", ", VolumeInfo.Authors)
            : "Autor no disponible";

    [JsonIgnore]
    public string PublishedDateText =>
        string.IsNullOrWhiteSpace(VolumeInfo.PublishedDate)
            ? string.Empty
            : $"Publicación: {VolumeInfo.PublishedDate}";

    [JsonIgnore]
    public bool HasPublishedDate =>
        !string.IsNullOrWhiteSpace(VolumeInfo.PublishedDate);

    [JsonIgnore]
    public string PageCountText =>
        VolumeInfo.PageCount > 0
            ? $"{VolumeInfo.PageCount} páginas"
            : string.Empty;

    [JsonIgnore]
    public bool HasPageCount => VolumeInfo.PageCount > 0;

    [JsonIgnore]
    public string DescriptionPreview =>
        string.IsNullOrWhiteSpace(VolumeInfo.Description)
            ? string.Empty
            : VolumeInfo.Description.Trim();

    [JsonIgnore]
    public bool HasDescription =>
        !string.IsNullOrWhiteSpace(VolumeInfo.Description);

    [JsonIgnore]
    public string CoverUrl
    {
        get
        {
            string url = VolumeInfo.ImageLinks?.Thumbnail ?? string.Empty;

            if (string.IsNullOrWhiteSpace(url))
            {
                url = VolumeInfo.ImageLinks?.SmallThumbnail ?? string.Empty;
            }

            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url["http://".Length..];
            }

            return url;
        }
    }

    [JsonIgnore]
    public bool HasCover => !string.IsNullOrWhiteSpace(CoverUrl);

    public Book ToBook()
    {
        string isbn = VolumeInfo.IndustryIdentifiers?
            .FirstOrDefault(identifier => identifier.Type == "ISBN_13")?.Identifier
            ?? VolumeInfo.IndustryIdentifiers?
                .FirstOrDefault(identifier => identifier.Type == "ISBN_10")?.Identifier
            ?? string.Empty;

        int year = 0;

        if (!string.IsNullOrWhiteSpace(VolumeInfo.PublishedDate))
        {
            string yearText = VolumeInfo.PublishedDate.Length >= 4
                ? VolumeInfo.PublishedDate[..4]
                : VolumeInfo.PublishedDate;

            int.TryParse(yearText, out year);
        }

        return new Book
        {
            Title = VolumeInfo.Title,
            Author = string.Join(", ", VolumeInfo.Authors ?? new List<string>()),
            ISBN = isbn,
            Year = year,
            Genre = VolumeInfo.Categories?.FirstOrDefault() ?? string.Empty,
            Pages = VolumeInfo.PageCount,
            CoverUrl = CoverUrl,
            IsRead = false,
            Rating = 1,
            Notes = VolumeInfo.Description,
            DateAdded = DateTime.Now
        };
    }
}

public class GoogleBookVolumeInfo
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("authors")]
    public List<string>? Authors { get; set; }

    [JsonPropertyName("publishedDate")]
    public string PublishedDate { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("industryIdentifiers")]
    public List<GoogleBookIndustryIdentifier>? IndustryIdentifiers { get; set; }

    [JsonPropertyName("pageCount")]
    public int PageCount { get; set; }

    [JsonPropertyName("categories")]
    public List<string>? Categories { get; set; }

    [JsonPropertyName("imageLinks")]
    public GoogleBookImageLinks? ImageLinks { get; set; }

    [JsonPropertyName("infoLink")]
    public string InfoLink { get; set; } = string.Empty;
}

public class GoogleBookIndustryIdentifier
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("identifier")]
    public string Identifier { get; set; } = string.Empty;
}

public class GoogleBookImageLinks
{
    [JsonPropertyName("thumbnail")]
    public string Thumbnail { get; set; } = string.Empty;

    [JsonPropertyName("smallThumbnail")]
    public string SmallThumbnail { get; set; } = string.Empty;
}