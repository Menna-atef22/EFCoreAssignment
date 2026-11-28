using ECommerceSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerceSystem.Data;

public class AppDbContext : DbContext
{
	public DbSet<Category> Categories => Set<Category>();
	public DbSet<Product> Products => Set<Product>();
	public DbSet<Customer> Customers => Set<Customer>();
	public DbSet<Order> Orders => Set<Order>();
	public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		=> optionsBuilder.UseSqlServer(
			@"Server=(localdb)\MSSQLLocalDB;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True");

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.Entity<Product>()
			.Property(p => p.Price).HasPrecision(18, 2);

		// One-to-Many: Category -> Product
		modelBuilder.Entity<Category>()
			.HasMany(c => c.Products)
			.WithOne(p => p.Category)
			.HasForeignKey(p => p.CategoryId);

		// One-to-Many: Customer -> Order
		modelBuilder.Entity<Customer>()
			.HasMany(c => c.Orders)
			.WithOne(o => o.Customer)
			.HasForeignKey(o => o.CustomerId);

		// Many-to-Many: Order <-> Product through OrderDetail
		modelBuilder.Entity<OrderDetail>()
			.HasKey(od => new { od.OrderId, od.ProductId });

		modelBuilder.Entity<OrderDetail>()
			.HasOne(od => od.Order)
			.WithMany(o => o.OrderDetails)
			.HasForeignKey(od => od.OrderId);

		modelBuilder.Entity<OrderDetail>()
			.HasOne(od => od.Product)
			.WithMany(p => p.OrderDetails)
			.HasForeignKey(od => od.ProductId);
	}
}
