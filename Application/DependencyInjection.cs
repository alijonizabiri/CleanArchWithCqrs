using Application.Auth.Commands;
using Application.Auth.Handlers;
using Application.Auth.Validators;
using Application.Common.Results;
using Application.Email.Commands;
using Application.Email.Handlers;
using Application.Email.Validators;
using Application.Interfaces;
using Application.Students.Commands;
using Application.Students.DTOs;
using Application.Students.Handlers;
using Application.Students.Queries;
using Application.Students.Validators;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        // Register application services here
        services.AddScoped<ICommandHandler<StudentsGetQuery, Result<List<StudentGetDto>>>, StudentsGetQueryHandler>();
        services.AddScoped<ICommandHandler<StudentCreateCommand, Result<string>>, StudentCreateCommandHandler>();
        services.AddScoped<ICommandHandler<StudentUpdateCommand, Result<string>>, StudentUpdateCommandHandler>();
        services.AddScoped<ICommandHandler<StudentDeleteCommand, Result<string>>, StudentDeleteCommandHandler>();
        services.AddScoped<ICommandHandler<LoginCommand, Result<string>>, LoginCommandHandler>();
        services.AddScoped<ICommandHandler<RegisterCommand, Result<string>>, RegisterCommandHandler>();
        services.AddScoped<ICommandHandler<SendEmailCommand, Result<string>>, SendEmailCommandHandler>();
        services.AddScoped<ICommandHandler<RequestResetPasswordCommand, Result<string>>, RequestResetPasswordCommandHandler>();
        services.AddScoped<ICommandHandler<VerifyCodeCommand, Result<string>>, VerifyCodeCommandHandler>();
        services.AddScoped<ICommandHandler<ResetPasswordCommand, Result<string>>, ResetPasswordCommandHandler>();
        
        //validators
        services.AddScoped<IValidator<StudentCreateCommand>, CreateStudentValidator>();
        services.AddScoped<IValidator<StudentUpdateCommand>, UpdateStudentValidator>();
        services.AddScoped<IValidator<LoginCommand>, LoginValidator>();
        services.AddScoped<IValidator<RegisterCommand>, RegisterValidator>();
        services.AddScoped<IValidator<SendEmailCommand>, SendEmailValidator>();
        services.AddScoped<IValidator<RequestResetPasswordCommand>, RequestResetPasswordValidator>();
        services.AddScoped<IValidator<VerifyCodeCommand>, VerifyCodeCommandValidator>();
        services.AddScoped<IValidator<ResetPasswordCommand>, ResetPasswordCommandValidator>();
    }
}
