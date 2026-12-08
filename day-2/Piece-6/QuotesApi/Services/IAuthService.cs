using QuotesApi.DTOs;

namespace QuotesApi.Services;

public interface IAuthService
{
    Task<Guid?> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken);

    Task<AuthTokenResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken);
}
