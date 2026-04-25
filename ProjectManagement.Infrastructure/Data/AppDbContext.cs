using Microsoft.EntityFrameworkCore;
using ProjectManagement.Domain.Entities;

namespace ProjectManagement.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Project> Projects => Set<Project>();
        public DbSet<EmployeeProjectLog> EmployeeProjectLogs => Set<EmployeeProjectLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Project>()
                .HasKey(x => x.ProjectId);

           
            modelBuilder.Entity<EmployeeProjectLog>()
                .HasKey(x => x.LogId);

            
            modelBuilder.Entity<Project>()
                .HasMany(x => x.Logs)
                .WithOne(x => x.Project)
                .HasForeignKey(x => x.ProjectId);

            
            modelBuilder.Entity<EmployeeProjectLog>()
                .Property(x => x.HoursLogged)
                .HasPrecision(18, 2);
        }
    }
}