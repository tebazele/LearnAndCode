using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

private class BB_Item
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity {get; set; }
    //public double discount { get; set; }//potential design consideration
}

public class BB_OrderProcessor
{
    private int orderId;
    private Dictionary<Item, int> cart = new Dictionary<Item, int>();//cart
    private string customerName;
    //private double coupon;//could have some sort of cart specific coupon/discount. 

    public OrderProcessor(int orderId, string customerName)
    {
        this.orderId = orderId;
        this.customerName = customerName;
    }

    public void AddItemToCart(Item item, int quantity)/
    {
        if (item.quantity >= quantity)//implies we can add items
        {
            if(cart.ContainsKey(item))
            {
                cart[item].Value += quantity
            }
            else
            {
                cart.Add(item, quanitity);
                item.quantity -= quantity;
            }

        }
        else
        {
            Console.WriteLine($"Not enough {name} in stock");
        }
    }

    public double CalculateTotal()
    {
        double total = 0;
        foreach (KeyValuePair<string, int> item in cart)
        {
            total += item.Key.Price * item.Value;
        }
        return total - discount;
    }

    public void SetDiscount(double discount)
    {
        this.discount = discount;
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

    public static void Main(string[] args)
    {
        OrderProcessor order = new OrderProcessor(1, "John Doe");
        Item apple = new Item("apple", 1.0, 5);
        Item banana = new Item("banana", 0.5, 3);
        order.AddItemToCart(apple, 5);
        order.AddItemToCart(banana, 3);
        order.SetDiscount(2.0);
        Console.WriteLine(order.GenerateInvoice());
        Console.WriteLine(order.GetInventoryStatus());
    }
}


/* Changes
 * 
 * Removed Item from the OrderProcessor class. And removed the items list. The 'cart' is aptly named and handles quantity for us.
 * Inventory is currently handled in the Item class, but either an inventory class could be created to handle this. I would like 
 * to have a 'Account' class that has their own inventory. This depends on the nature of the order processor. If it is like Walmart, 
 * or for a specific company, then I would prefer an inventory class to handle quantity. If it is like Amazon or some sort of marketplace, 
 * then an account based system to handle inventory would be preferred. 
 *
 * Discounts can also be handled accordingly. For example, coupons can have specific rules and apply to the entire cart while discounts can
 * affect individual items.
 *
 */