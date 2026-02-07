using Microsoft.EntityFrameworkCore;
using MIDTERM_Q3.Models;

namespace MIDTERM_Q3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
    }
}
