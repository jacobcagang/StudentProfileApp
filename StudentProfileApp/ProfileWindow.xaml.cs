
using System;
using System.Windows;

namespace StudentProfileApp
{
    public partial class ProfileWindow : Window
    {
        private readonly string _username;

        public ProfileWindow(string username)
        {
            InitializeComponent();
            _username = username;
        }

        private void ProfileWindow_Loaded(object sender, RoutedEventArgs e)
        {
            tbWelcome.Text = "UST ANGELICUM";
            tbStatus.Text = "Logged in at " + DateTime.Now;
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult answer = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButton.YesNo);

            if (answer == MessageBoxResult.Yes)
            {
                MainWindow login = new MainWindow();
                login.Show();
                Close();
            }
            else
            {
                tbStatus.Text = "Logout cancelled";
            }
        }
    }
}
