class OrderProcessor:
    def __init__(self, order_id: int, customer_name: str):
        self.order_id = order_id
        self.customer_name = customer_name
        self.items = [] 
        self.inventory = {"apple": 100, "banana": 50}
        self.discount = 0.0

    def add_item(self, name: str, price: float, quantity: int):
        """Adds an item to the order if available in inventory."""
        if self.inventory.get(name, 0) >= quantity:
            self.items.append({"name": name, "price": price, "quantity": quantity})
            self.inventory[name] -= quantity
        else:
            print(f"Not enough {name} in stock")

    def set_discount(self, discount: float):
        """Sets the discount amount for the order."""
        self.discount = discount

    def calculate_total(self) -> float:
        """Calculates the total cost of the order after discount."""
        total = sum(item["price"] * item["quantity"] for item in self.items)
        return total - self.discount

    def generate_invoice(self) -> str:
        """Generates a string representation of the order invoice."""
        invoice = f"Invoice for Order #{self.order_id}\n"
        invoice += f"Customer: {self.customer_name}\n"
        invoice += "Items:\n"
        for item in self.items:
            item_total = item["price"] * item["quantity"]
            invoice += f"{item['name']} - {item['quantity']} x ${item['price']:.2f} = ${item_total:.2f}\n"
        invoice += f"Discount: ${self.discount:.2f}\n"
        invoice += f"Total: ${self.calculate_total():.2f}\n"
        return invoice

    def get_inventory_status(self) -> str:
        """Returns a string representation of the current inventory status."""
        status = "Inventory Status:\n"
        for item, qty in self.inventory.items():
            status += f"{item}: {qty} remaining\n"
        return status

if __name__ == "__main__":
    order = OrderProcessor(1, "John Doe")
    order.add_item("apple", 1.0, 5)
    order.add_item("banana", 0.5, 3)
    order.set_discount(2.0)
    print(order.generate_invoice())
    print(order.get_inventory_status())
