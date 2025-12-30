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
        public DbSet<UserPhone> UserPhones { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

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
                .Property(sp => sp.CreateDate)
                .HasColumnType("timestamptz")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            modelBuilder.Entity<SalePost>()
                .HasOne(sp => sp.Category)
                .WithMany()
                .HasForeignKey(sp => sp.CategoryId);

            modelBuilder.Entity<SalePostImage>()
                .HasOne(spi => spi.SalePost)
                .WithMany(sp => sp.Images)
                .HasForeignKey(spi => spi.SalePostId);

            modelBuilder.Entity<UserPhone>()
                .HasKey(up => up.Id);

            modelBuilder.Entity<UserPhone>()
                .HasOne(up => up.User)
                .WithMany(u => u.Phones)
                .HasForeignKey(up => up.UserId);

            modelBuilder.Entity<Favorite>()
                .HasKey(f => f.Id);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.SalePost)
                .WithMany(sp => sp.Favorites)
                .HasForeignKey(f => f.PostId);

            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.PostId })
                .IsUnique();
        }
    }
}
