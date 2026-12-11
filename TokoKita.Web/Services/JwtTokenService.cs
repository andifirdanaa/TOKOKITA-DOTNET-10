using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using TokoKita.Infrastructure.Identity;

namespace TokoKita.Web.Services;

public class JwtTokenService
{
    private readonly IConfiguration _configuration;

    private readonly UserManager<ApplicationUser> _userManager;

    public JwtTokenService(
        IConfiguration configuration,
        UserManager<ApplicationUser> userManager)
    {
        _configuration = configuration;
        _userManager = userManager;
    }

    public async Task<object> GenerateAsync(
        ApplicationUser user)
    {
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim("sub", user.Id),

            new Claim("name",
                user.UserName ?? string.Empty),

            new Claim("email",
                user.Email ?? string.Empty),

            new Claim("jti",
                Guid.NewGuid().ToString()),

            new Claim("full_name", user.FullName)
        };

        claims.AddRange(
            roles.Select(role => new Claim("role", role))
        );

        var secret = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "JWT Key belum dikonfigurasi."
            );

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(secret)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        int minutes = _configuration
            .GetValue<int>("Jwt:ExpiryMinutes", 15);

        var expires = DateTime.UtcNow.AddMinutes(minutes);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expires,
            signingCredentials: credentials
        );

        return new
        {
            accessToken = new JwtSecurityTokenHandler()
                .WriteToken(token),

            tokenType = "Bearer",

            expiresIn = minutes * 60,

            user = new
            {
                id = user.Id,
                fullName = user.FullName,
                email = user.Email,
                roles
            }
        };
    }
}