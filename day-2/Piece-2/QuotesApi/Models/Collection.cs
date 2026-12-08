
namespace QuotesApi.Models;

public sealed class Collection
{
    private readonly List<CollectionItem> _items = new();

    // EF Core constructor
    private Collection()
    {
    }

    public int Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public int OwnerId { get; private set; }

    // Expose a read-only view, not the original List.
    public IReadOnlyCollection<CollectionItem> Items =>
        _items.AsReadOnly();

    // Create a new collection
    public Collection(string name, int ownerId)
    {
        SetName(name);
        OwnerId = ownerId;
    }

    // Add a quote to this collection
    public void AddItem(int quoteId)
    {
        if (_items.Count >= 50)
        {
            throw new InvalidOperationException(
                "A collection cannot contain more than 50 quotes.");
        }

        if (_items.Any(item => item.QuoteId == quoteId))
        {
            throw new InvalidOperationException(
                "This quote already exists in the collection.");
        }

        _items.Add(new CollectionItem(quoteId));
    }

    // Remove a quote from this collection
    public void RemoveItem(int quoteId)
    {
        var item = _items.FirstOrDefault(
            item => item.QuoteId == quoteId);

        if (item is null)
        {
            throw new InvalidOperationException(
                "This quote does not exist in the collection.");
        }

        _items.Remove(item);
    }

    // Validate collection name
    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Collection name cannot be empty.",
                nameof(name));
        }

        name = name.Trim();

        if (name.Length < 3 || name.Length > 80)
        {
            throw new ArgumentException(
                "Collection name must be between 3 and 80 characters.",
                nameof(name));
        }

        Name = name;
    }
}
