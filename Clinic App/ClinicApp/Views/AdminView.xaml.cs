using System.Windows.Controls;
using ClinicApp.Models;
using ClinicApp.Repositories;

namespace ClinicApp.Views
{
    public partial class AdminView : UserControl
    {
        private readonly ClinicRepository _repo = new ClinicRepository();
        public AdminView(User admin)
        {
            InitializeComponent();
            UsersGrid.ItemsSource = _repo.GetAllUsers();
            ApptsGrid.ItemsSource = _repo.GetAllAppointments();
        }
    }
}
