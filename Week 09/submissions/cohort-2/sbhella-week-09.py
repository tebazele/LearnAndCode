# Inventory class now handles all inventory responsibilities
# This follows the principle of separating construction from use
class Inventory:
    def __init__(self):
        self.stock = {"apple": 100, "banana": 50}

    def is_available(self, name: str, quantity: int) -> bool:
        return self.stock.get(name, 0) >= quantity

    def remove(self, name: str, quantity: int) -> None:
        if self.is_available(name, quantity):
            self.stock[name] -= quantity

    def get_status(self) -> str:
        return "\n".join(f"{item}: {qty} remaining" for item, qty in self.stock.items())


# OrderItem class represents a single item in the order
# This improves readability and keeps item logic out of the processor
class OrderItem:
    def __init__(self, name: str, price: float, quantity: int):
        self.name = name
        self.price = price
        self.quantity = quantity

    def total_price(self) -> float:
        return self.price * self.quantity


# OrderProcessor is now focused only on managing orders
# We inject inventory so the class doesn’t construct its own dependencies
class OrderProcessor:
    def __init__(self, order_id: int, customer_name: str, inventory: Inventory):
        self.order_id = order_id
        self.customer_name = customer_name
        self.items: list[OrderItem] = []
        self.discount = 0.0
        self.inventory = inventory  # Dependency injection for flexibility

    def add_item(self, name: str, price: float, quantity: int) -> bool:
        if self.inventory.is_available(name, quantity):
            self.items.append(OrderItem(name, price, quantity))
            self.inventory.remove(name, quantity)
            return True
        return False  # Return failure instead of printing (cleaner separation)

    def set_discount(self, discount: float):
        self.discount = discount

    def calculate_total(self) -> float:
        return sum(item.total_price() for item in self.items) - self.discount

    def generate_invoice(self) -> str:
        lines = [
            f"Invoice for Order #{self.order_id}",
            f"Customer: {self.customer_name}",
            "Items:"
        ]
        for item in self.items:
            lines.append(
                f"{item.name} - {item.quantity} x ${item.price:.2f} = ${item.total_price():.2f}"
            )
        lines.append(f"Discount: ${self.discount:.2f}")
        lines.append(f"Total: ${self.calculate_total():.2f}")
        return "\n".join(lines)

if __name__ == "__main__":
    inventory = Inventory()
    order = OrderProcessor(1, "John Doe", inventory)

    if not order.add_item("apple", 1.0, 5):
        print("Not enough apples in stock.")
    if not order.add_item("banana", 0.5, 3):
        print("Not enough bananas in stock.")

    order.set_discount(2.0)

    print(order.generate_invoice())
    print("\nInventory Status:\n" + inventory.get_status())