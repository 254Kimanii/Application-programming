using System;
using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize()
        {
            using var ctx = new ClinicDbContext();
            ctx.Database.EnsureCreated();

            if (ctx.Users.Any()) return;

            // Seed sample doctors, patients and admin
            var d1 = new User { DisplayName = "Dr Alice Mwangi", Email = "alice@example.com", Password = "doctor", Role = Role.Doctor, Specialization = "General Physician" };
            var d2 = new User { DisplayName = "Dr John Otieno", Email = "john@example.com", Password = "doctor", Role = Role.Doctor, Specialization = "Pediatrics" };

            var p1 = new User { DisplayName = "Peter Kimani", Email = "peter@example.com", Password = "patient", Role = Role.Patient, MedicalHistory = "No known allergies" };
            var p2 = new User { DisplayName = "Anne Njeri", Email = "anne@example.com", Password = "patient", Role = Role.Patient, MedicalHistory = "Asthma" };

            var admin = new User { DisplayName = "Administrator", Email = "admin@clinic", Password = "admin", Role = Role.Administrator };

            ctx.Users.AddRange(d1, d2, p1, p2, admin);
            ctx.SaveChanges();

            // Sample appointments
            ctx.Appointments.Add(new Appointment { DoctorId = d1.Id, PatientId = p1.Id, Start = DateTime.Today.AddDays(1).AddHours(9), DurationMinutes = 30 });
            ctx.Appointments.Add(new Appointment { DoctorId = d2.Id, PatientId = p2.Id, Start = DateTime.Today.AddDays(2).AddHours(11), DurationMinutes = 30 });

            ctx.SaveChanges();
        }
    }
}
