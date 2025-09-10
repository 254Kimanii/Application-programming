using System;

namespace ClinicApp.Models
{
    public enum AppointmentStatus { Booked, Confirmed, Completed, Cancelled }

    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Start { get; set; }
        public int DurationMinutes { get; set; } = 30;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Booked;

        // foreign keys (both point to Users table)
        public int PatientId { get; set; }
        public User? Patient { get; set; }

        public int DoctorId { get; set; }
        public User? Doctor { get; set; }
    }
}
