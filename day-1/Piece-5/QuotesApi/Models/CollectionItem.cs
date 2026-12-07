
namespace QuotesApi.Models;

public sealed class CollectionItem
{
    // EF Core needs this constructor to materialize the owned entity.
    private CollectionItem()
    {
    }

    public int QuoteId { get; private set; }

    public DateTime AddedAt { get; private set; }

    // Only the aggregate can create collection items.
    internal CollectionItem(int quoteId)
    {
        QuoteId = quoteId;
        AddedAt = DateTime.UtcNow;
    }
}
