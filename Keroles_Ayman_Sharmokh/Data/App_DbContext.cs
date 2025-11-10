using Keroles_Ayman_Sharmokh.Models;
using Microsoft.EntityFrameworkCore;



namespace Keroles_Ayman_Sharmokh.Data
{
    public class App_DbContext : DbContext
    {
        public App_DbContext(DbContextOptions<App_DbContext>options):base(options) 
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Taask> Tasks { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Taask>()
                .HasOne(t => t.Employee)
                .WithMany(e => e.Tasks)
                .HasForeignKey(t => t.Employee_Id)
                .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
