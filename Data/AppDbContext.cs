using Microsoft.EntityFrameworkCore;
using StudentRecordsAPI.Models;

namespace StudentRecordsAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
           : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}