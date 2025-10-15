using Microsoft.EntityFrameworkCore;
using MoshaverApp.Models;

namespace MoshaverApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(b =>
            {
                b.Property(u => u.FullName).HasMaxLength(100).IsRequired();
                b.Property(u => u.Email).HasMaxLength(100).IsRequired();
            });
            base.OnModelCreating(modelBuilder);
        }
    }
}
