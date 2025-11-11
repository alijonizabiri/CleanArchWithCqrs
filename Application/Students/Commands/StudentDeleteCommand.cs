using Application.Common.Results;
using Application.Interfaces;

namespace Application.Students.Commands;

public class StudentDeleteCommand(int id) : ICommand<Result<string>>
{
    public int Id { get; set; } = id;
}
