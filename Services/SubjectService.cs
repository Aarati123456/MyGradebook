using Microsoft.EntityFrameworkCore;
using MyGradebook.Data;
using MyGradebook.Models;

namespace MyGradebook.Services;

public class SubjectService
{
    private readonly IDbContextFactory<AppDbContext> _dbFactory;

    public SubjectService(IDbContextFactory<AppDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<Subject>> GetSubjectsAsync()
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        return await db.Subjects
            .OrderBy(s => s.SubjectName)
            .ToListAsync();
    }

    public async Task AddSubjectAsync(Subject subject)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        db.Subjects.Add(subject);
        await db.SaveChangesAsync();
    }

    public async Task UpdateSubjectAsync(Subject subject)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        db.Subjects.Update(subject);
        await db.SaveChangesAsync();
    }

    public async Task DeleteSubjectAsync(int id)
    {
        using var db = await _dbFactory.CreateDbContextAsync();

        var subject = await db.Subjects.FindAsync(id);

        if (subject != null)
        {
            db.Subjects.Remove(subject);
            await db.SaveChangesAsync();
        }
    }
}