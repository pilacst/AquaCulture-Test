using AquaCulture.CreativeSoftware.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AquaCulture.CreativeSoftware.Infra
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
            base(options)
        {
        }

        public DbSet<FishFarm> FishFarm { get; set; }

        public DbSet<Worker> Worker { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<FishFarm>().ToTable("FishFarm").HasKey(k => k.Id);

            builder.Entity<Worker>().ToTable("Worker").HasKey(k => k.Id);

            builder.Entity<FishFarm>()
                .HasMany(p => p.Workers);

            builder.Entity<Worker>()
                .HasOne(p => p.FishFarm);
        }
    }
}
