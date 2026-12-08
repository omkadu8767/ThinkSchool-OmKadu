using System.Net.Http.Json;
using QuotesApi.Tests.Fakes;
using Xunit;

namespace QuotesApi.Tests;

/// <summary>
/// Calls each collection endpoint, cancels the client token while the request
/// is inside the repository, and checks the cancellation reached the repository
/// and the operation did not complete.
/// </summary>
public class CollectionCancellationTests
{
    private static readonly TimeSpan Wait = TimeSpan.FromSeconds(5);

    [Fact]
    public Task GetCollection_CancelledMidRequest_StopsRepositoryCall() =>
        AssertCancelledAsync(
            BlockPoint.GetById,
            (client, ct) => client.GetAsync("/api/collections/1", ct));

    [Fact]
    public Task CreateCollection_CancelledMidRequest_DoesNotSave() =>
        AssertCancelledAsync(
            BlockPoint.Add,
            (client, ct) => client.PostAsJsonAsync(
                "/api/collections/",
                new { name = "My collection", ownerId = 1 },
                ct));

    [Fact]
    public Task AddItem_CancelledMidRequest_DoesNotSave() =>
        AssertCancelledAsync(
            BlockPoint.Update,
            (client, ct) => client.PostAsJsonAsync(
                "/api/collections/1/items",
                new { quoteId = 7 },
                ct));

    [Fact]
    public Task RemoveItem_CancelledMidRequest_DoesNotSave() =>
        AssertCancelledAsync(
            BlockPoint.Update,
            (client, ct) => client.DeleteAsync("/api/collections/1/items/5", ct));

    [Fact]
    public Task DeleteCollection_CancelledMidRequest_DoesNotDelete() =>
        AssertCancelledAsync(
            BlockPoint.Delete,
            (client, ct) => client.DeleteAsync("/api/collections/1", ct));

    private static async Task AssertCancelledAsync(
        BlockPoint blockAt,
        Func<HttpClient, CancellationToken, Task<HttpResponseMessage>> send)
    {
        var repository = new FakeCollectionRepository(blockAt);
        await using var factory = new QuotesApiFactory(repository);
        using var client = factory.CreateClient();
        using var cts = new CancellationTokenSource();

        // 1. Start the request, don't await it yet.
        var request = send(client, cts.Token);


        // 2. Wait until the server is really inside the repository call.
        await repository.Started.Task.WaitAsync(Wait);

        // 3. Client gives up mid-request.
        cts.Cancel();

        // 4. Client side: the call is aborted instead of returning a response.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => request);

        // 5. Server side: the repository must see the cancellation and stop.
        //    If an endpoint forgot to forward its token, this times out
        //    (the fake keeps hanging for 30s) and the test fails.
        await repository.Finished.Task.WaitAsync(Wait);

        Assert.True(repository.SawCancellation, "Repository never saw the token cancelled.");
        Assert.False(repository.Completed, "Repository call ran to completion despite cancellation.");
        Assert.False(repository.WriteCommitted, "A write was committed after the client cancelled.");
    }
}
