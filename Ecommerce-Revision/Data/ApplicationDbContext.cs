
using Ecommerce_Revision.Models;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce_Revision.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Entity DbSets
    public DbSet<Customer> Customers { get; set; }

    public DbSet<Address> Addresses { get; set; }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Product> Products { get; set; }

    public DbSet<Cart> Carts { get; set; }

    public DbSet<CartItem> CartItems { get; set; }

    public DbSet<Order> Orders { get; set; }

    public DbSet<OrderItem> OrderItems { get; set; }

    public DbSet<Payment> Payments { get; set; }

    public DbSet<Shipment> Shipments { get; set; }

    public DbSet<Inventory> Inventories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Customer configuration
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(c => c.CustomerId);

            entity.Property(c => c.FullName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasIndex(c => c.Email)
                .IsUnique();

            entity.Property(c => c.PasswordHash)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(c => c.Role)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Customer");

            entity.Property(c => c.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            entity.Property(c => c.PhoneNumber)
                .HasMaxLength(20);
        });

        // Address configuration
        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(a => a.AddressId);

            entity.Property(a => a.AddressLine)
                .IsRequired()
                .HasMaxLength(250);

            entity.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.State)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(a => a.PostalCode)
                .IsRequired()
                .HasMaxLength(15);

            entity.Property(a => a.Country)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasOne(a => a.Customer)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Category configuration
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.CategoryId);

            entity.Property(c => c.CategoryName)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(c => c.CategoryName)
                .IsUnique();

            entity.Property(c => c.Description)
                .HasMaxLength(500);

            entity.Property(c => c.IsActive)
                .HasDefaultValue(true);
        });

        // Product configuration
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.ProductId);

            entity.Property(p => p.ProductName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(p => p.Description)
                .HasMaxLength(1000);

            entity.Property(p => p.Price)
                .HasPrecision(18, 2);

            entity.Property(p => p.IsActive)
                .HasDefaultValue(true);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Products_Price",
                    "[Price] > 0");

                t.HasCheckConstraint(
                    "CK_Products_StockQuantity",
                    "[StockQuantity] >= 0");
            });
            // Inventory configuration
            modelBuilder.Entity<Inventory>(entity =>
            {
                entity.HasKey(i => i.ProductId);

                entity.Property(i => i.QuantityAvailable)
                    .IsRequired();

                entity.Property(i => i.LastUpdated)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Inventories_QuantityAvailable",
                        "[QuantityAvailable] >= 0");
                });

                entity.HasOne(i => i.Product)
                    .WithOne(p => p.Inventory)
                    .HasForeignKey<Inventory>(i => i.ProductId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Indexes for catalogue search, sorting and filtering
            entity.HasIndex(p => p.ProductName);

            entity.HasIndex(p => p.Price);

            entity.HasIndex(p => new
            {
                p.IsActive,
                p.CategoryId,
                p.Price
            });
            entity.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Cart configuration
        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.CartId);

            entity.HasIndex(c => c.CustomerId)
                .IsUnique();

            entity.HasOne(c => c.Customer)
                .WithOne(c => c.Cart)
                .HasForeignKey<Cart>(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // CartItem configuration
        modelBuilder.Entity<CartItem>(entity =>
        {
            entity.HasKey(ci => ci.CartItemId);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_CartItems_Quantity",
                    "[Quantity] > 0");
            });

            entity.HasIndex(ci => new
            {
                ci.CartId,
                ci.ProductId
            }).IsUnique();

            entity.HasOne(ci => ci.Cart)
                .WithMany(c => c.CartItems)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(ci => ci.Product)
                .WithMany(p => p.CartItems)
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.OrderId);

            entity.Property(o => o.TotalAmount)
                .HasPrecision(18, 2);

            entity.Property(o => o.OrderStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Orders_TotalAmount",
                    "[TotalAmount] >= 0");

                t.HasCheckConstraint(
                    "CK_Orders_OrderStatus",
                    "[OrderStatus] IN ('Pending', 'Confirmed', 'Shipped', 'Delivered', 'Cancelled')");
            });

            entity.HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(o => o.ShippingAddress)
                .WithMany(a => a.Orders)
                .HasForeignKey(o => o.AddressId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // OrderItem configuration
        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.OrderItemId);

            entity.Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_OrderItems_Quantity",
                    "[Quantity] > 0");

                t.HasCheckConstraint(
                    "CK_OrderItems_UnitPrice",
                    "[UnitPrice] >= 0");
            });

            entity.HasIndex(oi => new
            {
                oi.OrderId,
                oi.ProductId
            }).IsUnique();

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(p => p.PaymentId);

            entity.HasIndex(p => p.OrderId)
                .IsUnique();

            entity.Property(p => p.Amount)
                .HasPrecision(18, 2);

            entity.Property(p => p.PaymentMethod)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.Property(p => p.PaymentStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Payments_Amount",
                    "[Amount] > 0");

                t.HasCheckConstraint(
                    "CK_Payments_Method",
                    "[PaymentMethod] IN ('Card', 'UPI', 'NetBanking', 'CashOnDelivery')");

                t.HasCheckConstraint(
                    "CK_Payments_Status",
                    "[PaymentStatus] IN ('Pending', 'Successful', 'Failed', 'Refunded')");
            });

            entity.HasOne(p => p.Order)
                .WithOne(o => o.Payment)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Shipment configuration
        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(s => s.ShipmentId);

            entity.HasIndex(s => s.OrderId)
                .IsUnique();

            entity.HasIndex(s => s.TrackingNumber)
                .IsUnique()
                .HasFilter("[TrackingNumber] IS NOT NULL");

            entity.Property(s => s.TrackingNumber)
                .HasMaxLength(100);

            entity.Property(s => s.ShipmentStatus)
                .HasConversion<string>()
                .HasMaxLength(30);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Shipments_Status",
                    "[ShipmentStatus] IN ('Pending', 'Dispatched', 'InTransit', 'Delivered', 'Returned')");
            });

            entity.HasOne(s => s.Order)
                .WithOne(o => o.Shipment)
                .HasForeignKey<Shipment>(s => s.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
