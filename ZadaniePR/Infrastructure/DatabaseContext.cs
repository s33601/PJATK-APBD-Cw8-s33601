using Microsoft.EntityFrameworkCore;
using ZadaniePR.Entities;

namespace ZadaniePR.Infrastructure;

public class DatabaseContext : DbContext
{
    public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }

    public DbSet<Patient> Patients { get; set; }
    public DbSet<Admission> Admissions { get; set; }
    public DbSet<Ward> Wards { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<BedType> BedTypes { get; set; }
    public DbSet<BedAssignment> BedAssignments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Patient>(e =>
        {
            e.HasKey(p => p.Pesel);
            e.Property(p => p.Pesel).HasColumnType("char(11)").IsRequired();
            e.Property(p => p.FirstName).HasColumnType("nvarchar(50)").IsRequired();
            e.Property(p => p.LastName).HasColumnType("nvarchar(100)").IsRequired();
            e.Property(p => p.Age).IsRequired();
            e.Property(p => p.Sex).IsRequired(); // 1 = Mężczyzna, 0 = Kobieta

            e.HasData(
                new Patient { Pesel = "90010112345", FirstName = "Jan", LastName = "Kowalski", Age = 35, Sex = true },
                new Patient { Pesel = "85050567890", FirstName = "Anna", LastName = "Nowak", Age = 40, Sex = false },
                new Patient { Pesel = "72031245678", FirstName = "Piotr", LastName = "Wiśniewski", Age = 53, Sex = true },
                new Patient { Pesel = "04122098765", FirstName = "Zuzanna", LastName = "Kaczmarek", Age = 20, Sex = false },
                new Patient { Pesel = "68111122233", FirstName = "Marek", LastName = "Lewandowski", Age = 57, Sex = true }
            );
        });

        modelBuilder.Entity<Ward>(e =>
        {
            e.HasKey(w => w.Id);
            e.Property(w => w.Name).HasColumnType("nvarchar(300)").IsRequired();
            e.Property(w => w.Description).HasColumnType("nvarchar(max)").IsRequired();

            e.HasData(
                new Ward { Id = 1, Name = "Kardiologia", Description = "Oddział chorób serca i układu krążenia" },
                new Ward { Id = 2, Name = "Chirurgia", Description = "Oddział chirurgii ogólnej" },
                new Ward { Id = 3, Name = "Ortopedia", Description = "Oddział leczenia urazów i schorzeń kości" },
                new Ward { Id = 4, Name = "Pediatria", Description = "Oddział dziecięcy" },
                new Ward { Id = 5, Name = "Neurologia", Description = "Oddział chorób układu nerwowego" }
            );
        });

        modelBuilder.Entity<Admission>(e =>
        {
            e.HasKey(a => a.Id);
            e.Property(a => a.PatientPesel).HasColumnType("char(11)").IsRequired();

            e.HasOne(a => a.Patient).WithMany(p => p.Admissions).HasForeignKey(a => a.PatientPesel);
            e.HasOne(a => a.Ward).WithMany(w => w.Admissions).HasForeignKey(a => a.WardId);

            e.HasData(
                new Admission { Id = 1, AdmissionDate = DateTime.Parse("2026-05-01T10:00:00"), DischargeDate = DateTime.Parse("2026-05-05T14:00:00"), PatientPesel = "90010112345", WardId = 1 },
                new Admission { Id = 2, AdmissionDate = DateTime.Parse("2026-05-03T09:30:00"), DischargeDate = null, PatientPesel = "85050567890", WardId = 2 },
                new Admission { Id = 3, AdmissionDate = DateTime.Parse("2026-05-06T12:15:00"), DischargeDate = DateTime.Parse("2026-05-10T11:00:00"), PatientPesel = "72031245678", WardId = 3 },
                new Admission { Id = 4, AdmissionDate = DateTime.Parse("2026-05-08T08:45:00"), DischargeDate = null, PatientPesel = "04122098765", WardId = 4 },
                new Admission { Id = 5, AdmissionDate = DateTime.Parse("2026-05-09T16:20:00"), DischargeDate = null, PatientPesel = "68111122233", WardId = 5 }
            );
        });

        modelBuilder.Entity<Room>(e =>
        {
            e.HasKey(r => r.Id);
            e.Property(r => r.Id).HasColumnType("varchar(4)");

            e.HasOne(r => r.Ward).WithMany(w => w.Rooms).HasForeignKey(r => r.WardId);

            e.HasData(
                new Room { Id = "A101", WardId = 1, HasTv = true },
                new Room { Id = "B201", WardId = 2, HasTv = true },
                new Room { Id = "C301", WardId = 3, HasTv = false },
                new Room { Id = "D401", WardId = 4, HasTv = true },
                new Room { Id = "E501", WardId = 5, HasTv = false }
            );
        });

        modelBuilder.Entity<BedType>(e =>
        {
            e.HasKey(bt => bt.Id);
            e.Property(bt => bt.Name).HasColumnType("nvarchar(300)").IsRequired();
            e.Property(bt => bt.Description).HasColumnType("nvarchar(max)").IsRequired();

            e.HasData(
                new BedType { Id = 1, Name = "Standard", Description = "Łóżko standardowe" },
                new BedType { Id = 2, Name = "Intensywna terapia", Description = "Łóżko OIOM" },
                new BedType { Id = 3, Name = "Rehabilitacyjne", Description = "Łóżko rehabilitacyjne" },
                new BedType { Id = 4, Name = "Dziecięce", Description = "Łóżko pediatryczne" },
                new BedType { Id = 5, Name = "Elektryczne", Description = "Łóżko sterowane elektrycznie" }
            );
        });

        modelBuilder.Entity<Bed>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.RoomId).HasColumnType("varchar(4)");

            e.HasOne(b => b.Room).WithMany(r => r.Beds).HasForeignKey(b => b.RoomId);
            e.HasOne(b => b.BedType).WithMany(bt => bt.Beds).HasForeignKey(b => b.BedTypeId);

            e.HasData(
                new Bed { Id = 1, RoomId = "A101", BedTypeId = 1 },
                new Bed { Id = 2, RoomId = "B201", BedTypeId = 2 },
                new Bed { Id = 3, RoomId = "C301", BedTypeId = 3 },
                new Bed { Id = 4, RoomId = "D401", BedTypeId = 4 },
                new Bed { Id = 5, RoomId = "E501", BedTypeId = 5 }
            );
        });

        modelBuilder.Entity<BedAssignment>(e =>
        {
            e.HasKey(ba => ba.Id);
            e.Property(ba => ba.PatientPesel).HasColumnType("char(11)").IsRequired();

            e.HasOne(ba => ba.Patient).WithMany(p => p.BedAssignments).HasForeignKey(ba => ba.PatientPesel);
            e.HasOne(ba => ba.Bed).WithMany(b => b.BedAssignments).HasForeignKey(ba => ba.BedId);

            e.HasData(
                new BedAssignment { Id = 1, PatientPesel = "90010112345", BedId = 1, From = DateTime.Parse("2026-05-01T10:30:00"), To = DateTime.Parse("2026-05-05T13:00:00") },
                new BedAssignment { Id = 2, PatientPesel = "85050567890", BedId = 2, From = DateTime.Parse("2026-05-03T10:00:00"), To = null },
                new BedAssignment { Id = 3, PatientPesel = "72031245678", BedId = 3, From = DateTime.Parse("2026-05-06T12:30:00"), To = DateTime.Parse("2026-05-10T10:30:00") },
                new BedAssignment { Id = 4, PatientPesel = "04122098765", BedId = 4, From = DateTime.Parse("2026-05-08T09:00:00"), To = null },
                new BedAssignment { Id = 5, PatientPesel = "68111122233", BedId = 5, From = DateTime.Parse("2026-05-09T17:00:00"), To = null }
            );
        });
    }
}