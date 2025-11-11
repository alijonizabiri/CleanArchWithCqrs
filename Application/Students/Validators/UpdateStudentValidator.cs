using Application.Common.Validations;
using Application.Interfaces;
using Application.Students.Commands;

namespace Application.Students.Validators;

public class UpdateStudentValidator : IValidator<StudentUpdateCommand>
{
    public ValidationResult Validate(StudentUpdateCommand instance)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.FirstName))
            result.AddError("First name is required");

        return result;
    }
}
