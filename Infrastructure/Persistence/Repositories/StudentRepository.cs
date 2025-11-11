using Domain.Entities;
using Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class StudentRepository(ApplicationDbContext context) : IStudentRepository
{
    public async Task<IEnumerable<Student>> GetAllAsync()
    {
        return await context.Students.ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await context.Students.FindAsync(id);
    }

    public async Task CreateAsync(Student student)
    {
        await context.Students.AddAsync(student);
    }

    public Task UpdateAsync(Student student)
    {
        context.Students.Update(student);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Student student)
    {
        context.Students.Remove(student);
        return Task.CompletedTask;
    }
}
