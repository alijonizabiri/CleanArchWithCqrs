using System.Collections;
using System.Globalization;
using Application.Auth.Commands;
using Application.Students.Commands;
using Application.Students.DTOs;
using Domain.Entities;

namespace Application.Students.Mappers;

public static class StudentMappers
{
    public static Student ToEntity(this StudentCreateCommand command)
    {
        return new Student
        {
            FirstName = command.FirstName,
            LastName = command.LastName,
            DateOfBirth = command.DateOfBirth,
        };
    }
    
    public static Student ToEntity(this RegisterCommand command, int userId)
    {
        return new Student
        {
            UserId = userId,
            FirstName = command.FirstName,
            LastName = command.LastName,
            DateOfBirth = command.DateOfBirth,
        };
    }

    public static StudentGetDto ToDto(this Student student)
    {
        return new StudentGetDto()
        {
            Id = student.UserId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
        };
    }
    
    public static List<StudentGetDto> ToDto(this IEnumerable<Student> students)
    {
        return students.Select(student => new StudentGetDto()
        {
            Id = student.UserId,
            FirstName = student.FirstName,
            LastName = student.LastName,
            DateOfBirth = student.DateOfBirth,
        }).ToList();
    }

    public static void MapFrom(this StudentUpdateCommand command, Student student)
    {
        student.FirstName = command.FirstName;
        student.LastName = command.LastName;
        student.DateOfBirth = command.DateOfBirth;
    }
}
