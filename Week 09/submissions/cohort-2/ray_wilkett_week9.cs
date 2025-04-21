
using System;
using System.Collections.Generic;

namespace OrderProcessingApp
{
    // Inventory item class
    public class InventoryItem
    {
        public int ItemId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }

        public bool ReduceStock(int quantity)
        {
            if (Stock >= quantity)
            {
                Stock -= quantity;
                return true;
            }
            return false;
        }
    }

    // Order class
    public class Order
    {
        public int OrderId { get; set; }
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public decimal TotalAmount { get; private set; }

        public void AddItem(InventoryItem item, int quantity)
        {
            if (item.ReduceStock(quantity))
            {
                OrderItems.Add(new OrderItem
                {
                    Item = item,
                    Quantity = quantity,
                    Subtotal = item.Price * quantity
                });
                TotalAmount += item.Price * quantity;
            }
            else
            {
                Console.WriteLine($"Insufficient stock for item: {item.Name}");
            }
        }
    }

    // Order item class
    public class OrderItem
    {
        public InventoryItem Item { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
    }

    // Inventory class
    public class Inventory
    {
        public List<InventoryItem> Items { get; set; } = new List<InventoryItem>();

        public InventoryItem GetItemById(int itemId)
        {
            return Items.Find(item => item.ItemId == itemId);
        }
    }

    // Example program
    class Program
    {
        static void Main(string[] args)
        {
            // Set up inventory
            var inventory = new Inventory();
            inventory.Items.Add(new InventoryItem { ItemId = 1, Name = "apple", Price = 1000m, Stock = 10 });
            inventory.Items.Add(new InventoryItem { ItemId = 2, Name = "banana", Price = 25m, Stock = 50 });

            // Create an order
            var order = new Order { OrderId = 1 };

            var item = inventory.GetItemById(1); 
            order.AddItem(item, 2);

            item = inventory.GetItemById(2); 
            order.AddItem(item, 5);

            // Print order details
            Console.WriteLine($"Order ID: {order.OrderId}");
            Console.WriteLine("Items:");
            foreach (var orderItem in order.OrderItems)
            {
                Console.WriteLine($" - {orderItem.Item.Name} x {orderItem.Quantity} = {orderItem.Subtotal:C}");
            }
            Console.WriteLine($"Total: {order.TotalAmount:C}");
        }
    }
}