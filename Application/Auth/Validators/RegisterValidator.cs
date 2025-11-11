using Application.Auth.Commands;
using Application.Common.Validations;
using Application.Interfaces;

namespace Application.Auth.Validators;

public class RegisterValidator : IValidator<RegisterCommand>
{
    public ValidationResult Validate(RegisterCommand instance)
    {
        var validationResult = new ValidationResult();

        if (string.IsNullOrWhiteSpace(instance.FirstName))
            validationResult.AddError("First name is required.");
        
        if (string.IsNullOrWhiteSpace(instance.Email))
            validationResult.AddError("Email is required.");
        
        if (!instance.Email.Contains('@'))
            validationResult.AddError("Email is not in correct format.");
        
        if (string.IsNullOrWhiteSpace(instance.Password))
            validationResult.AddError("Password is required.");

        if (instance.Password != instance.ConfirmPassword)
            validationResult.AddError("Password and confirm password do not match.");
        
        return validationResult;
    }
}
