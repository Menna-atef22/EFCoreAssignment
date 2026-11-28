using HealthCareSystem.Data;
using HealthCareSystem.Models;
using Microsoft.EntityFrameworkCore;

using var db = new AppDbContext();

// Use migrations if you created them, otherwise create the schema directly
if (db.Database.GetMigrations().Any()) db.Database.Migrate();
else db.Database.EnsureCreated();

// ---------- Seed data (only once) ----------
if (!db.Patients.Any())
{
	var cardio = new Doctor { Name = "Dr. Hany Fathy", Specialization = "Cardiology" };
	var derma = new Doctor { Name = "Dr. Laila Samir", Specialization = "Dermatology" };

	var youssef = new Patient
	{
		Name = "Youssef Nabil",
		DateOfBirth = new DateTime(1990, 3, 15),
		Appointments =
		{
			new Appointment { Doctor = cardio, AppointmentDate = DateTime.Today.AddDays(1).AddHours(10) },
			new Appointment { Doctor = derma, AppointmentDate = DateTime.Today.AddDays(3).AddHours(12) }
		}
	};
	var nour = new Patient
	{
		Name = "Nour Ibrahim",
		DateOfBirth = new DateTime(1985, 7, 22),
		Appointments = { new Appointment { Doctor = cardio, AppointmentDate = DateTime.Today.AddDays(1).AddHours(11) } }
	};

	db.AddRange(youssef, nour, derma);
	db.SaveChanges();
	Console.WriteLine("Seed data inserted.\n");
}

// ---------- Query using navigation properties ----------
Console.WriteLine("=== Patients and their doctors (Many-to-Many) ===");
foreach (var p in db.Patients.Include(p => p.Appointments).ThenInclude(a => a.Doctor))
{
	Console.WriteLine($"{p.Name} (born {p.DateOfBirth:d})");
	foreach (var a in p.Appointments)
		Console.WriteLine($"   - {a.Doctor.Name} ({a.Doctor.Specialization}) on {a.AppointmentDate:g}");
}

Console.WriteLine("\n=== Doctors and their patients ===");
foreach (var d in db.Doctors.Include(d => d.Appointments).ThenInclude(a => a.Patient))
{
	Console.WriteLine($"{d.Name} - {d.Specialization}");
	foreach (var a in d.Appointments)
		Console.WriteLine($"   - {a.Patient.Name} on {a.AppointmentDate:g}");
}
