using TourFirm.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace TourFirm.Data
{

    public class TourFirmContext : DbContext
    {
        public TourFirmContext(DbContextOptions<TourFirmContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Tour> Tours { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new TourConfiguration());
            modelBuilder.ApplyConfiguration(new ClientConfiguration());
            modelBuilder.ApplyConfiguration(new OrderConfiguration());
            modelBuilder.ApplyConfiguration(new OrderItemConfiguration());
            
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderIdFk)
                .OnDelete(DeleteBehavior.Cascade);
                
            modelBuilder.Entity<Tour>()
                .HasMany(t => t.OrderItems)
                .WithOne(oi => oi.Tour)
                .HasForeignKey(oi => oi.TourIdFk)
                .OnDelete(DeleteBehavior.Restrict);

            base.OnModelCreating(modelBuilder);
        }
    }

    public class TourConfiguration : IEntityTypeConfiguration<Tour>
    {
        public void Configure(EntityTypeBuilder<Tour> builder)
        {
            builder.ToTable("tours");

            builder.HasKey(t => t.TourId);
            builder.Property(t => t.TourId).HasColumnName("tour_id").ValueGeneratedOnAdd();
            
            builder.Property(t => t.TourName).HasColumnName("tour_name").HasMaxLength(255).IsRequired();
            builder.HasIndex(t => t.TourName).IsUnique(); // UNIQUE
            
            builder.Property(t => t.Description).HasColumnName("description").HasColumnType("nvarchar(max)");
            builder.Property(t => t.BasePrice).HasColumnName("base_price").HasColumnType("decimal(10, 2)").IsRequired();
        }
    }

    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("clients");

            builder.HasKey(c => c.ClientId);
            builder.Property(c => c.ClientId).HasColumnName("client_id").ValueGeneratedOnAdd();
            
            builder.Property(c => c.LastName).HasColumnName("last_name").HasMaxLength(100).IsRequired();
            builder.Property(c => c.FirstName).HasColumnName("first_name").HasMaxLength(100).IsRequired();
            builder.Property(c => c.Patronymic).HasColumnName("patronymic").HasMaxLength(100);
            
            builder.Property(c => c.Phone).HasColumnName("phone").HasMaxLength(20).IsRequired();
            builder.HasIndex(c => c.Phone).IsUnique(); // UNIQUE
            
            builder.Property(c => c.Address).HasColumnName("address").HasMaxLength(255);
        }
    }

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("orders");

            builder.HasKey(o => o.OrderId);
            builder.Property(o => o.OrderId).HasColumnName("order_id").ValueGeneratedOnAdd();
            
            builder.Property(o => o.ClientIdFk).HasColumnName("client_id_fk").IsRequired();
            builder.Property(o => o.OrderDate).HasColumnName("order_date").HasColumnType("date").IsRequired();

            builder.HasOne(o => o.Client)
                   .WithMany(c => c.Orders)
                   .HasForeignKey(o => o.ClientIdFk)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("order_items");

            builder.HasKey(oi => oi.OrderItemId);
            builder.Property(oi => oi.OrderItemId).HasColumnName("order_item_id").ValueGeneratedOnAdd();

            builder.Property(oi => oi.OrderIdFk).HasColumnName("order_id_fk").IsRequired();
            builder.Property(oi => oi.TourIdFk).HasColumnName("tour_id_fk").IsRequired();
            
            builder.Property(oi => oi.TripDate).HasColumnName("trip_date").HasColumnType("date").IsRequired();
            builder.Property(oi => oi.DurationDays).HasColumnName("duration_days").IsRequired();
            builder.Property(oi => oi.Quantity).HasColumnName("quantity").IsRequired().HasDefaultValue(1);
            builder.Property(oi => oi.PriceAtOrder).HasColumnName("price_at_order").HasColumnType("decimal(10, 2)").IsRequired();
            builder.Property(oi => oi.DiscountPercentage).HasColumnName("discount_percentage").HasColumnType("decimal(5, 2)").HasDefaultValue(0.00).IsRequired();
            
            builder.HasOne(oi => oi.Order)
                   .WithMany(o => o.OrderItems)
                   .HasForeignKey(oi => oi.OrderIdFk);

            builder.HasOne(oi => oi.Tour)
                   .WithMany(t => t.OrderItems)
                   .HasForeignKey(oi => oi.TourIdFk);
        }
    }
}