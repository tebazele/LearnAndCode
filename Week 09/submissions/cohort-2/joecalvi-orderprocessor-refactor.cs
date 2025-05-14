using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class Item
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public Item (string name, double price, int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

}

public class Invoice
{
    private int Order;
    private string Customer;
    private List<Item> Items = new List<Item>();
    private double Discount = 0;

    public Invoice (int orderId, string customerName, List<Item> items, double discount)
    {
        Order = orderId;
        Customer = custromerName;
        Items = items;
        Discount = discount;
    }

    public string GenerateInvoice(int orderId, string custromerName, List<Item> items, double discount)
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
}

public class Order
{
    private int OrderId;
    private List<Item> Items = new List<Item>();
    private Dictionary<string, int> Inventory = new Dictionary<string, int>();
    private double Discount = 0;
    private string Customer;

    public Order(int orderId, string customerName)
    {
        OrderId = orderId;
        Customer = customerName;
        this.inventory["apple"] = 100;
        this.inventory["banana"] = 50;
    }

    public void AddItemToOrder(string name, double price, int quantity)
    {
        if (inventory.ContainsKey(name) && inventory[name] >= quantity)
        {
            items.Add(new Item(name, price, quantity));
            inventory[name] -= quantity;
        }
        else
        {
            Console.WriteLine($"Not enough {name} in stock");
        }
    }

    public void SetDiscount(double discount)
    {
        Discount = discount;
    }

    public double CalculateTotal()
    {
        double total = 0;
        foreach (var item in items)
        {
            total += item.Price * item.Quantity;
        }
        return total - discount;
    }

    public string GetInventoryStatus()
    {
        var status = new StringBuilder("Inventory Status:");
        foreach (var kvp in inventory)
        {
            status.AppendLine($"{kvp.Key}: {kvp.Value} remaining");
        }
        return status.ToString();
    }

    public static void Main(string[] args)
    {
        Order order = new Order(1, "John Doe");
        order.AddItem("apple", 1.0, 5);
        order.AddItem("banana", 0.5, 3);
        order.SetDiscount(2.0);
        Console.WriteLine(order.GenerateInvoice());
        Console.WriteLine(order.GetInventoryStatus());
    }
}