using gymmanagement.DAL.Date.configuration;
using gymmanagement.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
namespace gymmanagement.DAL.Date.DbcontextS

{
    public class Dbcontext_gym : DbContext
    {


        public Dbcontext_gym(DbContextOptions<Dbcontext_gym> options):base(options)
        
        { 
        
        
        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer(connectionString: "Server=.;Database=GymDB;Trusted_Connection=True;TrustServerCertificate=True;");
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfiguration<plan>(configuration: new plan_configuratoin());
            modelBuilder.ApplyConfigurationsFromAssembly (Assembly.GetExecutingAssembly());
        }

        public DbSet<plan>plans { get; set; }
        public DbSet< Trainer>Ttrainers { get; set; }
        public DbSet<Member> Member { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<HealthRecord> HealthRecord { get; set; }
        public DbSet<Membership> Membership { get; set; }
        public DbSet<Booking> Booking { get; set; }
    }
}
