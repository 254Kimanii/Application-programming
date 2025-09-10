using System.Windows;
using ClinicApp.Data;
using ClinicApp.Repositories;

namespace ClinicApp.Views
{
    public partial class LoginWindow : Window
    {
        private readonly ClinicRepository _repo = new ClinicRepository();

        public LoginWindow()
        {
            InitializeComponent();
            // ensure DB & seed
            DbInitializer.Initialize();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var email = EmailBox.Text.Trim();
            var pwd = PasswordBox.Password ?? "";

            var user = _repo.GetUserByEmail(email);
            if (user == null || user.Password != pwd)
            {
                StatusText.Text = "Invalid credentials (use seeded accounts).";
                return;
            }

            var main = new MainWindow(user);
            main.Show();
            this.Close();
        }
    }
}
