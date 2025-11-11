using Application.Common.Results;
using Application.Interfaces;
using Application.Students.Commands;
using Domain.Interfaces;

namespace Application.Students.Handlers;

public class StudentDeleteCommandHandler(IStudentRepository studentRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<StudentDeleteCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(StudentDeleteCommand command)
    {
        var student = await studentRepository.GetByIdAsync(command.Id);
        if (student == null)
        {
            return Result<string>.Fail("Student not found.", ErrorType.NotFound);
        }

        await studentRepository.DeleteAsync(student);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Student deleted successfully.");
    }
}
