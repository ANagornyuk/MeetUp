namespace MeetUp.Core.Models;

public class LoginModel
{
    public string Name { get; set; }
    public string Password { get; set; }
    public string? Role { get; set; }
}