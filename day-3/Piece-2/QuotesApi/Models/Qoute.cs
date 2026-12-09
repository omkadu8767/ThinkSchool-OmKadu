
namespace QuotesApi.Models;

public class Quote
{
    public int Id { get; set; }

    public string Author { get; set; } = string.Empty;

    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Id of the creator: Entra "oid" or local "sub". Null for quotes created before ownership existed.
    public string? OwnerId { get; set; }
}
