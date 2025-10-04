using Assignment_19_CrudUsing_EntityFramework.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeCRUDApp.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.EmployeeId)
                .IsUnique(); // Ensures same EmployeeId is not allowed
        }
    }
}
