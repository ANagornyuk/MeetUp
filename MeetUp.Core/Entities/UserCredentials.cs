namespace MeetUp.Core.Entities;

public class UserCredentials
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public string PasswordHash { get; set; } = null!;
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpires { get; set; }
    
    public User User { get; set; }

}