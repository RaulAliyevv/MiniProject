
using System;

namespace MiniECommerce.Models
{
    public class Product
    {
        private static int _lastId = 0;

        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }

        public Product(string name, double price, int stock)
        {
            Id = ++_lastId;
            Name = name;
            Price = price;
            Stock = stock;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Price: {Price}, Stock: {Stock} {(Stock == 0 ? "Out of Stock" : "")}");
        }

        public static void SetLastId(int id) => _lastId = id;
    }
}
