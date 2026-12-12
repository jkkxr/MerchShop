using MerchShop.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace MerchShop.Services;
    public class TokenService(
    IOptions<MerchShop.Models.Options.TokenOptions> tokenOptions,
    UserManager<AppUser> userManager
    )
{
    public async Task<string> GenerateTokenAsync(AppUser user)
    {
        var options = tokenOptions.Value;

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("display_name", user.DisplayName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var userRoles = await userManager.GetRolesAsync(user);
        foreach (var role in userRoles)
        {
            claims.Add(new Claim("role", role));
        }

        var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(options.Key));
        var expiresAt = DateTime.UtcNow.AddMinutes(options.ExpiresInMinutes);


        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature),
            Issuer = options.Issuer,
            Audience = options.Audience
        };

        var tokenHandler = new JwtSecurityTokenHandler();

        return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
    }
}