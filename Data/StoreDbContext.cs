using Lab3._1.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab3._1.Data;

public class StoreDbContext : DbContext
{
	public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options) { }

	public DbSet<Product> Products => Set<Product>();
	public DbSet<OrderEntity> Orders => Set<OrderEntity>();
	public DbSet<OrderLineEntity> OrderLines => Set<OrderLineEntity>();

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		// Configure Product entity
		modelBuilder.Entity<Product>(entity =>
		{
			entity.HasKey(e => e.ProductId);
			entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
			entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
			entity.Property(e => e.Description).HasMaxLength(500);
			entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
			entity.Property(e => e.ImagePath).HasMaxLength(500);
		});

		// Configure OrderEntity
		modelBuilder.Entity<OrderEntity>(entity =>
		{
			entity.HasKey(e => e.OrderId);
			entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
			entity.Property(e => e.Line1).IsRequired().HasMaxLength(200);
			entity.Property(e => e.Line2).HasMaxLength(200);
			entity.Property(e => e.Line3).HasMaxLength(200);
			entity.Property(e => e.City).IsRequired().HasMaxLength(100);
			entity.Property(e => e.Country).IsRequired().HasMaxLength(100);
			entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
			entity.HasMany(e => e.Lines)
				.WithOne(l => l.Order)
				.HasForeignKey(l => l.OrderId)
				.OnDelete(DeleteBehavior.Cascade);
		});

		// Configure OrderLineEntity
		modelBuilder.Entity<OrderLineEntity>(entity =>
		{
			entity.HasKey(e => e.OrderLineId);
			entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
			entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
			entity.Property(e => e.LineTotal).HasColumnType("decimal(18,2)");
		});
	}
}


