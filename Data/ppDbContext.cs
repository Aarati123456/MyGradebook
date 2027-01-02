using Microsoft.EntityFrameworkCore;
using MyGradebook.Components.Pages.Models;

namespace MyGradebook.Data
{
    public class ppDbContext : DbContext
    {
        public ppDbContext(DbContextOptions<ppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Assessment> Assessments { get; set; } = null!;
    }
}