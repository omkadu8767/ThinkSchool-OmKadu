namespace QuotesApi.Services;

public class SystemClock_ : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}