namespace Tests.Domain.Domain.Collections;

public class Collection
{
    public int Id { get; private set; }

    public string Name { get; private set; }

    public int OwnerId { get; private set; }

    private readonly List<CollectionItem> _items = [];

    public IReadOnlyCollection<CollectionItem> Items => _items.AsReadOnly();

    public Collection(string name, int ownerId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.");

        name = name.Trim();

        if (name.Length < 3 || name.Length > 80)
            throw new ArgumentException("Name must be between 3 and 80 characters.");

        if (ownerId <= 0)
            throw new ArgumentException("Invalid owner ID.");

        Name = name;
        OwnerId = ownerId;
    }

    public void AddItem(int quoteId)
    {
        if (_items.Count >= 50)
            throw new InvalidOperationException("Maximum 50 items allowed.");

        if (_items.Any(x => x.QuoteId == quoteId))
            throw new InvalidOperationException("Duplicate quote.");

        _items.Add(new CollectionItem(quoteId));
    }

    public void RemoveItem(int quoteId)
    {
        var item = _items.FirstOrDefault(x => x.QuoteId == quoteId);

        if (item == null)
            throw new InvalidOperationException("Quote not found.");

        _items.Remove(item);
    }
}