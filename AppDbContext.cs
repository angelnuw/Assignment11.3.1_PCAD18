using Assignment11._3._1.Models;
using Microsoft.EntityFrameworkCore;

namespace Assignment11._3._1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }
        public DbSet<Book> Books => Set<Book>();
    }
}
