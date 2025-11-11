using Application.Common.Results;
using Application.Interfaces;

namespace Application.Students.Commands;

public class StudentCreateCommand : ICommand<Result<string>>
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}
