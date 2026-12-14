namespace Frontend.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public Roles Role { get; set; }

    public enum Roles
    {
        Coach,
        Member,
        Admin
    }
}