using Microsoft.EntityFrameworkCore;
using Repository_Pattern_School.Model;

namespace Repository_Pattern_School.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
            
        }

        public DbSet<StudentModel> students { get; set; }
    }
}
