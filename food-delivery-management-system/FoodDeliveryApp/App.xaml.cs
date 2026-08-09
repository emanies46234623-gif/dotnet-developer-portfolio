using System;
using System.Windows;

namespace FoodDeliveryApp
{
    public partial class App : Application
    {
        // Connection String
        public static string ConnectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=FoodDeliveryDB;Integrated Security=True;TrustServerCertificate=True;";

        // ✅ LOGGED IN USERNAME - GLOBAL VARIABLE
        public static string LoggedInUser = "";
    }
}