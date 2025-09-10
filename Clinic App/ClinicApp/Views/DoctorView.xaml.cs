using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ClinicApp.Models;
using ClinicApp.Repositories;

namespace ClinicApp.Views
{
    public partial class DoctorView : UserControl
    {
        private readonly User _doctor;
        private readonly ClinicRepository _repo = new ClinicRepository();

        public DoctorView(User doctor)
        {
            InitializeComponent();
            _doctor = doctor;
            Load();
        }

        private void Load()
        {
            ApptList.ItemsSource = _repo.GetAppointmentsByDoctor(_doctor.Id);
        }

        private Appointment? SelectedAppointment() => ApptList.SelectedItem as Appointment;

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            var a = SelectedAppointment();
            if (a == null) return;
            a.Status = AppointmentStatus.Confirmed;
            _repo.UpdateAppointment(a);
            Load();
            StatusText.Text = "Appointment confirmed.";
        }

        private void Complete_Click(object sender, RoutedEventArgs e)
        {
            var a = SelectedAppointment();
            if (a == null) return;
            a.Status = AppointmentStatus.Completed;
            _repo.UpdateAppointment(a);
            Load();
            StatusText.Text = "Marked completed.";
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var a = SelectedAppointment();
            if (a == null) return;
            a.Status = AppointmentStatus.Cancelled;
            _repo.UpdateAppointment(a);
            Load();
            StatusText.Text = "Cancelled.";
        }
    }
}
