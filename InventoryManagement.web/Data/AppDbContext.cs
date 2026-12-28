namespace InventoryManagement.web.Data;

using InventoryManagement.web.Models;
using Microsoft.EntityFrameworkCore;


public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users{get;set;}
    public DbSet<Product> Products{get;set;}
    public DbSet<Category> Categories{get;set;}
    public DbSet<Transaction> Transactions{get;set;}
    public DbSet<Purchase> Purchases{get;set;}

    public DbSet<Cart> Carts{get;set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u=>u.Email)
            .IsUnique();
        
        modelBuilder.Entity<Product>()
            .HasOne(p=>p.Category)
            .WithMany(c=>c.Products)
            .HasForeignKey(p=>p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasOne(p=>p.Owner)
            .WithMany(u=>u.Products)
            .HasForeignKey(p=>p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<Purchase>()
            .HasOne(p=>p.Customer)
            .WithMany(u=>u.Purchases)
            .HasForeignKey(p=>p.CustmerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<User>()
        .Property(u => u.Role)
        .HasDefaultValue(UserRole.Customer);
    }
}
