using Microsoft.EntityFrameworkCore;
using WebApplicationAPM.Models.Entities;

namespace WebApplicationAPM.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
