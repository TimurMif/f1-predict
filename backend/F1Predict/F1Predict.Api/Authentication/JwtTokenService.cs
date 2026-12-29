using System.Security.Claims;
using System.Text;
using F1Predict.Contracts.Dto;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace F1Predict.Api.Authentication;

public record AccessToken(string Token, DateTime ExpiresAt);

/// <summary>
/// Выдаёт JWT-токены доступа к нашему API
/// </summary>
public class JwtTokenService(IOptions<JwtOptions> options, TimeProvider timeProvider)
{
    public AccessToken CreateToken(UserDto user, bool isAdmin)
    {
        var settings = options.Value;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var expires = now.AddMinutes(settings.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Nickname)
        };
        if (isAdmin)
            claims.Add(new Claim(ClaimTypes.Role, Roles.Admin));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = settings.Issuer,
            Audience = settings.Audience,
            IssuedAt = now,
            NotBefore = now,
            Expires = expires,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.Key)),
                SecurityAlgorithms.HmacSha256)
        };

        return new AccessToken(new JsonWebTokenHandler().CreateToken(descriptor), expires);
    }
}