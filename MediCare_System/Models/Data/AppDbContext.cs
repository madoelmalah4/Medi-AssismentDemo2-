using Microsoft.EntityFrameworkCore;

namespace MediCare_System.Models.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Doctor> doctors { get; set; }
        public DbSet<Patient>  patients { get; set; }
        public DbSet<Department> departments { get; set; }
        public DbSet<Invoice> invoices { get; set; }
        public DbSet<Appointment> appointments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            modelBuilder.Entity<Department>(e =>
            {
                e.HasMany(x => x.doctors)
                .WithOne(x => x.Department);

                e.HasData(
                    new Department
                    {
                        Id = 1,
                        Name = "MidDep",
                        HeadOfDepartment = "Abdo"
                    },
                    new Department
                    {
                        Id = 2,
                        Name = "MadoDep",
                        HeadOfDepartment = "Mado"
                    },
                    new Department
                    {
                        Id = 3,
                        Name = "ElzengyDep",
                        HeadOfDepartment = "Elzengy"
                    }
                 );

            });



            modelBuilder.Entity<Patient>(e =>
            {

                e.HasMany(x => x.invoices)
                .WithOne(x => x.Patient);

                e.HasData(
                    new Patient
                    {
                        Id = 1,
                        DateOfBirth = new DateTime(2007, 10, 14),
                        Email = "Sobhy@gmail.com",
                        FullName = "Sobhy Mohammed",
                        Phone = "01010952434",
                    },
                    new Patient
                    {
                        Id = 2,
                        DateOfBirth = new DateTime(2007, 10, 14),
                        Email = "Gamal@gmail.com",
                        FullName = "Gamal Yahia",
                        Phone = "01111543545",
                    },
                    new Patient
                    {
                        Id = 3,
                        DateOfBirth = new DateTime(2007, 10, 14),
                        Email = "Elzol@gmail.com",
                        FullName = "Elzol Ahmed",
                        Phone = "01252935749",
                    }
                );

            });


            modelBuilder.Entity<Doctor>(e =>
            {

                e.HasData(
                    new Doctor
                    {
                        Id = 1,
                        DepartmentId = 1,
                        Name = "Dr . Mohammed",
                        Specialization = "Bone Doc",
                        ExperienceYears = 20,
                    },
                    new Doctor
                    {
                        Id = 2,
                        DepartmentId = 1,
                        Name = "Dr . Ahmed",
                        Specialization = "Women Doc",
                        ExperienceYears = 10,
                    },
                    new Doctor
                    {
                        Id = 3,
                        DepartmentId = 2,
                        Name = "Dr . Sharnoby",
                        Specialization = "Brain Doc",
                        ExperienceYears = 5,
                    },
                    new Doctor
                    {
                        Id = 4,
                        DepartmentId = 2,
                        Name = "Dr . Karkar",
                        Specialization = "Ass Doc",
                        ExperienceYears = 30,
                    }
                    );

            });



            modelBuilder.Entity<Appointment>(e =>
            {

                e.HasOne(x => x.Doctor)
                .WithMany(x => x.appointments);

                e.HasOne(x => x.Patient)
                .WithMany(x => x.appointments);

                e.HasData(
                    new Appointment
                    {
                        Id = 1,
                        Date = new DateTime(2025, 10, 14),
                        DoctorId = 1,
                        PatientId = 1,
                        Fee = 100,
                        Status = "Completed",
                    },
                    new Appointment
                    {
                        Id = 2,
                        Date = new DateTime(2025, 10, 14),
                        DoctorId = 2,
                        PatientId = 2,
                        Fee = 400,
                        Status = "Cancelled",
                    },
                    new Appointment
                    {
                        Id = 3,
                        Date = new DateTime(2025, 10, 14),
                        DoctorId = 3,
                        PatientId = 3,
                        Fee = 1000,
                        Status = "Completed",
                    }
                    );

            });


            modelBuilder.Entity<Invoice>(e =>
            {

                e.HasData(
                    new Invoice
                    {
                        Id = 1,
                        DateIssued = new DateTime(2025, 10, 14),
                        PatientId = 1,
                        TotalAmount = 300
                    },
                    new Invoice
                    {
                        Id = 2,
                        DateIssued = new DateTime(2025, 10, 14),
                        PatientId = 2,
                        TotalAmount = 1000
                    }
                    );

            });


        }
    }
}
