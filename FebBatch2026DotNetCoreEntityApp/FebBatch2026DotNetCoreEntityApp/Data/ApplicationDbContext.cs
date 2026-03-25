using FebBatch2026DotNetCoreEntityApp.Models;
using Microsoft.EntityFrameworkCore;

namespace FebBatch2026DotNetCoreEntityApp.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Employee> emps { get; set; }
        public DbSet<Manager> managers { get; set; }

        public DbSet<EmpDTO> empdto { get; set; }
    }
}
