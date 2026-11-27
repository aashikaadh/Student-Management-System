using Microsoft.EntityFrameworkCore;
using Vedas_College.Models;

namespace Vedas_College.Service
{
    public class StudentAppDbContext:DbContext
    {
        public StudentAppDbContext(DbContextOptions<StudentAppDbContext> options)
           : base(options) { }
        public DbSet<StudentModel> Student { get; set; } = default;
    }
}
