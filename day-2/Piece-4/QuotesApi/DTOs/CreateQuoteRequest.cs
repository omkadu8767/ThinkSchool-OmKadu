
namespace QuotesApi.DTOs;

// Validation now lives in Quote.Create(), so this is just a plain data holder.
public class CreateQuoteRequest
{
    public string Author { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;
}
