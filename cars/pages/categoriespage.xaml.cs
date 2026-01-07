using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace cars.pages
{
    public partial class categoriespage : Page
    {
        private Utilisateur currentUser;
        private int currentIndex = 0;
        private bool isAnimating = false;

        public categoriespage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;
            RefreshUI();
        }

        // ================= NAVBAR LOGIC =================
        private void Nav_Back_Click(object sender, RoutedEventArgs e)
        {
            // Only go back if there is a previous page
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }

        private void Nav_Home_Click(object sender, RoutedEventArgs e)
        {
            // Already on home, maybe just refresh?
            RefreshUI();
        }

        private void Nav_History_Click(object sender, RoutedEventArgs e)
        {
            HistoriquePage historyPage = new HistoriquePage(currentUser);
            this.NavigationService.Navigate(historyPage);
        }

        private void Nav_Logout_Click(object sender, RoutedEventArgs e)
        {
            // Assuming your login page is called "loginpage"
            // We create a new instance or navigate to start
            loginpage login = new loginpage();
            this.NavigationService.Navigate(login);
        }
        // ===============================================

        public void RefreshUI()
        {
            if (ServiceLocation.Categories.Count >= 3)
            {
                ecoDispo.Text = $"Total : {ServiceLocation.Categories[0].Disponible} Véhicules";
                classicDispo.Text = $"Total : {ServiceLocation.Categories[1].Disponible} Véhicules";
                premiumDispo.Text = $"Total : {ServiceLocation.Categories[2].Disponible} Véhicules";
            }
            if (CarsListView.ItemsSource != null) CarsListView.Items.Refresh();
            else UpdateCarList();
        }

        private void ListView_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (!e.Handled)
            {
                e.Handled = true;
                var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
                eventArg.RoutedEvent = UIElement.MouseWheelEvent;
                eventArg.Source = sender;
                var parent = ((Control)sender).Parent as UIElement;
                MainScrollViewer.ScrollToVerticalOffset(MainScrollViewer.VerticalOffset - e.Delta);
            }
        }

        // Carousel Logic
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (isAnimating) return;
            int oldIndex = currentIndex; currentIndex++; if (currentIndex > 2) currentIndex = 0;
            AnimateTransition(oldIndex, currentIndex, true);
        }

        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (isAnimating) return;
            int oldIndex = currentIndex; currentIndex--; if (currentIndex < 0) currentIndex = 2;
            AnimateTransition(oldIndex, currentIndex, false);
        }

        private void AnimateTransition(int oldIndex, int newIndex, bool forward)
        {
            isAnimating = true;
            Button oldBtn = GetButtonByIndex(oldIndex);
            Button newBtn = GetButtonByIndex(newIndex);
            TranslateTransform oldTrans = oldBtn.RenderTransform as TranslateTransform;
            TranslateTransform newTrans = newBtn.RenderTransform as TranslateTransform;
            double distance = 400;
            double oldEndPos = forward ? -distance : distance;
            double newStartPos = forward ? distance : -distance;
            DoubleAnimation slideOut = new DoubleAnimation(0, oldEndPos, TimeSpan.FromSeconds(0.4)) { EasingFunction = new QuarticEase { EasingMode = EasingMode.EaseIn } };
            DoubleAnimation fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.3));
            slideOut.Completed += (s, e) => { oldBtn.Visibility = Visibility.Collapsed; isAnimating = false; UpdateCarList(); };
            oldTrans.BeginAnimation(TranslateTransform.XProperty, slideOut);
            oldBtn.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            newBtn.Visibility = Visibility.Visible; newBtn.Opacity = 0; newTrans.X = newStartPos;
            DoubleAnimation slideIn = new DoubleAnimation(newStartPos, 0, TimeSpan.FromSeconds(0.4)) { EasingFunction = new QuarticEase { EasingMode = EasingMode.EaseOut } };
            DoubleAnimation fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.4));
            newTrans.BeginAnimation(TranslateTransform.XProperty, slideIn);
            newBtn.BeginAnimation(UIElement.OpacityProperty, fadeIn);
        }

        private Button GetButtonByIndex(int index) => index == 0 ? btnEco : (index == 1 ? btnClassic : btnPremium);

        private void UpdateCarList()
        {
            var cat = ServiceLocation.Categories[currentIndex];
            CarsListView.ItemsSource = cat.ListeVoitures;
        }

        private void Eco_Click(object sender, RoutedEventArgs e) => UpdateCarList();
        private void Classic_Click(object sender, RoutedEventArgs e) => UpdateCarList();
        private void Premium_Click(object sender, RoutedEventArgs e) => UpdateCarList();

        private void RentSpecificCar_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Voiture selectedCar = btn.Tag as Voiture;

            if (selectedCar != null)
            {
                // ================= CHECK 1: ALREADY RENTED? =================
                // Verify if the user already has this specific model in their history
                var activeRentals = ServiceLocation.GetActiveRentals(currentUser);
                bool alreadyRented = activeRentals.Any(loc => loc.Voiture.Modele == selectedCar.Modele);

                if (alreadyRented)
                {
                    MessageBox.Show(
                        $"Vous avez déjà une location en cours pour la {selectedCar.Modele}.\nVeuillez la retourner avant de pouvoir la louer à nouveau.",
                        "Action Impossible",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return; // STOP HERE: Do not go to the next page
                }

                // ================= CHECK 2: STOCK AVAILABLE? =================
                if (selectedCar.Disponible > 0)
                {
                    // All checks passed! Go to rental page
                    locationpage locPage = new locationpage(currentUser, selectedCar, this);
                    this.NavigationService.Navigate(locPage);
                }
                else
                {
                    // Stock is 0
                    MessageBox.Show(
                        $"Désolé, la {selectedCar.Modele} n'est plus disponible pour le moment.",
                        "Rupture de stock",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                }
            }
        }
    }
}