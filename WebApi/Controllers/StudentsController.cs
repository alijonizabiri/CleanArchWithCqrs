using Application.Common.Results;
using Application.Email.Commands;
using Application.Interfaces;
using Application.Students.Commands;
using Application.Students.DTOs;
using Application.Students.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/students")]
[Authorize]
public class StudentsController(
    ICommandHandler<StudentsGetQuery, Result<List<StudentGetDto>>> getStudentsHandler,
    ICommandHandler<StudentCreateCommand, Result<string>> createStudentHandler,
    ICommandHandler<StudentUpdateCommand, Result<string>> updateStudentHandler,
    ICommandHandler<StudentDeleteCommand, Result<string>> deleteStudentHandler,
    ICommandHandler<SendEmailCommand, Result<string>> sendEmailHandler)
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await getStudentsHandler.HandleAsync(new StudentsGetQuery());
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Data);
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(StudentCreateCommand command)
    {
        var result = await createStudentHandler.HandleAsync(command);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Created("", result.Message);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(int id, StudentUpdateCommand command)
    {
        command.Id = id;
        var result = await updateStudentHandler.HandleAsync(command);
        
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Message);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await deleteStudentHandler.HandleAsync(new StudentDeleteCommand(id));
        
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Ok(result.Message);
    }
    
    [HttpPost("send-email")]
    public async Task<IActionResult> SendEmailAsync(SendEmailCommand command)
    {
        var result = await sendEmailHandler.HandleAsync(command);
        if (!result.IsSuccess)
        {
            return HandleError(result);
        }

        return Created("", result.Message);
    }
    
    private IActionResult HandleError<T>(Result<T> result)
    {
        return result.ErrorType switch
        {
            ErrorType.NotFound => NotFound(new { error = result.Message }),
            ErrorType.Validation => BadRequest(new { error = result.Message }),
            ErrorType.Conflict => Conflict(new { error = result.Message }),
            ErrorType.Internal => StatusCode(500, new { error = result.Message }),
            _ => StatusCode(500, new { error = result.Message ?? "Unhandled error" })
        };
    }
}
