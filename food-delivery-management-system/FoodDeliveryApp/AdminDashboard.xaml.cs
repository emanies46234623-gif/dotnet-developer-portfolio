using System;
using System.Windows;
using System.Windows.Controls;

namespace FoodDeliveryApp
{
    public partial class AdminDashboard : Window
    {
        public AdminDashboard()
        {
            InitializeComponent();
            LoadDateTime();

            // ✅ YAHAN USERNAME SET KAREIN
            SetLoggedInUser();

            MainFrame.Navigate(new DashboardPage());
        }

        private void LoadDateTime()
        {
            System.Windows.Threading.DispatcherTimer timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => txtDateTime.Text = DateTime.Now.ToString("dddd, dd MMM yyyy hh:mm tt");
            timer.Start();
        }

        // ✅ USERNAME SET KARNE KA FUNCTION
        private void SetLoggedInUser()
        {
            if (!string.IsNullOrEmpty(App.LoggedInUser))
            {
                txtLoggedInUser.Text = App.LoggedInUser;
            }
            else
            {
                txtLoggedInUser.Text = "Admin";
            }
        }

        private void btnDashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DashboardPage());
        }

        private void btnMenu_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MenuPage());
        }

        private void btnOrders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrdersPage());
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show("Are you sure you want to logout?", "Confirm",
                                                       MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // ✅ LOGOUT PAR USERNAME CLEAR KAREIN
                App.LoggedInUser = "";

                LoginWindow login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}