
﻿using System;
using System.Linq;
using MiniECommerce.Models;
using MiniECommerce.Data;
using System.Collections.Generic;

namespace MiniECommerce
{
    class Program
    {
        static void Main(string[] args)
        {
            Database.Load();
            while (true)
            {
                Console.WriteLine("\n==== MENU ====");
                Console.WriteLine("1.Create Product");
                Console.WriteLine("2.Delete Product");
                Console.WriteLine("3.Get Product By Id");
                Console.WriteLine("4.Show All Product");
                Console.WriteLine("5.Refill Product");
                Console.WriteLine("6.Order Product");
                Console.WriteLine("7.Show All Orders");
                Console.WriteLine("8.Change Order Status");
                Console.WriteLine("0.Exit");
                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateProduct(); break;
                    case "2": DeleteProduct(); break;
                    case "3": GetProductById(); break;
                    case "4": ShowAllProducts(); break;
                    case "5": RefillProduct(); break;
                    case "6": OrderProduct(); break;
                    case "7": ShowAllOrders(); break;
                    case "8": ChangeOrderStatus(); break;
                    case "0": return;
                    default: Console.WriteLine("Wrong choice"); break;
                }
            }
        }

        // ---- MENU METHODS ----
        static void CreateProduct()
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) || Database.Products.Any(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("Invalid or already existing name.");
                return;
            }

            Console.Write("Price: ");
            if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
            {
                Console.WriteLine("Invalid price.");
                return;
            }

            Console.Write("Stock: ");
            if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0)
            {
                Console.WriteLine("Invalid stock.");
                return;
            }

            var product = new Product(name, price, stock);
            Database.Products.Add(product);
            Database.SaveProducts();
            Console.WriteLine("Product created successfully.");
        }

        static void DeleteProduct()
        {
            Console.Write("Product Id: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var product = Database.Products.FirstOrDefault(p => p.Id == id);
                if (product == null) { Console.WriteLine("Not found."); return; }

                Database.Products.Remove(product);
                Database.SaveProducts();
                Console.WriteLine("Product deleted.");
            }
        }

        static void GetProductById()
        {
            Console.Write("Product Id: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var product = Database.Products.FirstOrDefault(p => p.Id == id);
                if (product == null) Console.WriteLine("Not found.");
                else product.PrintInfo();
            }
        }

        static void ShowAllProducts()
        {
            foreach (var p in Database.Products)
                p.PrintInfo();
        }

        static void RefillProduct()
        {
            Console.Write("Product Id: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var product = Database.Products.FirstOrDefault(p => p.Id == id);
                if (product == null) { Console.WriteLine("Product not found."); return; }

                Console.Write("Add stock: ");
                if (!int.TryParse(Console.ReadLine(), out int addStock) || addStock < 0)
                {
                    Console.WriteLine("Invalid stock.");
                    return;
                }
                product.Stock += addStock;
                Database.SaveProducts();
                Console.WriteLine("Stock updated.");
            }
        }

        static void OrderProduct()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                Console.WriteLine("Invalid email.");
                return;
            }

            var order = new Order(email);

            while (true)
            {
                Console.Write("Product Id (0 to finish): ");
                if (!int.TryParse(Console.ReadLine(), out int pid) || pid == 0) break;

                var product = Database.Products.FirstOrDefault(p => p.Id == pid);
                if (product == null || product.Stock == 0) { Console.WriteLine("Product not available."); continue; }

                Console.Write("Count: ");
                if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
                {
                    Console.WriteLine("Invalid count.");
                    continue;
                }

                if (count > product.Stock)
                {
                    Console.WriteLine("Not enough stock.");
                    continue;
                }

                var orderItem = new OrderItem(product, count);
                order.Items.Add(orderItem);
                product.Stock -= count;
                Database.SaveProducts();

                Console.WriteLine("Added to order.");
            }

            if (order.Items.Any())
            {
                Database.Orders.Add(order);
                Database.SaveOrders();
                Console.WriteLine("Order created successfully.");
            }
            else
            {
                Console.WriteLine("Order is empty.");
            }
        }

        static void ShowAllOrders()
        {
            foreach (var o in Database.Orders)
                o.PrintInfo();
        }

        static void ChangeOrderStatus()
        {
            Console.Write("Order Id: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var order = Database.Orders.FirstOrDefault(o => o.Id == id);
                if (order == null) { Console.WriteLine("Order not found."); return; }

                Console.WriteLine("Choose Status: 0.Pending, 1.Confirmed, 2.Completed");
                if (int.TryParse(Console.ReadLine(), out int st) && st >= 0 && st <= 2)
                {
                    order.Status = (OrderStatus)st;
                    Database.SaveOrders();
                    Console.WriteLine("Order status updated.");
                }
                else Console.WriteLine("Invalid status.");
            }
        }
    }
}

