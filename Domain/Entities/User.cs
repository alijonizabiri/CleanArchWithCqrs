using Domain.Enums;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = null!;
    public Role Role { get; set; }
    public string PasswordHash { get; set; } = null!;
    
    // navigations
    public Student Student { get; set; } = null!;
}
