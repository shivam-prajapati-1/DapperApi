using DapperApi.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace DapperApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }       
        
        public DbSet<Country> Countries { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<Customer> Customers { get; set; }



    }
}
