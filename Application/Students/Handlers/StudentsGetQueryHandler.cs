using Application.Common.Results;
using Application.Interfaces;
using Application.Students.DTOs;
using Application.Students.Mappers;
using Application.Students.Queries;
using Domain.Interfaces;

namespace Application.Students.Handlers;

public class StudentsGetQueryHandler(IStudentRepository studentRepository) 
    : ICommandHandler<StudentsGetQuery, Result<List<StudentGetDto>>>
{
    public async Task<Result<List<StudentGetDto>>> HandleAsync(StudentsGetQuery command)
    {
        var students = await studentRepository.GetAllAsync();

        var items = students.ToDto();
        
        return Result<List<StudentGetDto>>.Ok(items);
    }
}
