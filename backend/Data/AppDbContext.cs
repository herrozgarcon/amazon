using amazon.Features.Carts.Models;
using amazon.Features.Categories.Models;
using amazon.Features.Products.Models;
using amazon.Features.Users.Models;
using Microsoft.EntityFrameworkCore;

namespace amazon.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // Database tables
    public DbSet<Users> Users { get; set; }
    public DbSet<Category> Categories { get; set; }
    
    public DbSet<Product> Products { get; set; }
    
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartItem> CartItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Users table configuration
        modelBuilder.Entity<Users>(entity =>
        {
            entity.ToTable("Users");

            entity.HasKey(u => u.UsersId);

            entity.Property(u => u.UsersId)
                .ValueGeneratedOnAdd();

            entity.Property(u => u.FullName)
                .HasColumnType("varchar(100)")
                .IsRequired();

            entity.Property(u => u.Email)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .HasColumnType("varchar(255)")
                .IsRequired();

            entity.Property(u => u.PhoneNumber)
                .HasColumnType("varchar(15)")
                .IsRequired(false);
            
            entity.Property(u => u.Role)
                .HasColumnType("varchar(20)")
                .HasDefaultValue("Customer")
                .IsRequired();

            entity.Property(u => u.IsActive)
                .HasColumnType("bit")
                .HasDefaultValue(true)
                .IsRequired();


            entity.Property(u => u.CreatedAt)
                .HasColumnType("datetime")
                .IsRequired();
        });

        modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Categories")
                    .HasKey(c => c.CategoryId);
             
                entity.Property(c => c.CategoryId)
                    .ValueGeneratedOnAdd();
                
                entity.Property(c=>c.Name)
                    .HasColumnType("varchar(100)")
                    .IsRequired();
                
                entity.Property(c => c.Description)
                    .HasColumnType("text")
                    .IsRequired(false);
            }
        );

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductId)
                .ValueGeneratedOnAdd();

            entity.Property(p => p.CategoryId)
                .IsRequired();

            entity.Property(p => p.Name)
                .HasColumnType("varchar(150)")
                .IsRequired();

            entity.Property(p => p.Description)
                .HasColumnType("text")
                .IsRequired(false);

            entity.Property(p => p.Price)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(p => p.StockQuantity)
                .IsRequired();

            entity.Property(p => p.ImageUrl)
                .HasColumnType("varchar(500)")
                .IsRequired(false);

            entity.HasOne<Category>()
                .WithMany()
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Cart configuration
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.CartId);

            entity.Property(c => c.CartId)
                .ValueGeneratedOnAdd();

            entity.Property(c => c.CreatedAt)
                .HasColumnType("datetime")
                .IsRequired();

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(c => c.UserId)
                .IsUnique();
        });

// CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.CartItemId);

            entity.Property(ci => ci.CartItemId)
                .ValueGeneratedOnAdd();

            entity.Property(ci => ci.Quantity)
                .IsRequired();

            entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}