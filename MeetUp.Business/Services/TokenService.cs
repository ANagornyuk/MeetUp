using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MeetUp.Business.Services;

public class TokenService
{

    public string GenerateToken(string username)
    {
        var key = Encoding.UTF8.GetBytes("mysupersecret_secretsecretsecretkey!123");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, username),
            // Add other claims like roles here
        };
        
        var jwt = new JwtSecurityToken(
            issuer: "MyAuthServer",
            audience: "MyAuthClient",
            claims: claims,
            expires: DateTime.UtcNow.Add(TimeSpan.FromMinutes(60)), // token valid for 60 minutes
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            );
            
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}