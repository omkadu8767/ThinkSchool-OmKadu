using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using QuotesApi.Auth;
using QuotesApi.Data;
using QuotesApi.DTOs;
using QuotesApi.Models;

namespace QuotesApi.Services;

public sealed class AuthService(
    QuotesDbContext dbContext,
    JwtSettings jwtSettings) : IAuthService
{
    public async Task<Guid?> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = NormalizeEmail(request.Email),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(
                request.Password,
                workFactor: 12)
        };

        dbContext.Users.Add(user);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            return user.Id;
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqliteException
            {
                SqliteErrorCode: 19,
                SqliteExtendedErrorCode: 2067
            })
        {
            return null;
        }
    }

    public async Task<AuthTokenResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        if (Encoding.UTF8.GetByteCount(request.Password) > 72)
        {
            return null;
        }

        var normalizedEmail = NormalizeEmail(request.Email);
        var user = await dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(
                existingUser => existingUser.Email == normalizedEmail,
                cancellationToken);

        if (user is null
            || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var expiresAt = now.AddSeconds(jwtSettings.AccessTokenSeconds);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email)
        };
        var signingCredentials = new SigningCredentials(
            new SymmetricSecurityKey(jwtSettings.SigningKey),
            SecurityAlgorithms.HmacSha256);
        var jwt = new JwtSecurityToken(
            issuer: jwtSettings.Issuer,
            audience: jwtSettings.Audience,
            claims: claims,
            notBefore: now,
            expires: expiresAt,
            signingCredentials: signingCredentials);
        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);
        var refreshToken = WebEncoders.Base64UrlEncode(
            RandomNumberGenerator.GetBytes(64));

        return new AuthTokenResponse(
            accessToken,
            refreshToken,
            jwtSettings.AccessTokenSeconds);
    }

    private static string NormalizeEmail(string email) =>
        email.Trim().ToLowerInvariant();
}
