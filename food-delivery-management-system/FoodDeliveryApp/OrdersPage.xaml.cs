using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace FoodDeliveryApp
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();

            // Load data after page is fully loaded
            this.Loaded += OrdersPage_Loaded;
        }

        private void OrdersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadFoodItems();
            LoadOrders();
        }

        private void LoadFoodItems()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(App.ConnectionString))
                {
                    conn.Open();
                    string query = "SELECT ItemID, ItemName, Price FROM FoodItems";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    cmbFoodItem.Items.Clear();

                    while (reader.Read())
                    {
                        cmbFoodItem.Items.Add(new FoodItem
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Price = reader.GetDecimal(2)
                        });
                    }

                    cmbFoodItem.DisplayMemberPath = "Name";

                    if (cmbFoodItem.Items.Count > 0)
                        cmbFoodItem.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading food items: " + ex.Message);
            }
        }

        private void LoadOrders(string statusFilter = "All Orders")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(App.ConnectionString))
                {
                    conn.Open();

                    string query = "SELECT OrderID, CustomerName, FoodItem, Quantity, TotalPrice, Status FROM Orders";

                    if (statusFilter != "All Orders")
                        query += " WHERE Status = @status";

                    query += " ORDER BY OrderID DESC";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);

                    if (statusFilter != "All Orders")
                        adapter.SelectCommand.Parameters.AddWithValue("@status", statusFilter);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // YAHAN ERROR AA RAHA THA - AB FIXED
                    if (dgOrders != null)
                    {
                        dgOrders.ItemsSource = dt.DefaultView;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message);
            }
        }

        private void btnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Please enter client name");
                return;
            }

            if (cmbFoodItem.SelectedItem == null)
            {
                MessageBox.Show("Please select a food item");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Please enter quantity");
                return;
            }

            string customerName = txtCustomerName.Text.Trim();
            FoodItem selectedItem = (FoodItem)cmbFoodItem.SelectedItem;

            if (!int.TryParse(txtQuantity.Text.Trim(), out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Please enter valid quantity");
                return;
            }

            decimal totalPrice = selectedItem.Price * quantity;

            try
            {
                using (SqlConnection conn = new SqlConnection(App.ConnectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO Orders (CustomerName, FoodItem, Quantity, TotalPrice, Status) VALUES (@name, @item, @qty, @price, 'Pending')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@name", customerName);
                    cmd.Parameters.AddWithValue("@item", selectedItem.Name);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@price", totalPrice);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Order placed successfully!");

                    txtCustomerName.Text = "";
                    txtQuantity.Text = "";

                    LoadOrders();
                    LoadFoodItems();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void cmbFilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbFilterStatus != null && cmbFilterStatus.SelectedItem != null)
            {
                string selectedStatus = (cmbFilterStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All Orders";
                LoadOrders(selectedStatus);
            }
        }

        private void dgOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Not needed
        }

        public class FoodItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal Price { get; set; }
        }
    }
} 