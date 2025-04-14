
# Alihan Baysal Week 9 Systems Assignment

## Project Overview

This project fetches the daily LeetCode question and sends it to a Microsoft Teams channel via a webhook, demonstrating modular system design and technical excellence.

## Refactoring Changes

### Issues with Original Implementation:
- All functionality was in a single function.
- Hard-coded values and no error handling.
- Limited modularity.

### Refactored Implementation:
The code was refactored to improve modularity, maintainability, and clarity:

- **LeetCodeService**: Fetches daily question from LeetCode.
- **AdaptiveCardBuilder**: Builds an Adaptive Card payload.
- **NotificationService**: Sends the Adaptive Card to Teams via a webhook.

### Code:
```javascript
// config.js
export const CONFIG = {
  LEETCODE_URL: 'https://leetcode.com/problemset/',
  WEBHOOK_URL: 'https://prod-05.centralindia.logic.azure.com/...'
};

// leetcodeService.js
export class LeetCodeService {
  async fetchDailyQuestion(page) {
    try {
      await page.goto(CONFIG.LEETCODE_URL);
      await page.waitForSelector('text=Top Interview 150', { state: 'visible' });
      await page.locator('svg.cursor-pointer').first().click();
      await page.waitForSelector('text=Daily Question', { state: 'visible' });
      
      const title = await page.locator('div.text-title-large a').textContent();
      const difficulty = await page.locator('div.relative.inline-flex').first().textContent();
      const body = await page.locator('div.elfjS').first().textContent();
      
      return {
        title: title?.trim(),
        difficulty: difficulty?.trim(),
        body: body?.trim(),
        url: page.url()
      };
    } catch (error) {
      throw new Error('Failed to retrieve daily question from LeetCode');
    }
  }
}

// cardBuilder.js
export class AdaptiveCardBuilder {
  buildQuestionCard(questionDetails) {
    return {
      text: "New Daily Question of the Day!",
      attachments: [
        {
          "contentType": "application/vnd.microsoft.card.adaptive",
          "content": {
            "$schema": "http://adaptivecards.io/schemas/adaptive-card.json",
            "type": "AdaptiveCard",
            "version": "1.3",
            "body": [
              { "type": "TextBlock", "text": "🧐 **Question of the Day**", "weight": "bolder", "size": "extraLarge", "color": "accent" },
              { "type": "TextBlock", "text": `${questionDetails.title}`, "wrap": true, "size": "extraLarge", "weight": "bolder", "color": "good" },
              { "type": "TextBlock", "text": `**Difficulty**: ${questionDetails.difficulty}`, "wrap": true, "size": "large", "weight": "default" },
              { "type": "TextBlock", "text": `${questionDetails.body}`, "wrap": true, "size": "large", "weight": "default" },
              { "type": "TextBlock", "text": "Please discuss your thoughts and solutions below! 👇", "wrap": true, "size": "large", "weight": "bolder", "color": "accent" }
            ],
            "actions": [{ "type": "Action.OpenUrl", "title": "Go to Daily Question", "url": questionDetails.url }]
          }
        }
      ]
    };
  }
}

// notificationService.js
import axios from 'axios';
import { CONFIG } from './config';

export class NotificationService {
  async sendNotification(payload) {
    try {
      await axios.post(CONFIG.WEBHOOK_URL, payload);
    } catch (error) {
      throw new Error('Failed to send notification');
    }
  }
}

// dailyQuestion.spec.js
import { test } from '@playwright/test';
import { LeetCodeService } from './leetcodeService';
import { AdaptiveCardBuilder } from './cardBuilder';
import { NotificationService } from './notificationService';

test('Send Daily Question', async ({ page }) => {
  const leetCodeService = new LeetCodeService();
  const cardBuilder = new AdaptiveCardBuilder();
  const notificationService = new NotificationService();
  
  try {
    const questionDetails = await leetCodeService.fetchDailyQuestion(page);
    const adaptiveCardPayload = cardBuilder.buildQuestionCard(questionDetails);
    await notificationService.sendNotification(adaptiveCardPayload);
  } catch (error) {
    test.fail();
  }
});
```

## Refactoring Rationale

1. **Separation of Concerns**: Divided the functionality into service classes with clear responsibilities.
2. **Extracted Configuration**: Moved URLs and config values into a separate file.
3. **Error Handling**: Added `try/catch` blocks at each service layer.
4. **Single Responsibility**: Each service and class has a clear, focused task.

## Benefits of the Refactor

- **Better Testability**: Each service is independently testable.
- **Easier Maintenance**: Changes are isolated to specific components.
- **Clearer Structure**: Code is easier to read and extend.
- **Improved Error Handling**: Each layer has dedicated error handling.

## Quality Manifesto Alignment

This refactor improves the system's maintainability and readability, adhering to clean code principles and modular design, ensuring future scalability and robustness.

## Assignment that we were given to refactor besides my own project

```cs
public class Item
{
    public string Name { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
}

public class Order
{
    private int orderId;
    private string customerName;
    private List<Item> items = new List<Item>();
    private double discount = 0;

    public Order(int orderId, string customerName)
    {
        this.orderId = orderId;
        this.customerName = customerName;
    }

    public void AddItem(Item item)
    {
        items.Add(item);
    }

    public void SetDiscount(double discount)
    {
        this.discount = discount;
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

    public int GetOrderId() => orderId;
    public string GetCustomerName() => customerName;
    public List<Item> GetItems() => items;
    public double GetDiscount() => discount;
}

public class Inventory
{
    private Dictionary<string, int> inventory = new Dictionary<string, int>();

    public Inventory()
    {
        inventory["apple"] = 100;
        inventory["banana"] = 50;
    }

    public bool CheckAvailability(string itemName, int quantity)
    {
        return inventory.ContainsKey(itemName) && inventory[itemName] >= quantity;
    }

    public void RemoveFromInventory(string itemName, int quantity)
    {
        if (CheckAvailability(itemName, quantity))
        {
            inventory[itemName] -= quantity;
        }
    }

    public Dictionary<string, int> GetInventoryStatus()
    {
        return new Dictionary<string, int>(inventory);
    }
}

public class InvoiceGenerator
{
    public string GenerateInvoice(Order order)
    {
        var invoice = new StringBuilder();
        invoice.AppendLine($"Invoice for Order #{order.GetOrderId()}");
        invoice.AppendLine($"Customer: {order.GetCustomerName()}");
        invoice.AppendLine("Items:");
        foreach (var item in order.GetItems())
        {
            invoice.AppendLine($"{item.Name} - {item.Quantity} x ${item.Price:F2} = ${item.Price * item.Quantity:F2}");
        }
        invoice.AppendLine($"Discount: ${order.GetDiscount():F2}");
        invoice.AppendLine($"Total: ${order.CalculateTotal():F2}");
        return invoice.ToString();
    }
}

public class OrderProcessor
{
    private Order order;
    private Inventory inventory;
    private InvoiceGenerator invoiceGenerator;

    public OrderProcessor(int orderId, string customerName)
    {
        this.order = new Order(orderId, customerName);
        this.inventory = new Inventory();
        this.invoiceGenerator = new InvoiceGenerator();
    }

    public void AddItem(string name, double price, int quantity)
    {
        if (inventory.CheckAvailability(name, quantity))
        {
            order.AddItem(new Item { Name = name, Price = price, Quantity = quantity });
            inventory.RemoveFromInventory(name, quantity);
        }
        else
        {
            Console.WriteLine($"Not enough {name} in stock");
        }
    }

    public void SetDiscount(double discount)
    {
        order.SetDiscount(discount);
    }

    public double CalculateTotal()
    {
        return order.CalculateTotal();
    }

    public string GenerateInvoice()
    {
        return invoiceGenerator.GenerateInvoice(order);
    }

    public string GetInventoryStatus()
    {
        var status = new StringBuilder("Inventory Status:");
        foreach (var kvp in inventory.GetInventoryStatus())
        {
            status.AppendLine($"{kvp.Key}: {kvp.Value} remaining");
        }
        return status.ToString();
    }

    public static void Main(string[] args)
    {
        OrderProcessor processor = new OrderProcessor(1, "John Doe");
        processor.AddItem("apple", 1.0, 5);
        processor.AddItem("banana", 0.5, 3);
        processor.SetDiscount(2.0);
        Console.WriteLine(processor.GenerateInvoice());
        Console.WriteLine(processor.GetInventoryStatus());
    }
}
```
1. Split the monolithic OrderProcessor into four focused components: Item, Order, Inventory, and InvoiceGenerator.
2. Used composition pattern to combine these components in the main OrderProcessor class.
3. Each component now has a single responsibility with proper encapsulation.

4. Maintained the same public interface so client code remains unchanged.
