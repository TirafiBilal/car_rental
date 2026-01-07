using System.Windows;
using System.Windows.Controls;

namespace cars.pages
{
    public partial class loginpage : Page
    {
        public loginpage()
        {
            InitializeComponent();
        }

        private void SeConnecter_Click(object sender, RoutedEventArgs e)
        {
            string u = UserBox.Text;
            string p = PassBox.Password;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                MessageBox.Show("Champs vides !");
                return;
            }

            // Use the Service to check the file
            Utilisateur loggedInUser;
            bool success = UserService.AuthenticateUser(u, p, out loggedInUser);

            if (success)
            {
                // Go to Categories Page
                this.NavigationService.Navigate(new categoriespage(loggedInUser));
            }
            else
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.");
            }
        }

        private void GoToSignup_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new SignupPage());
        }
    }
}