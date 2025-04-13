using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


public class Item
{

    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public Item(string name, double price, int quantity)
    {
        this.Name = name;
        this.Price = price;
        this.Quantity = quantity;
    }
}

//create an inventory class
public class Inventory
{
    private Dictionary<string, Item> inventory;

    public Inventory()
    {
       this.inventory = new Dictionary<string, Item>();
    }

    public void addItem(Item newItem)
    {
        if (this.inventory.ContainsKey(newItem.Name))
        {
            this.inventory[newItem.Name].Quantity = this.inventory[newItem.Name].Quantity + newItem.Quantity;
        }
        else
        {
            this.inventory[newItem.Name] = newItem;
        }
    }

    public string GetInventoryStatus()
    {
        var status = new StringBuilder("Inventory Status:");
        foreach (var kvp in inventory)
        {
            status.AppendLine($"{kvp.Key}: {kvp.Value.Quantity} remaining");
        }
        return status.ToString();
    }
}

 //Create a class for an order
public class Order{
    public int orderId {get;}
    public List<Item> items {get;} = new List<Item>();
    public string customerName {get;}
    public double discount {get; set;} = 0;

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

public class OrderProcessor
{ 
    private Order order;

    public OrderProcessor(Order order)
    {
        this.order = order;
    }

    public string GenerateInvoice()
    {
        var invoice = new StringBuilder();
        invoice.AppendLine($"Invoice for Order #{this.order.orderId}");
        invoice.AppendLine($"Customer: {this.order.customerName}");
        invoice.AppendLine("Items:");
        foreach (var item in this.order.items)
        {
            invoice.AppendLine($"{item.Name} - {item.Quantity} x ${item.Price:F2} = ${item.Price * item.Quantity:F2}");
        }
        invoice.AppendLine($"Discount: ${this.order.discount:F2}");
        invoice.AppendLine($"Total: ${this.order.CalculateTotal():F2}");
        return invoice.ToString();
    }

    public void ApplyDiscount(double discount)
    {
        this.order.SetDiscount(discount);
    }

    public static void Main(string[] args)
    {
        
        Inventory inventory = new Inventory();
        inventory.addItem(new Item("apple", 1.0, 5));
        inventory.addItem(new Item("banana", 0.5, 3));

        Order order = new Order(1, "John Doe");
        order.AddItem(new Item("apple", 1.0, 5));
        order.AddItem(new Item("banana", 0.5, 3));
        
        OrderProcessor processor = new OrderProcessor(order);
        processor.ApplyDiscount(2.0);
        Console.WriteLine(processor.GenerateInvoice());
        Console.WriteLine(inventory.GetInventoryStatus());
    }
}