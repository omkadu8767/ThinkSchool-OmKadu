using QuotesApi.Services;

namespace QuotesApi.Tests.ClockTesting;

public class Clock : IClock
{
    public DateTimeOffset UtcNow { get; set; }

    public Clock(DateTimeOffset temp)
    {
        UtcNow = temp;
    }
}