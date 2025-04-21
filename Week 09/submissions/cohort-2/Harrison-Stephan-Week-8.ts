interface IOrder {
  orderId: number;
  items: {
    name: string;
    price: number;
    quantity: number;
  }[];
  inventory: Map<string, number>;
  discount: number;
  customerName: string;
}

class Inventory {
  private order: IOrder;

  constructor(order: IOrder) {
    this.order = order;
  }

  addItem(name: string, price: number, quantity: number): void {
    if (this.order.inventory.get(name)! >= quantity) {
      this.order.items.push({ name, price, quantity });
      this.order.inventory.set(
        name,
        this.order.inventory.get(name)! - quantity
      );
    } else {
      console.log(`Not enough ${name} in stock!`);
    }
  }

  getInventoryStatus(): string {
    let status = "Inventory Status:\n";
    for (const [item, qty] of this.order.inventory) {
      status += `${item}: ${qty} remaining\n`;
    }
    return status;
  }
}

class Billing {
  private order: IOrder;

  constructor(order: IOrder) {
    this.order = order;
  }

  setDiscount(discount: number): void {
    this.order.discount = discount;
  }

  calculateTotal(): number {
    let total = 0;
    for (const item of this.order.items) {
      total += item.price * item.quantity;
    }
    return total - this.order.discount;
  }
}

class Invoices {
  private order: IOrder;

  constructor(order: IOrder) {
    this.order = order;
  }

  generateInvoice(): string {
    let invoice = `Invoice for Order #${this.order.orderId}\n`;
    invoice += `Customer: ${this.order.customerName}\n`;
    invoice += "Items:\n";
    for (const item of this.order.items) {
      invoice += `${item.name} - ${item.quantity} x $${item.price} = $${
        item.price * item.quantity
      }\n`;
    }
    invoice += `Discount: $${this.order.discount}\n`;

    const costCalcuclator = new Billing(this.order);
    invoice += `Total: $${costCalcuclator.calculateTotal()}\n`;
    return invoice;
  }
}

const initialInventory = new Map<string, number>([
  ["apple", 100],
  ["banana", 50],
]);

const order: IOrder = {
  orderId: 0,
  items: [],
  inventory: initialInventory,
  discount: 0,
  customerName: "",
};

const inventoryManager = new Inventory(order);
const costManager = new Billing(order);
const invoiceManager = new Invoices(order);

inventoryManager.addItem("apple", 1, 5);
inventoryManager.addItem("banana", 0.5, 3);
costManager.setDiscount(2);
console.log(invoiceManager.generateInvoice());
console.log(inventoryManager.getInventoryStatus());

// I separated this out into 3 classes: one to handle Inventory, one to handle Billing/Costs related things, and one to handle the Invoices
// Then I used dependency injection to make it all work.
// This is possible through the common interface that they all share of IOrder (acts as the contract)

// Dependency Injection: giving the class the things that it needs, not providing it in the class itself. This allows for better maintainability and growth of the product
// Additionally, it allows for classes to be broken up and use the same data structure.
// As long as the class relies on the same interface, or the object being passed in fits the interface it will work!
