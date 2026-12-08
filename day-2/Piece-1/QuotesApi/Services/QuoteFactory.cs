using QuotesApi.Models;

namespace QuotesApi.Services;

public class QuoteFactory : IQuoteFactory
{
    private readonly IClock _clock; //@Autowired

    public QuoteFactory(IClock clock)// need clock obj
    {
        _clock = clock; // constructor DI
    }

    public Quote Create(string author, string text)
    {
        return new Quote
        {
            Author = author,
            Text = text,
            CreatedAt = _clock.UtcNow.UtcDateTime
        };
    }
}
