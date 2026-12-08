namespace Tests.Domain.Domain.Collections;

public class CollectionItem
{
    public int QuoteId { get; }

    public DateTime AddedAt { get; }

    public CollectionItem(int quoteId)
    {
        QuoteId = quoteId;
        AddedAt = DateTime.UtcNow;
    }
}