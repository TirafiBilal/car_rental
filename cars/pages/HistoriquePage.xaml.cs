using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input; // Required for MouseWheelEventArgs

namespace cars.pages
{
    public partial class HistoriquePage : Page
    {
        private Utilisateur currentUser;

        public HistoriquePage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;
            LoadHistory();
        }

        private void LoadHistory()
        {
            // Load rentals from ServiceLocation
            List<Location> rentals = ServiceLocation.GetActiveRentals(currentUser);
            HistoryList.ItemsSource = rentals;
        }

        // ================= SCROLL FIX =================
        // This allows scrolling the page even when the mouse is over the list
        private void ListView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta != 0)
            {
                // Scroll the named ScrollViewer "HistoryScrollViewer"
                HistoryScrollViewer.ScrollToVerticalOffset(HistoryScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }

        // ================= NAVBAR LOGIC =================
        private void Nav_Back_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void Nav_Home_Click(object sender, RoutedEventArgs e)
        {
            categoriespage home = new categoriespage(currentUser);
            this.NavigationService.Navigate(home);
        }

        private void Nav_History_Click(object sender, RoutedEventArgs e)
        {
            // Already here, refresh list
            LoadHistory();
        }

        private void Nav_Logout_Click(object sender, RoutedEventArgs e)
        {
            loginpage login = new loginpage();
            this.NavigationService.Navigate(login);
        }

        // ================= RETURN CAR LOGIC =================
        private void ReturnCar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Location loc = btn.Tag as Location;

            if (loc != null)
            {
                // Calculate Price and Return
                decimal prixTotal = ServiceLocation.Retourner(loc);

                MessageBox.Show($"Voiture retournée avec succès.\nTotal à payer : {prixTotal} MAD", "Retour Confirmé", MessageBoxButton.OK, MessageBoxImage.Information);

                // Refresh list to update UI
                LoadHistory();
            }
        }
    }
}