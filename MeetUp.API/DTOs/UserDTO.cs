namespace MeetUp.API.DTOs;

public class UserDTO
{
    public long Id { get; set; }
    public string Name { get; set; }
    // public Roles Role { get; set; }
    public string Role { get; set; } = "user";
}