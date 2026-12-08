using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using QuotesApi.Middleware;
using Xunit;

namespace QuotesApi.Tests;

public class ExceptionHandlingMiddlewareTests
{
    [Fact]
    public async Task ClientAborted_OperationCanceled_Returns499()
    {
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var context = new DefaultHttpContext { RequestAborted = cts.Token };
        var middleware = CreateMiddleware(_ => throw new OperationCanceledException(cts.Token));

        await middleware.InvokeAsync(context);

        Assert.Equal(499, context.Response.StatusCode);
    }

    [Fact]
    public async Task OperationCanceled_ClientStillConnected_Returns500()
    {
        // e.g. an internal timeout: not the client's fault, so it must stay a 500.
        var context = new DefaultHttpContext(); // RequestAborted is NOT cancelled
        var middleware = CreateMiddleware(_ => throw new OperationCanceledException());

        await middleware.InvokeAsync(context);

        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
    }

    private static ExceptionHandlingMiddleware CreateMiddleware(RequestDelegate next) =>
        new(next, NullLogger<ExceptionHandlingMiddleware>.Instance);
}
