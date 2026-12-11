
using Microsoft.EntityFrameworkCore;
using AutomatedPatientDoctorSystem.Models;
using System.Collections.Generic;

namespace AutomatedPatientDoctorSystem.Data
{
    public class MedicalDbContext : DbContext
    {
        public DbSet<Patient> Patients { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Server=.;Database=MedicalManagementDB;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
