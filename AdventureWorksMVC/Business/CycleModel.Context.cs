using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Business
{
    public partial class CYCLE_STOREEntities : DbContext
    {
        public CYCLE_STOREEntities(DbContextOptions<CYCLE_STOREEntities> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ProductSubcategory> ProductSubcategories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.ProductID);
                entity.ToTable("Product");
            });

            modelBuilder.Entity<ProductCategory>(entity =>
            {
                entity.HasKey(e => e.ProductCategoryID);
                entity.ToTable("ProductCategory");
                entity.HasMany(e => e.ProductSubcategories)
                      .WithOne(e => e.ProductCategory)
                      .HasForeignKey(e => e.ProductCategoryID);
            });

            modelBuilder.Entity<ProductSubcategory>(entity =>
            {
                entity.HasKey(e => e.ProductSubcategoryID);
                entity.ToTable("ProductSubcategory");
            });
        }
    }
}
