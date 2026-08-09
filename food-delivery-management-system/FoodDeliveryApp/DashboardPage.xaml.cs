using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Controls;

namespace FoodDeliveryApp
{
    public partial class DashboardPage : Page
    {
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FoodDeliveryDB;Integrated Security=True;TrustServerCertificate=True;";

        public DashboardPage()
        {
            InitializeComponent();
            LoadDashboardStats();
            LoadRecentOrders();
        }

        private void LoadDashboardStats()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Total Orders
                    SqlCommand cmdOrders = new SqlCommand("SELECT COUNT(*) FROM Orders", conn);
                    txtTotalOrders.Text = cmdOrders.ExecuteScalar().ToString();

                    // Total Items
                    SqlCommand cmdItems = new SqlCommand("SELECT COUNT(*) FROM FoodItems", conn);
                    txtTotalItems.Text = cmdItems.ExecuteScalar().ToString();

                    // Total Revenue
                    SqlCommand cmdRevenue = new SqlCommand("SELECT ISNULL(SUM(TotalPrice), 0) FROM Orders", conn);
                    decimal revenue = (decimal)cmdRevenue.ExecuteScalar();
                    txtTotalRevenue.Text = "Rs. " + revenue.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                txtTotalOrders.Text = "Error";
                txtTotalItems.Text = "Error";
                txtTotalRevenue.Text = "Error";
            }
        }

        private void LoadRecentOrders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT TOP 5 OrderID, CustomerName, FoodItem, Quantity, TotalPrice, Status FROM Orders ORDER BY OrderID DESC";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgRecentOrders.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                // Handle error silently
            }
        }
    }
}