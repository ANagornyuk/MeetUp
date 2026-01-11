namespace MeetUp.Core.Entities;

public class UserCredentials
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string PasswordHash { get; set; } = null!;
    public string? RefreshToken { get; set; }
    public DateTime RefreshTokenExpires { get; set; }

}