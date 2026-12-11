
using System.Windows;
using System.Windows.Media;

namespace StudentProfileApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

       

        private void txtUsername_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            CheckLogin();
        }


        private void pwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            CheckLogin();
        }

     

        private void CheckLogin()
        {
            if (txtUsername.Text != "" && pwdPassword.Password != "")
            {
                btnLogin.IsEnabled = true;
            }
            else
            {
                btnLogin.IsEnabled = false;
            }
        }


        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            if (txtUsername.Text == "jacob.cagang.college@ustangelicum.edu.ph" &&
                pwdPassword.Password == "cagangjacob0505")
            {
                ProfileWindow profile = new ProfileWindow(txtUsername.Text);

                profile.Show();
                Close();
            }
            else
            {
                tbLoginStatus.Text = "Invalid username or password.";
                tbLoginStatus.Foreground = Brushes.Red;

                pwdPassword.Clear();
                pwdPassword.Focus();
            }
        }

        private void chkRememberMe_Checked(object sender, RoutedEventArgs e)
        {

        }
    }
}
