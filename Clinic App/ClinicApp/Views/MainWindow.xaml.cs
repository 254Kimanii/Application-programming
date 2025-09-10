using System.Windows;
using ClinicApp.Models;

namespace ClinicApp
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;
        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UserNameText.Text = user.DisplayName;
            RoleText.Text = user.Role.ToString();

            // Load role-specific view
            if (user.Role == Role.Patient)
            {
                MainContent.Content = new Views.PatientView(user);
            }
            else if (user.Role == Role.Doctor)
            {
                MainContent.Content = new Views.DoctorView(user);
            }
            else
            {
                MainContent.Content = new Views.AdminView(user);
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new Views.LoginWindow();
            login.Show();
            this.Close();
        }
    }
}
