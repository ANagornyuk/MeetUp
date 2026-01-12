using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Meetup.Business;

public static class PasswordHelper
{
    public static bool VerifyPassword(string userCredentialsPasswordHash, string loginUserPassword, string passwordSalt)
    {
        var computedHash = HashPassword(loginUserPassword, passwordSalt);
        return computedHash.Equals(userCredentialsPasswordHash);
    }

    public static string HashPassword(string password, string salt)
    {
        var hashed = Convert.ToBase64String(KeyDerivation.Pbkdf2(
            password: password,
            salt: Convert.FromBase64String(salt),
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: 10000,
            numBytesRequested: 256 / 8));
        return hashed;
    }
    
    public static string CreateSalt(int length = 16)
    {
        var salt = new byte[128 / 8];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }
        return Convert.ToBase64String(salt);
    }
}