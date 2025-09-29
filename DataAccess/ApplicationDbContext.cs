using DoctorManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace DoctorManagementSystem.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Specialization> Specializations { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=HospitalDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Specialization>().HasData(
             new Specialization { Id = 1, Name = "Cardiology" },
             new Specialization { Id = 2, Name = "Dermatology" },
             new Specialization { Id = 3, Name = "Neurology" }
             );

            // Mock data for Doctor
            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr. Nour El-Din Ibrahim", Img = "doctor1.jpg", SpecializationId = 1 },
                new Doctor { Id = 2, Name = "Dr. Hany Mahmoud", Img = "doctor2.jpg", SpecializationId = 2 },
                new Doctor { Id = 3, Name = "Dr. Salma Farouk", Img = "doctor3.jpg", SpecializationId = 3 },
                new Doctor { Id = 4, Name = "Dr. Sara Ahmed", Img = "doctor4.jpg", SpecializationId = 2 }
            );

        }

    }

}

