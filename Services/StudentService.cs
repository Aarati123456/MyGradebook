
using Microsoft.EntityFrameworkCore;
using MyGradebook.Data;
using MyGradebook.Models;

namespace MyGradebook.Services;

public class StudentService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public StudentService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Student>> GetStudentsAsync()
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        return await db.Students
            .OrderBy(s => s.FullName)
            .ToListAsync();
    }

    public async Task AddStudentAsync(Student student)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        db.Students.Add(student);
        await db.SaveChangesAsync();
    }

    public async Task UpdateStudentAsync(Student student)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        db.Students.Update(student);
        await db.SaveChangesAsync();
    }

    public async Task DeleteStudentAsync(int id)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        var student = await db.Students.FindAsync(id);

        if (student != null)
        {
            db.Students.Remove(student);
            await db.SaveChangesAsync();
        }
    }
}
