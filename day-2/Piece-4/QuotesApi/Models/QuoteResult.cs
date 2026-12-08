using System.Diagnostics.CodeAnalysis;

namespace QuotesApi.Models;

// Says which field is wrong and why. Kept tiny on purpose.
public record DomainError(string Field, string Message);

// What Quote.Create returns: either a Quote or a DomainError, never both.
public sealed class QuoteResult
{
    private QuoteResult(Quote? quote, DomainError? error)
    {
        Quote = quote;
        Error = error;
    }

    public Quote? Quote { get; }

    public DomainError? Error { get; }

    // Tells the compiler: if IsSuccess is true, Quote is not null (and Error is null).
    [MemberNotNullWhen(true, nameof(Quote))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess => Error is null;

    public static QuoteResult Success(Quote quote) => new(quote, null);

    public static QuoteResult Failure(string field, string message) =>
        new(null, new DomainError(field, message));
}
