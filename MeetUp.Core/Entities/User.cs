namespace MeetUp.Core.Entities;

public class User
{
    public long Id { get; set; }
    public string Name { get; set; }
    // public Roles Role { get; set; }
    public string Role { get; set; } = "user";
}