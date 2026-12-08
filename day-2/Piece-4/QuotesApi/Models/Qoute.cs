using System.Text.Json.Serialization;

namespace QuotesApi.Models;

public class Quote
{
    public const int MaxTextLength = 1000;
    public const int MaxAuthorLength = 200;

    // EF Core needs this constructor to load quotes from the database.
    // It is private, so nobody else can create an unvalidated Quote with "new".
    private Quote()
    {
    }

    // Private setters: values can only be set inside this class.
    public int Id { get; private set; }

    public string Author { get; private set; } = string.Empty;

    // Text has no public setter and no update method, so it never changes after creation.
    public string Text { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    // Soft delete flag. Hidden from JSON so the API response stays the same as before.
    [JsonIgnore]
    public bool IsDeleted { get; private set; }

    // The only way to build a Quote. Returns the quote, or an error saying what is wrong.
    public static QuoteResult Create(string? author, string? text)
    {
        var cleanAuthor = author?.Trim();
        var cleanText = text?.Trim();

        if (string.IsNullOrEmpty(cleanAuthor))
        {
            return QuoteResult.Failure(nameof(Author), "Author is required.");
        }

        if (cleanAuthor.Length > MaxAuthorLength)
        {
            return QuoteResult.Failure(
                nameof(Author),
                $"Author must not exceed {MaxAuthorLength} characters.");
        }

        if (string.IsNullOrEmpty(cleanText))
        {
            return QuoteResult.Failure(nameof(Text), "Quote text is required.");
        }

        if (cleanText.Length > MaxTextLength)
        {
            return QuoteResult.Failure(
                nameof(Text),
                $"Quote text must not exceed {MaxTextLength} characters.");
        }

        return QuoteResult.Success(new Quote
        {
            Author = cleanAuthor,
            Text = cleanText
        });
    }

    // Soft delete: flips the flag, the row stays in the database.
    public void Delete()
    {
        IsDeleted = true;
    }
}
