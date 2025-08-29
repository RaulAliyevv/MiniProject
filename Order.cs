namespace MiniECommerce.Models
{
    public class Order
    {
        private static int _lastId = 0;

        public int Id { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public double Total => Items.Sum(i => i.SubTotal);
        public string Email { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public DateTime OrderedAt { get; set; } = DateTime.Now;

        public Order(string email)
        {
            Id = ++_lastId;
            Email = email;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"\nOrder Id: {Id}, Email: {Email}, Status: {Status}, Date: {OrderedAt}, Total: {Total}");
            foreach (var item in Items)
            {
                Console.WriteLine($"   Product: {item.Product.Name}, Count: {item.Count}, Price: {item.Price}, SubTotal: {item.SubTotal}");
            }
        }

        public static void SetLastId(int id) => _lastId = id;
    }
}
