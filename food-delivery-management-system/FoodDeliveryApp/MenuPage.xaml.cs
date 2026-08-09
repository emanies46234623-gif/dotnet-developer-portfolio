using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace FoodDeliveryApp
{
    public partial class MenuPage : Page
    {
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FoodDeliveryDB;Integrated Security=True;TrustServerCertificate=True;";
        private int selectedItemId = 0;

        public MenuPage()
        {
            InitializeComponent();
            LoadMenu();
        }

        private void LoadMenu()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ItemID, ItemName, Category, Price FROM FoodItems";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgMenu.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading menu: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = txtItemName.Text.Trim();
            string category = (cmbCategory.SelectedItem as ComboBoxItem)?.Content.ToString();
            string price = txtPrice.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category) || string.IsNullOrEmpty(price))
            {
                MessageBox.Show("Please fill all fields", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(price, out decimal priceValue))
            {
                MessageBox.Show("Enter valid price", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO FoodItems (ItemName, Category, Price) VALUES (@name, @cat, @price)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@cat", category);
                    cmd.Parameters.AddWithValue("@price", priceValue);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Item added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Clear form
                    txtItemName.Text = "";
                    txtPrice.Text = "";
                    cmbCategory.SelectedIndex = 0;

                    // Refresh menu
                    LoadMenu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Please select an item to delete", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this item?", "Confirm",
                                                       MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        string query = "DELETE FROM FoodItems WHERE ItemID = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", selectedItemId);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Item deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                        selectedItemId = 0;
                        LoadMenu();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dgMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgMenu.SelectedItem != null)
            {
                DataRowView row = (DataRowView)dgMenu.SelectedItem;
                selectedItemId = Convert.ToInt32(row["ItemID"]);
            }
        }
    }
}