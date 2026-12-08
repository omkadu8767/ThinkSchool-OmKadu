# Cancellation in Collection Endpoints (Revision Notes)

## 1. What is the problem?

When a user closes the browser or cancels a request, the server should **stop working** on it.
If it doesn't, it wastes database time and may save data nobody wanted.

ASP.NET gives every endpoint a `CancellationToken`. It is like a "stop" button.
The user presses it by cancelling or disconnecting.

**Just adding the parameter is not enough.** You must pass the token down to every call
that does real work. Otherwise the token is received but never used.

## 2. The idea in one picture

```
Client cancels
     |
     v
Endpoint (cancellationToken)
     |  pass it on
     v
Repository (cancellationToken)
     |  pass it on
     v
EF Core / SQLite  --> stops the query or save
```

If any step in this chain forgets to pass the token, cancellation breaks there.

## 3. What was changed

| Where | Change | Why |
|---|---|---|
| `ICollectionRepository` + `CollectionRepository` | Every method takes a `CancellationToken` and gives it to EF (`FirstOrDefaultAsync`, `AddAsync`, `SaveChangesAsync`) | EF only stops if you give it the token |
| `CollectionEndpoints.cs` | Every repository call gets `cancellationToken` | The token must travel from the endpoint down |
| `CollectionEndpoints.cs` line 64 | Changed `CancellationToken.None` to `cancellationToken` | `None` means "never cancel". It was a hidden bug |
| `ExceptionHandlingMiddleware.cs` | New `catch (OperationCanceledException) when (RequestAborted.IsCancellationRequested)` returning **499** | A cancel is not a server error, so it shouldn't be a logged 500 |

### Why the `when (...)` part?

```csharp
catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
```

It only treats it as a client cancel if the **client** really cancelled.
If something else (like an internal timeout) throws the same exception, it still becomes a 500.

### What is 499?

Not an official HTTP code. It is a common convention (from nginx) meaning
**"client closed request"**. The client has already left, so it is mostly for logs and metrics.

## 4. How the tests work

Test project: `QuotesApi.Tests/`

### The trick: a fake repository that "hangs"

`FakeCollectionRepository` pretends to be a slow database.
On the chosen call it waits up to 30 seconds. It only stops early if the token it received is cancelled.

- Token passed correctly: the fake stops right away, so the **test passes**.
- Token NOT passed: the fake keeps waiting, so the **test times out and fails**.

So the test can't pass by accident.

### Steps of each test

1. Start the request (don't wait for it).
2. Wait until the server is really inside the repository call (`Started`).
3. Cancel the client token.
4. Check the client call was aborted (`OperationCanceledException`).
5. Wait for the repository to finish (`Finished`).
6. Check:
   - `SawCancellation` is **true**: the repository got the cancel.
   - `Completed` is **false**: the operation did not finish.
   - `WriteCommitted` is **false**: nothing was saved.

### Which tests exist

| Test | What it covers |
|---|---|
| `GetCollection_CancelledMidRequest_...` | GET stops |
| `CreateCollection_CancelledMidRequest_...` | POST create doesn't save |
| `AddItem_CancelledMidRequest_...` | POST add item doesn't save (**best one**) |
| `RemoveItem_CancelledMidRequest_...` | DELETE item doesn't save |
| `DeleteCollection_CancelledMidRequest_...` | DELETE collection doesn't delete |
| `ClientAborted_OperationCanceled_Returns499` | Middleware returns 499 |
| `OperationCanceled_ClientStillConnected_Returns500` | Other cancels stay 500 |


## 5. How to run the tests

Run from the `day-2/Piece-2` folder:

```powershell
# everything
dotnet test QuotesApi.Tests

# only cancellation tests
dotnet test QuotesApi.Tests --filter "FullyQualifiedName~CollectionCancellationTests"

# only middleware tests
dotnet test QuotesApi.Tests --filter "FullyQualifiedName~ExceptionHandlingMiddlewareTests"

# detailed output
dotnet test QuotesApi.Tests --logger "console;verbosity=detailed"
```