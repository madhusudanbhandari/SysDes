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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u=>u.Email)
            .IsUnique();
        
        modelBuilder.Entity<Product>()
            .HasOne(p=>p.Category)
            .WithMany()
            .HasForeignKey(p=>p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
