using System; // Required for Exception handling
using System.Windows;
using System.Windows.Controls;

namespace cars.pages
{
    public partial class SignupPage : Page
    {
        public SignupPage()
        {
            InitializeComponent();
        }

        private void Signup_Click(object sender, RoutedEventArgs e)
        {
            string u = RegUserBox.Text;
            string p = RegPassBox.Password;
            string t = RegPhoneBox.Text;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            // --- FIX STARTS HERE ---
            try
            {
                // RegisterUser returns true if created, false if it already exists
                bool created = UserService.RegisterUser(u, p, t);

                if (!created)
                {
                    MessageBox.Show("Cet utilisateur existe déjà !", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return; // Stop here, do not navigate away
                }

                MessageBox.Show("Compte créé avec succès ! Veuillez vous connecter.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);

                // Go to Login Page only if successful
                this.NavigationService.Navigate(new loginpage());
            }
            catch (Exception ex)
            {
                // This handles the "ArgumentException" if they use the forbidden '|' character
                MessageBox.Show("Erreur: " + ex.Message, "Attention", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            // --- FIX ENDS HERE ---
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            this.NavigationService.Navigate(new loginpage());
        }
    }
}