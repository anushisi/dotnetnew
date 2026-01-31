using Microsoft.EntityFrameworkCore;
using newcrudApp.Models;

namespace newcrudApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<StudentRegister> Students { get; set; }
    }
}
