using System.Text.Json.Serialization;
using Application.Common.Results;
using Application.Interfaces;

namespace Application.Students.Commands;

public class StudentUpdateCommand : ICommand<Result<string>>
{
    [JsonIgnore]
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime DateOfBirth { get; set; }
}
