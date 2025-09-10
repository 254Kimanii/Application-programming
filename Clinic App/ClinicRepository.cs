using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Data;
using ClinicApp.Models;

namespace ClinicApp.Repositories
{
    public class ClinicRepository
    {
        public User? GetUserByEmail(string email)
        {
            using var ctx = new ClinicDbContext();
            return ctx.Users.FirstOrDefault(u => u.Email == email);
        }

        public List<User> GetDoctors()
        {
            using var ctx = new ClinicDbContext();
            return ctx.Users.Where(u => u.Role == Role.Doctor).ToList();
        }

        public List<User> GetAllUsers()
        {
            using var ctx = new ClinicDbContext();
            return ctx.Users.ToList();
        }

        public List<Appointment> GetAppointmentsByDoctor(int doctorId)
        {
            using var ctx = new ClinicDbContext();
            return ctx.Appointments.Where(a => a.DoctorId == doctorId).OrderBy(a => a.Start).ToList();
        }

        public List<Appointment> GetAppointmentsByPatient(int patientId)
        {
            using var ctx = new ClinicDbContext();
            return ctx.Appointments.Where(a => a.PatientId == patientId).OrderBy(a => a.Start).ToList();
        }

        public List<Appointment> GetAllAppointments()
        {
            using var ctx = new ClinicDbContext();
            return ctx.Appointments.OrderBy(a => a.Start).ToList();
        }

        public Appointment CreateAppointment(Appointment a)
        {
            using var ctx = new ClinicDbContext();
            ctx.Appointments.Add(a);
            ctx.SaveChanges();
            return a;
        }

        public void UpdateAppointment(Appointment a)
        {
            using var ctx = new ClinicDbContext();
            ctx.Appointments.Update(a);
            ctx.SaveChanges();
        }
    }
}
