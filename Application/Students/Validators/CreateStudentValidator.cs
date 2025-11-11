using Application.Common.Validations;
using Application.Interfaces;
using Application.Students.Commands;

namespace Application.Students.Validators;

public class CreateStudentValidator : IValidator<StudentCreateCommand>
{
    public ValidationResult Validate(StudentCreateCommand instance)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.FirstName))
            result.AddError("First name is required");

        return result;
    }
}
