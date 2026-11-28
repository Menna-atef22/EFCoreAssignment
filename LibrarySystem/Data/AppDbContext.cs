using LibrarySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Data;

public class AppDbContext : DbContext
{
	public DbSet<Author> Authors => Set<Author>();
	public DbSet<Book> Books => Set<Book>();
	public DbSet<Borrower> Borrowers => Set<Borrower>();
	public DbSet<Loan> Loans => Set<Loan>();

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		=> optionsBuilder.UseSqlServer(
			@"Server=(localdb)\MSSQLLocalDB;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True");

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// One-to-Many: Author -> Book
		modelBuilder.Entity<Author>()
			.HasMany(a => a.Books)
			.WithOne(b => b.Author)
			.HasForeignKey(b => b.AuthorId);

		// Many-to-Many: Book <-> Borrower through Loan.
		// LoanDate is part of the key so the same borrower can borrow the same book again later.
		modelBuilder.Entity<Loan>()
			.HasKey(l => new { l.BookId, l.BorrowerId, l.LoanDate });

		modelBuilder.Entity<Loan>()
			.HasOne(l => l.Book)
			.WithMany(b => b.Loans)
			.HasForeignKey(l => l.BookId);

		modelBuilder.Entity<Loan>()
			.HasOne(l => l.Borrower)
			.WithMany(b => b.Loans)
			.HasForeignKey(l => l.BorrowerId);
	}
}
