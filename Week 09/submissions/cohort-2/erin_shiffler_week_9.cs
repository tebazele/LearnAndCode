using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class OrderProcessor
{
    private int orderId;
    private Dictionary<string, int> inventory = new Dictionary<string, int>();
    private string customerName;

    public OrderProcessor(int orderId, string customerName)
    {
        this.orderId = orderId;
        this.customerName = customerName;
        this.inventory["apple"] = 100;
        this.inventory["banana"] = 50;
    }

    public static void Main(string[] args)
    {
        OrderProcessor order = new OrderProcessor(1, "John Doe");
        Inventory inventory = new Inventory;
        Invoice invoice = new Invoice;
        inventory.AddItem("apple", 1.0, 5);
        inventory.AddItem("banana", 0.5, 3);
        invoice.SetDiscount(2.0);
        Console.WriteLine(invoice.GenerateInvoice());
        Console.WriteLine(inventory.GetInventoryStatus());
    }
}

public class Invoice 
{
    private double discount = 0;
    private List<Item> items = new List<Item>();
    private int orderId;
    private string customerName;

    public double CalculateTotal()
    {
        double total = 0;
        foreach (var item in items)
        {
            total += item.Price * item.Quantity;
        }
        return total - discount;
    }

    public string GenerateInvoice()
    {
        var invoice = new StringBuilder();
        invoice.AppendLine($"Invoice for Order #{orderId}");
        invoice.AppendLine($"Customer: {customerName}");
        invoice.AppendLine("Items:");
        foreach (var item in items)
        {
            invoice.AppendLine($"{item.Name} - {item.Quantity} x ${item.Price:F2} = ${item.Price * item.Quantity:F2}");
        }
        invoice.AppendLine($"Discount: ${discount:F2}");
        invoice.AppendLine($"Total: ${CalculateTotal():F2}");
        return invoice.ToString();
    }

    public void SetDiscount(double discount)
    {
        this.discount = discount;
    }

}

public class Item
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
}

public class Inventory
{
    private Dictionary<string, int> inventory = new Dictionary<string, int>();
    private List<Item> items = new List<Item>();

    public string GetInventoryStatus()
    {
        var status = new StringBuilder("Inventory Status:");
        foreach (var kvp in inventory)
        {
            status.AppendLine($"{kvp.Key}: {kvp.Value} remaining");
        }
        return status.ToString();
    }

    public void AddItem(string name, double price, int quantity)
    {
        if (inventory.ContainsKey(name) && inventory[name] >= quantity)
        {
            items.Add(new Item { Name = name, Price = price, Quantity = quantity });
            inventory[name] -= quantity;
        }
        else
        {
            Console.WriteLine($"Not enough {name} in stock");
        }
    }
}
