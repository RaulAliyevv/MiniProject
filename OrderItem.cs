
using System;

namespace MiniECommerce.Models
{
    public class OrderItem
    {
        private static int _lastId = 0;
        public int Id { get; set; }
        public Product Product { get; set; }
        public int Count { get; set; }
        public double Price { get; set; }
        public double SubTotal => Count * Price;

        public OrderItem(Product product, int count)
        {
            Id = ++_lastId;
            Product = product;
            Count = count;
            Price = product.Price;
        }
    }
}
