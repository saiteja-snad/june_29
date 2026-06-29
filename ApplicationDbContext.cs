using Microsoft.EntityFrameworkCore;
using SNAD_Developers_Employee_Management.Models;

namespace SNAD_Developers_Employee_Management.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
    }
}
