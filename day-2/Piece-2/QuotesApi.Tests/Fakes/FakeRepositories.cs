using QuotesApi.Models;
using QuotesApi.Repositories;

namespace QuotesApi.Tests.Fakes;

/// <summary>Which repository call the fake should hang on.</summary>
public enum BlockPoint
{
    None,
    GetById,
    Add,
    Update,
    Delete
}

/// <summary>
/// Repository that hangs on one chosen call (up to 30s) and only stops early
/// if the CancellationToken it was given is cancelled.
/// If the endpoint forgets to forward the token, the fake never sees the
/// cancellation and the test fails (Finished times out).
/// </summary>
public sealed class FakeCollectionRepository : ICollectionRepository
{
    private static readonly TimeSpan HangTime = TimeSpan.FromSeconds(30);
    private readonly BlockPoint _blockAt;

    public FakeCollectionRepository(BlockPoint blockAt)
    {
        _blockAt = blockAt;

        Collection = new Collection("Test collection", 1);
        Collection.AddItem(5); // so the "remove item" endpoint has something to remove
    }

    public Collection Collection { get; }

    /// <summary>Completed once the blocking call has been entered (request is "mid-flight").</summary>
    public TaskCompletionSource Started { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>Completed when the blocking call exits, either cancelled or finished.</summary>
    public TaskCompletionSource Finished { get; } =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>The blocking call observed the token being cancelled.</summary>
    public bool SawCancellation { get; private set; }

    /// <summary>The blocking call ran all the way to the end (not cancelled).</summary>
    public bool Completed { get; private set; }

    /// <summary>A write (add/update/delete) went through after the blocking point.</summary>
    public bool WriteCommitted { get; private set; }

    public async Task<Collection?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        await BlockAsync(BlockPoint.GetById, cancellationToken);
        return Collection;
    }

    public async Task AddAsync(Collection collection, CancellationToken cancellationToken = default)
    {
        await BlockAsync(BlockPoint.Add, cancellationToken);
        WriteCommitted = true;
    }

    public async Task UpdateAsync(Collection collection, CancellationToken cancellationToken = default)
    {
        await BlockAsync(BlockPoint.Update, cancellationToken);
        WriteCommitted = true;
    }

    public async Task DeleteAsync(Collection collection, CancellationToken cancellationToken = default)
    {
        await BlockAsync(BlockPoint.Delete, cancellationToken);
        WriteCommitted = true;
    }

    private async Task BlockAsync(BlockPoint point, CancellationToken cancellationToken)
    {
        if (point != _blockAt)
        {
            return;
        }

        Started.TrySetResult();

        try
        {
            await Task.Delay(HangTime, cancellationToken);
            Completed = true;
        }
        catch (OperationCanceledException)
        {
            SawCancellation = true;
            throw;
        }
        finally
        {
            Finished.TrySetResult();
        }
    }
}

/// <summary>Quote repository that always finds the quote, so the add-item endpoint can reach UpdateAsync.</summary>
public sealed class FakeQuoteRepository : IQuoteRepository
{
    public Task<Quote?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        Task.FromResult<Quote?>(new Quote { Id = id, Author = "Author", Text = "Text" });

    public Task<List<Quote>> GetAllAsync(int page, int size, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<Quote> AddAsync(Quote quote, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
