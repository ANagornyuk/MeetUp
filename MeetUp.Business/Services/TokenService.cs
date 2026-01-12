using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MeetUp.Business.Services;

public class TokenService
{

    public string GenerateToken(string username, out DateTime expiresAt)
    {
        var key = Encoding.UTF8.GetBytes("mysupersecret_secretsecretsecretkey!123");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username),
            // Add other claims like roles here
        };

        expiresAt = DateTime.UtcNow.Add(TimeSpan.FromMinutes(2));
        
        var jwt = new JwtSecurityToken(
            issuer: "MyAuthServer",
            audience: "MyAuthClient",
            claims: claims,
            expires: expiresAt, //
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );
            
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
    
    public string GetRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToHexString(randomNumber);
    }
    
}