namespace Domain.Entities;

public class Student
{
    public int UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
    
    // navigations
    public User User { get; set; } = null!;
}
