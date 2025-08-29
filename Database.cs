
using MiniECommerce.Models;
using Newtonsoft.Json;
using System.Xml;

namespace MiniECommerce.Data
{
    public static class Database
    {
        private static string productsFile = "products.json";
        private static string ordersFile = "orders.json";

        public static List<Product> Products { get; set; } = new List<Product>();
        public static List<Order> Orders { get; set; } = new List<Order>();

        public static void Load()
        {
            if (File.Exists(productsFile))
            {
                var data = File.ReadAllText(productsFile);
                Products = JsonConvert.DeserializeObject<List<Product>>(data) ?? new List<Product>();
                if (Products.Any()) Product.SetLastId(Products.Max(p => p.Id));
            }

            if (File.Exists(ordersFile))
            {
                var data = File.ReadAllText(ordersFile);
                Orders = JsonConvert.DeserializeObject<List<Order>>(data) ?? new List<Order>();
                if (Orders.Any()) Order.SetLastId(Orders.Max(o => o.Id));
            }
        }

        public static void SaveProducts()
        {
            File.WriteAllText(productsFile, JsonConvert.SerializeObject(Products, (Newtonsoft.Json.Formatting)System.Xml.Formatting.Indented));
        }

        public static void SaveOrders()
        {
            File.WriteAllText(ordersFile, JsonConvert.SerializeObject(Orders, (Newtonsoft.Json.Formatting)System.Xml.Formatting.Indented));
        }
    }
}

