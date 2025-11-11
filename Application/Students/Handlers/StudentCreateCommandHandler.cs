using Application.Common.Results;
using Application.Interfaces;
using Application.Students.Commands;
using Application.Students.Mappers;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Students.Handlers;

public class StudentCreateCommandHandler(
    IStudentRepository studentRepository,
    IUnitOfWork unitOfWork,
    IValidator<StudentCreateCommand> validator) 
    : ICommandHandler<StudentCreateCommand, Result<string>>
{
    public async Task<Result<string>> HandleAsync(StudentCreateCommand command)
    {
        var validationResult = validator.Validate(command);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e));
            return Result<string>.Fail(errors, ErrorType.Validation);
        }

        var student = command.ToEntity();

        await studentRepository.CreateAsync(student);
        await unitOfWork.SaveChangesAsync();
        
        return Result<string>.Ok(null, "Student created successfully.");
    }
}
