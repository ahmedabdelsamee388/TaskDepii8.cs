using System;
using System.Collections.Generic;
using System.Linq;

namespace OrdersFilteringTask
{
    // Order Class
    class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public double TotalPrice { get; set; }
        public DateTime Date { get; set; }
        public bool IsDelivered { get; set; }

        public void Print()
        {
            Console.WriteLine($"Id: {Id}");
            Console.WriteLine($"Customer: {CustomerName}");
            Console.WriteLine($"Price: {TotalPrice}");
            Console.WriteLine($"Date: {Date.ToShortDateString()}");
            Console.WriteLine($"Delivered: {IsDelivered}");
            Console.WriteLine("---------------------------");
        }
    }

    class Program
    {
        static void PrintOrders(IEnumerable<Order> orders)
        {
            foreach (var order in orders)
            {
                order.Print();
            }
        }

        static void Main(string[] args)
        {
            // Collection of Orders
            List<Order> orders = new List<Order>()
            {
                new Order{ Id=1, CustomerName="Ahmed", TotalPrice=1500, Date=new DateTime(2024,5,1), IsDelivered=true },
                new Order{ Id=2, CustomerName="Ali", TotalPrice=700, Date=new DateTime(2024,6,10), IsDelivered=false },
                new Order{ Id=3, CustomerName="Ahmed", TotalPrice=2500, Date=new DateTime(2024,7,15), IsDelivered=true },
                new Order{ Id=4, CustomerName="Mona", TotalPrice=900, Date=new DateTime(2024,3,20), IsDelivered=false },
                new Order{ Id=5, CustomerName="Sara", TotalPrice=3000, Date=new DateTime(2024,8,5), IsDelivered=true }
            };

            // ===============================
            // Filter 1 => By Customer Name
            // ===============================
            Console.WriteLine("Filter By CustomerName = Ahmed");
            var byCustomer = orders.Where(o => o.CustomerName == "Ahmed");
            PrintOrders(byCustomer);

            // ===============================
            // Filter 2 => Is Delivered
            // ===============================
            Console.WriteLine("Filter Delivered Orders");
            var delivered = orders.Where(o => o.IsDelivered);
            PrintOrders(delivered);

            // ===============================
            // Filter 3 => Price > 1000
            // ===============================
            Console.WriteLine("Filter Price > 1000");
            var expensive = orders.Where(o => o.TotalPrice > 1000);
            PrintOrders(expensive);

            // ===============================
            // Filter 4 => Before Specific Date
            // ===============================
            Console.WriteLine("Filter Before 1/6/2024");
            DateTime beforeDate = new DateTime(2024, 6, 1);
            var before = orders.Where(o => o.Date < beforeDate);
            PrintOrders(before);

            // ===============================
            // Filter 5 => After Specific Date
            // ===============================
            Console.WriteLine("Filter After 1/6/2024");
            DateTime afterDate = new DateTime(2024, 6, 1);
            var after = orders.Where(o => o.Date > afterDate);
            PrintOrders(after);
        }
    }
}
