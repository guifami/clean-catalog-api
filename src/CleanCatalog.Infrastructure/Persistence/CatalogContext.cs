using CleanCatalog.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CleanCatalog.Infrastructure.Persistence;

/// <summary>The catalog and the tables of ASP.NET Core Identity.</summary>
public sealed class CatalogContext(DbContextOptions<CatalogContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Category>(category =>
        {
            category.Property(value => value.Name).HasMaxLength(Category.MaximumNameLength);
            category.HasData(
                new { Id = 1, Name = "Material Escolar" },
                new { Id = 2, Name = "Eletrônicos" },
                new { Id = 3, Name = "Acessórios" });
        });

        builder.Entity<Product>(product =>
        {
            product.Property(value => value.Name).HasMaxLength(Product.MaximumNameLength);
            product.Property(value => value.Description).HasMaxLength(Product.MaximumDescriptionLength);
            product.Property(value => value.Price).HasPrecision(10, 2);
            product.Property(value => value.Image).HasMaxLength(Product.MaximumImageLength);
            // Without this, removing a category would silently remove its products.
            product.HasOne(value => value.Category).WithMany().OnDelete(DeleteBehavior.Restrict);
            product.HasData(
                new
                {
                    Id = 1,
                    Name = "Caderno espiral",
                    Description = "Caderno espiral 100 folhas",
                    Price = 7.45m,
                    Stock = 50,
                    Image = "caderno.svg",
                    CategoryId = 1,
                },
                new
                {
                    Id = 2,
                    Name = "Estojo escolar",
                    Description = "Estojo escolar cinza",
                    Price = 5.65m,
                    Stock = 70,
                    Image = "estojo.svg",
                    CategoryId = 1,
                },
                new
                {
                    Id = 3,
                    Name = "Borracha escolar",
                    Description = "Borracha branca pequena",
                    Price = 3.25m,
                    Stock = 80,
                    Image = "borracha.svg",
                    CategoryId = 1,
                },
                new
                {
                    Id = 4,
                    Name = "Calculadora escolar",
                    Description = "Calculadora simples",
                    Price = 15.39m,
                    Stock = 20,
                    Image = "calculadora.svg",
                    CategoryId = 2,
                });
        });
    }
}
