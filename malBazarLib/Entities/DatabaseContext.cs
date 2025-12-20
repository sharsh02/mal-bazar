using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace malBazarLib.Entities
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<SalePost> SalePosts { get; set; }
        public DbSet<SalePostImage> SalePostImages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("mal_bazar");

            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<SalePost>()
                .HasOne(sp => sp.User)
                .WithMany()
                .HasForeignKey(sp => sp.UserId);

            modelBuilder.Entity<SalePost>()
                .HasOne(sp => sp.Region)
                .WithMany()
                .HasForeignKey(sp => sp.RegionId);

            modelBuilder.Entity<SalePost>()
                .HasOne(sp => sp.Category)
                .WithMany()
                .HasForeignKey(sp => sp.CategoryId);

            modelBuilder.Entity<SalePostImage>()
                .HasOne(spi => spi.SalePost)
                .WithMany(sp => sp.Images)
                .HasForeignKey(spi => spi.SalePostId);
        }
    }
}
