import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

public class OrderProcessor {
    private int orderId;
    private List<Item> items = new ArrayList<>();
    private Map<String, Integer> inventory = new HashMap<>();
    private double discount = 0;
    private String customerName;

    private static class Item {
        String name;
        double price;
        int quantity;

        Item(String name, double price, int quantity) {
            this.name = name;
            this.price = price;
            this.quantity = quantity;
        }
    }

    public OrderProcessor(int orderId, String customerName) {
        this.orderId = orderId;
        this.customerName = customerName;
        this.inventory.put("apple", 100);
        this.inventory.put("banana", 50);
    }

    public void addItem(String name, double price, int quantity) {
        if (inventory.getOrDefault(name, 0) >= quantity) {
            items.add(new Item(name, price, quantity));
            inventory.put(name, inventory.get(name) - quantity);
        } else {
            System.out.println("Not enough " + name + " in stock");
        }
    }

    public void setDiscount(double discount) {
        this.discount = discount;
    }

    public double calculateTotal() {
        double total = 0;
        for (Item item : items) {
            total += item.price * item.quantity;
        }
        return total - discount;
    }

    public String generateInvoice() {
        StringBuilder invoice = new StringBuilder();
        invoice.append("Invoice for Order #").append(orderId).append("");
        invoice.append("Customer: ").append(customerName).append("");
        invoice.append("Items:");
        for (Item item : items) {
            invoice.append(String.format("%s - %d x $%.2f = $%.2f\n",
                    item.name, item.quantity, item.price, item.price * item.quantity));
        }
        invoice.append(String.format("Discount: $%.2f\n", discount));
        invoice.append(String.format("Total: $%.2f\n", calculateTotal()));
        return invoice.toString();
    }

    public String getInventoryStatus() {
        StringBuilder status = new StringBuilder("Inventory Status:");
        for (Map.Entry<String, Integer> entry : inventory.entrySet()) {
            status.append(entry.getKey()).append(": ").append(entry.getValue()).append(" remaining");
        }
        return status.toString();
    }

    public static void main(String[] args) {
        OrderProcessor order = new OrderProcessor(1, "John Doe");
        order.addItem("apple", 1.0, 5);
        order.addItem("banana", 0.5, 3);
        order.setDiscount(2.0);
        System.out.println(order.generateInvoice());
        System.out.println(order.getInventoryStatus());
    }
}
