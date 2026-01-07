using System;
using System.Windows;
using System.Windows.Controls;
using cars;

namespace cars.pages
{
    public partial class locationpage : Page
    {
        private Utilisateur user;
        private Voiture selectedCar;
        private categoriespage parentPage;

        public locationpage(Utilisateur u, Voiture voiture, categoriespage parent)
        {
            InitializeComponent();
            user = u;
            selectedCar = voiture;
            parentPage = parent;

            catNom.Text = selectedCar.Modele.ToUpper();
            catPrix.Text = $"{selectedCar.Categorie.PrixParJour} MAD / jour";
        }

        // ================= NAVBAR LOGIC =================
        private void Nav_Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void Nav_Home_Click(object sender, RoutedEventArgs e)
        {
            // Go back to the categories page (which is usually the previous page)
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void Nav_History_Click(object sender, RoutedEventArgs e)
        {
            HistoriquePage historyPage = new HistoriquePage(user);
            this.NavigationService.Navigate(historyPage);
        }

        private void Nav_Logout_Click(object sender, RoutedEventArgs e)
        {
            loginpage login = new loginpage();
            this.NavigationService.Navigate(login);
        }
        // ===============================================

        private void Louer_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(joursTextBox.Text, out int jours) || jours <= 0)
            {
                MessageBox.Show("Veuillez entrer un nombre de jours valide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // FIX: Check the result!
            bool isRented = ServiceLocation.Louer(user, selectedCar, jours);

            if (isRented)
            {
                // Only show success if isRented is true
                resultatText.Text = $"Succès ! {selectedCar.Modele} louée pour {jours} jours.";

                if (parentPage != null)
                {
                    parentPage.RefreshUI();
                }
            }
            else
            {
                // Optional: Clear the text if it failed
                resultatText.Text = "";
            }
        }
    }
}