using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace EF_Core_Practice_09_09_ShopProduct
{
    public partial class ShopDBContext : DbContext
    {
        public ShopDBContext()
        {

        }
        public ShopDBContext(DbContextOptions<ShopDBContext> options) : base(options)
        {

        }


        public virtual DbSet<Shop> Shops { get; set; }
        public virtual DbSet<Product> Products { get; set; }

        public virtual DbSet<ShopProduct> ShopProducts { get; set; }

        public virtual DbSet<ProductAddition> ProductAdditions { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=WIN-UKQRC56FDU3;Database=ShopEFCore;Trusted_Connection=True;TrustServerCertificate=True;");

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.Entity<Shop>(entity =>
            {
                
                entity.HasKey(e => e.Id).HasName("PK__ShopsId");
                entity.Property(e => e.Id).HasColumnName("shops_id");

                entity.HasIndex(e => e.Name, "UQ__ShopsName").IsUnique();
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("shops_name")
                    .IsRequired();
            });


            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(p => p.Category)
                        .WithMany(c => c.Products)
                        .HasForeignKey(c => c.CategoryId)
                        .OnDelete(DeleteBehavior.NoAction); //1:N

                
                entity.HasKey(e => e.Id).HasName("PK__ProductId");
                entity.Property(e => e.Id).HasColumnName("products_id");

                entity.HasIndex(e => e.Name, "UQ__ProductName").IsUnique();
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("products_name")
                    .IsRequired();

                entity.HasCheckConstraint("CC__Price", "[products_price] > 0");
                entity.Property(e => e.Price)
                    .HasDefaultValue(0m)
                    .HasColumnType("money")
                    .HasColumnName("products_price");

            });


            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK__CategoryId");
                entity.Property(e => e.Id).HasColumnName("categories_id");

                entity.HasIndex(e => e.Name, "UQ__CategoryName").IsUnique();
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("categories_name")
                    .IsRequired();

            });


            modelBuilder.Entity<ProductAddition>(entity =>
            {
                entity.HasOne(pa => pa.Product).WithOne(p => p.ProductAddition).HasForeignKey<ProductAddition>(p => p.ProductId); //1:1

                entity.HasIndex(e => e.ProductId).IsUnique(); // гарант 1:1

                entity.HasKey(e => e.Id).HasName("PK__ProductAdditionId");
                entity.Property(e => e.Id).HasColumnName("productAdditions_id");

                entity.Property(e => e.Description).HasColumnName("productAdditions_descriptions");

                entity.Property(e => e.Picture).HasColumnName("productAdditions_pictures");
            });


            modelBuilder.Entity<ShopProduct>(entity =>
            {
                entity.HasKey(t => new { t.ShopId, t.ProductId });

                entity.HasOne(s => s.Shop).WithMany(sp => sp.ShopProducts).HasForeignKey(s => s.ShopId); //N:N

                entity.HasOne(p => p.Product).WithMany(sp => sp.ShopProducts).HasForeignKey(p => p.ProductId); 
            });
        

            OnModelCreatingPartial(modelBuilder);
        }
        
        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}

