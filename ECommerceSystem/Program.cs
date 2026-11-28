using ECommerceSystem.Data;
using ECommerceSystem.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();

// Use migrations if you created them, otherwise create the schema directly
if (db.Database.GetMigrations().Any()) db.Database.Migrate();
else db.Database.EnsureCreated();

// ---------- Seed data (only once) ----------
if (!db.Categories.Any())
{
	var laptop = new Product { Name = "Laptop", Price = 25000m };
	var phone = new Product { Name = "Phone", Price = 12000m };
	var novel = new Product { Name = "Novel", Price = 150m };

	var electronics = new Category { Name = "Electronics", Products = { laptop, phone } };
	var books = new Category { Name = "Books", Products = { novel } };

	var ahmed = new Customer { Name = "Ahmed Ali", Email = "ahmed@example.com" };
	var sara = new Customer { Name = "Sara Hassan", Email = "sara@example.com" };

	// Navigation properties let us build the whole graph in memory
	var order1 = new Order
	{
		OrderDate = DateTime.Now.AddDays(-2),
		Customer = ahmed,
		OrderDetails =
		{
			new OrderDetail { Product = laptop, Quantity = 1 },
			new OrderDetail { Product = novel, Quantity = 3 }
		}
	};
	var order2 = new Order
	{
		OrderDate = DateTime.Now,
		Customer = sara,
		OrderDetails = { new OrderDetail { Product = phone, Quantity = 2 } }
	};

	db.AddRange(electronics, books, order1, order2);
	db.SaveChanges();
	Console.WriteLine("Seed data inserted.\n");
}

// ---------- Query using navigation properties ----------
Console.WriteLine("=== Categories and their products (One-to-Many) ===");
foreach (var c in db.Categories.Include(c => c.Products))
{
	Console.WriteLine(c.Name);
	foreach (var p in c.Products) Console.WriteLine($"   - {p.Name} ({p.Price})");
}

Console.WriteLine("\n=== Orders with customer and products (Many-to-Many) ===");
var orders = db.Orders
	.Include(o => o.Customer)
	.Include(o => o.OrderDetails).ThenInclude(od => od.Product)
	.ToList();

foreach (var o in orders)
{
	Console.WriteLine($"Order #{o.Id} on {o.OrderDate:d} by {o.Customer.Name}");
	foreach (var od in o.OrderDetails)
		Console.WriteLine($"   - {od.Product.Name} x{od.Quantity} = {od.Product.Price * od.Quantity}");
}
