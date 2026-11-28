using LibrarySystem.Data;
using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();

// Use migrations if you created them, otherwise create the schema directly
if (db.Database.GetMigrations().Any()) db.Database.Migrate();
else db.Database.EnsureCreated();

// ---------- Seed data (only once) ----------
if (!db.Authors.Any())
{
	var book1 = new Book { Title = "Palace Walk", ISBN = "978-0385264662" };
	var book2 = new Book { Title = "Sugar Street", ISBN = "978-0385264686" };
	var book3 = new Book { Title = "Clean Code", ISBN = "978-0132350884" };

	var mahfouz = new Author { Name = "Naguib Mahfouz", BirthDate = new DateTime(1911, 12, 11), Books = { book1, book2 } };
	var martin = new Author { Name = "Robert C. Martin", BirthDate = new DateTime(1952, 12, 5), Books = { book3 } };

	var mona = new Borrower
	{
		Name = "Mona Adel",
		MembershipDate = new DateTime(2024, 1, 10),
		Loans =
		{
			new Loan { Book = book1, LoanDate = DateTime.Today.AddDays(-20), ReturnDate = DateTime.Today.AddDays(-6) },
			new Loan { Book = book3, LoanDate = DateTime.Today.AddDays(-3) }
		}
	};
	var omar = new Borrower
	{
		Name = "Omar Khaled",
		MembershipDate = new DateTime(2025, 5, 2),
		Loans = { new Loan { Book = book1, LoanDate = DateTime.Today.AddDays(-2) } }
	};

	db.AddRange(mahfouz, martin, mona, omar);
	db.SaveChanges();
	Console.WriteLine("Seed data inserted.\n");
}

// ---------- Query using navigation properties ----------
Console.WriteLine("=== Authors and their books (One-to-Many) ===");
foreach (var a in db.Authors.Include(a => a.Books))
{
	Console.WriteLine($"{a.Name} (born {a.BirthDate:yyyy})");
	foreach (var b in a.Books) Console.WriteLine($"   - {b.Title} [{b.ISBN}]");
}

Console.WriteLine("\n=== Loans by borrower (Many-to-Many) ===");
var borrowers = db.Borrowers
	.Include(b => b.Loans).ThenInclude(l => l.Book).ThenInclude(bk => bk.Author)
	.ToList();

foreach (var br in borrowers)
{
	Console.WriteLine($"{br.Name} (member since {br.MembershipDate:d})");
	foreach (var l in br.Loans)
	{
		var status = l.ReturnDate is null ? "not returned" : $"returned {l.ReturnDate:d}";
		Console.WriteLine($"   - {l.Book.Title} by {l.Book.Author.Name}, loaned {l.LoanDate:d}, {status}");
	}
}
