using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class OrderProcessor
{

    private class Item
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
    }

    //create an inventory class
    private class Inventory
    {
        private Dictionary<string, Item> inventory = null;

        public Inventory()
        {
          this.inventory = new Dictionary<string, Item>();
        }

        public void addItem(Item newItem)
        {
            if (this.inventory.ContainsKey(newItem.name))
            {
                this.inventory[newItem.name].quantity = this.inventory[newItem.name].quantity + newItem.quantity;
            }
            else
            {
                this.inventory[newItem.name] = newItem;
            }
        }

        public string GetInventoryStatus()
        {
            var status = new StringBuilder("Inventory Status:");
            foreach (var kvp in inventory)
            {
                status.AppendLine($"{kvp.Key}: {kvp.Value.quantity} remaining");
            }
            return status.ToString();
        }
    }

    //Create a class for an order
    private class Order{
        private int orderId {get;}
        private List<Item> items {get;} = new List<Item>();
        private string customerName {get;}
        private double discount {get;} = 0;

        public Order(int orderId, string customerName)
        {
             this.orderId = orderId;
             this.items = new List<Item>();
             this.customerName = customerName;
        }

        public void AddItem(Item item)
        {
            //if (inventory.ContainsKey(item.name) && inventory[item.name] >= quantity)
            //{
                items.Add(item);
                //inventory[name] -= quantity;
            //}
            //else
            //{
            //    Console.WriteLine($"Not enough {name} in stock");
            //}
        }

        public void SetDiscount(double discount)
        {
            this.discount = discount;
        }

        public double CalculateTotal()
        {
            double total = 0;
            foreach (var item in this.items)
            {
                total += item.Price * item.Quantity;
            }
            return total - this.discount;
        }
    }



    private double discount = 0;
    private Order order = null;
  
  //OrderProcessor class will be in charge of managing the Inventory and the Order 
    public OrderProcessor(Order order)
    {
        this.order = order;
    }

    public string GenerateInvoice(Order order)
    {
        var invoice = new StringBuilder();
        invoice.AppendLine($"Invoice for Order #{order.orderId}");
        invoice.AppendLine($"Customer: {order.customerName}");
        invoice.AppendLine("Items:");
        foreach (var item in order.items)
        {
            invoice.AppendLine($"{item.Name} - {item.Quantity} x ${item.Price:F2} = ${item.Price * item.Quantity:F2}");
        }
        invoice.AppendLine($"Discount: ${order.discount:F2}");
        invoice.AppendLine($"Total: ${order.CalculateTotal():F2}");
        return invoice.ToString();
    }

    public void ApplyDiscount(double discount)
    {
       this.order.SetDiscount(discount);
    }
    

    public static void Main(string[] args)
    {
        
        Inventory inventory = new Inventory();
        inventory.addItem("apple", 1.0, 5);
        inventory.addItem("banana", 0.5, 3);

        Order order = new Order(1, "John Doe");
        order.AddItem(new Item("apple", 1.0, 5));
        order.AddItem(new Item("banana", 0.5, 3));
        
        OrderProcessor processor = new OrderProcessor(order);
        processor.ApplyDiscount(2.0);
        Console.WriteLine(processor.GenerateInvoice());
        Console.WriteLine(inventory.GetInventoryStatus());
    }
}
