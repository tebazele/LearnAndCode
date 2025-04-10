class Item:
    def __init__(self, name: str, price: float, quantity: int):
        self.name = name
        self.price = price
        self.quantity = quantity

    def total_price(self) -> float:
        # Calculates total price for the item
        return self.price * self.quantity

class InventoryManager:
    def __init__(self):
        self.inventory = {"apple": 100, "banana": 50}

    def is_in_stock(self, name: str, quantity: int) -> bool:
        # Checks if enough stock is available
        return self.inventory.get(name, 0) >= quantity

    def reduce_stock(self, name: str, quantity: int):
        # Reduces the stock after adding an item
        if name in self.inventory:
            self.inventory[name] -= quantity

    def get_inventory_status(self) -> str:
        # Returns a string representation of the current inventory status
        status = "Inventory Status:\n"
        for item, qty in self.inventory.items():
            status += f"{item}: {qty} remaining\n"
        return status


class OrderProcessor:
    def __init__(self, order_id: int, customer_name: str, inventory_manager: InventoryManager):
        self.order_id = order_id
        self.customer_name = customer_name
        self.items = []  # list of Item objects
        self.discount = 0.0
        self.inventory_manager = inventory_manager

    def add_item(self, name: str, price: float, quantity: int):
        # Adds an item to the order if available in inventory
        if self.inventory_manager.is_in_stock(name, quantity):
            item = Item(name, price, quantity)
            self.items.append(item)
            self.inventory_manager.reduce_stock(name, quantity)
        else:
            print(f"Not enough {name} in stock")

    def set_discount(self, discount: float):
        # Sets the discount amount for the order
        self.discount = discount

    def calculate_total(self) -> float:
        # Calculates the total cost of the order after discount
        total = sum(item.total_price() for item in self.items)
        return total - self.discount

    def generate_invoice(self) -> str:
        # Generates a string representation of the order invoice
        invoice = f"Invoice for Order #{self.order_id}\n"
        invoice += f"Customer: {self.customer_name}\n"
        invoice += "Items:\n"
        for item in self.items:
            invoice += f"{item.name} - {item.quantity} x ${item.price:.2f} = ${item.total_price():.2f}\n"
        invoice += f"Discount: ${self.discount:.2f}\n"
        invoice += f"Total: ${self.calculate_total():.2f}\n"
        return invoice


if __name__ == "__main__":
    inventory = InventoryManager()
    order = OrderProcessor(1, "John Doe", inventory)
    order.add_item("apple", 1.0, 5)
    order.add_item("banana", 0.5, 3)
    order.set_discount(2.0)
    print(order.generate_invoice())
    print(inventory.get_inventory_status())
