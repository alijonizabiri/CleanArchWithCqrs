using Application.Common.Results;
using Application.Interfaces;
using Application.Students.Commands;
using Application.Students.Mappers;
using Domain.Interfaces;

namespace Application.Students.Handlers;

public class StudentUpdateCommandHandler(
    IStudentRepository studentRepository,
    IUnitOfWork unitOfWork,
    IValidator<StudentUpdateCommand> validator) 
    : ICommandHandler<StudentUpdateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(StudentUpdateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            return Result<string>.Fail(string.Join(";", validationResult.Errors.Select(s => s)), ErrorType.Validation);
        }
        
        var student = await studentRepository.GetByIdAsync(command.Id);
        if (student == null)
        {
            return Result<string>.Fail("Student not found.", ErrorType.NotFound);
        }
        
        command.MapFrom(student);

        await studentRepository.UpdateAsync(student);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Student updated successfully.");
    }
}
