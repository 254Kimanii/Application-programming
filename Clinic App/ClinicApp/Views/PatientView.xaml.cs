using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClinicApp.Models;
using ClinicApp.Repositories;

namespace ClinicApp.Views
{
    public partial class PatientView : UserControl
    {
        private readonly User _patient;
        private readonly ClinicRepository _repo = new ClinicRepository();

        public PatientView(User patient)
        {
            InitializeComponent();
            _patient = patient;
            LoadDoctors();
            LoadAppointments();
        }

        private void LoadDoctors()
        {
            var docs = _repo.GetDoctors();
            DoctorsCombo.ItemsSource = docs;
            if (docs.Any()) DoctorsCombo.SelectedIndex = 0;
        }

        private void LoadAppointments()
        {
            var list = _repo.GetAppointmentsByPatient(_patient.Id);
            ApptList.ItemsSource = list;
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            var doc = DoctorsCombo.SelectedItem as User;
            var date = DatePicker.SelectedDate;
            var time = (TimeCombo.SelectedItem as ComboBoxItem)?.Content?.ToString();

            if (doc == null || date == null || string.IsNullOrEmpty(time))
            {
                StatusText.Text = "Select doctor, date and time.";
                return;
            }

            var parts = time.Split(':');
            var start = date.Value.Date.AddHours(int.Parse(parts[0])).AddMinutes(int.Parse(parts[1]));

            // check conflict quickly
            var docApps = _repo.GetAppointmentsByDoctor(doc.Id);
            if (docApps.Any(a => a.Start == start))
            {
                StatusText.Text = "Selected slot not available.";
                return;
            }

            var appt = new Appointment
            {
                DoctorId = doc.Id,
                PatientId = _patient.Id,
                Start = start,
                DurationMinutes = 30,
                Status = AppointmentStatus.Booked
            };

            _repo.CreateAppointment(appt);
            StatusText.Text = "Booked successfully.";
            LoadAppointments();
        }
    }
}
