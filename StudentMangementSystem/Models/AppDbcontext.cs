using Microsoft.EntityFrameworkCore;

namespace StudentMangementSystem.Models
{
    public class AppDbcontext: DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options)
            : base(options)
        {
            
        }
        public DbSet<StudentManagement> Students { get; set; }
        public DbSet<Login> Logins { get; set; }
    }
}
