using HealthCareSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCareSystem.Data;

public class AppDbContext : DbContext
{
	public DbSet<Patient> Patients => Set<Patient>();
	public DbSet<Doctor> Doctors => Set<Doctor>();
	public DbSet<Appointment> Appointments => Set<Appointment>();

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		=> optionsBuilder.UseSqlServer(
			@"Server=(localdb)\MSSQLLocalDB;Database=HealthCareDb;Trusted_Connection=True;TrustServerCertificate=True");

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		// Many-to-Many: Patient <-> Doctor through Appointment.
		// AppointmentDate is part of the key so the same pair can meet on different dates.
		modelBuilder.Entity<Appointment>()
			.HasKey(a => new { a.PatientId, a.DoctorId, a.AppointmentDate });

		modelBuilder.Entity<Appointment>()
			.HasOne(a => a.Patient)
			.WithMany(p => p.Appointments)
			.HasForeignKey(a => a.PatientId);

		modelBuilder.Entity<Appointment>()
			.HasOne(a => a.Doctor)
			.WithMany(d => d.Appointments)
			.HasForeignKey(a => a.DoctorId);
	}
}
