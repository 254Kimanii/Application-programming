using System.Collections.Generic;

namespace ClinicApp.Models
{
    public enum Role { Patient, Doctor, Administrator }

    public class User
    {
        public int Id { get; set; }
        public string DisplayName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = ""; // demo only
        public Role Role { get; set; }

        // optional fields for convenience
        public string? Specialization { get; set; }
        public string? MedicalHistory { get; set; }

        // navigation
        public List<Appointment> AppointmentsAsPatient { get; set; } = new();
        public List<Appointment> AppointmentsAsDoctor { get; set; } = new();
    }
}
