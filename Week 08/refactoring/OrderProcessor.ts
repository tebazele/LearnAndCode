class OrderProcessor {
    private orderId: number;
    private items: { name: string; price: number; quantity: number }[] = [];
    private inventory: Map<string, number> = new Map();
    private discount: number = 0;
    private customerName: string;
  
    constructor(orderId: number, customerName: string) {
      this.orderId = orderId;
      this.customerName = customerName;
      this.inventory.set("apple", 100);
      this.inventory.set("banana", 50);
    }
  
    public addItem(name: string, price: number, quantity: number): void {
      if (this.inventory.get(name)! >= quantity) {
        this.items.push({ name, price, quantity });
        this.inventory.set(name, this.inventory.get(name)! - quantity);
      } else {
        console.log(`Not enough ${name} in stock`);
      }
    }
  
    public setDiscount(discount: number): void {
      this.discount = discount;
    }
  
    public calculateTotal(): number {
      let total = 0;
      for (const item of this.items) {
        total += item.price * item.quantity;
      }
      return total - this.discount;
    }
  
    public generateInvoice(): string {
      let invoice = `Invoice for Order #${this.orderId}\n`;
      invoice += `Customer: ${this.customerName}\n`;
      invoice += "Items:\n";
      for (const item of this.items) {
        invoice += `${item.name} - ${item.quantity} x $${item.price} = $${item.price * item.quantity}\n`;
      }
      invoice += `Discount: $${this.discount}\n`;
      invoice += `Total: $${this.calculateTotal()}\n`;
      return invoice;
    }
  
    public getInventoryStatus(): string {
      let status = "Inventory Status:\n";
      for (const [item, qty] of this.inventory) {
        status += `${item}: ${qty} remaining\n`;
      }
      return status;
    }
  }
  
  const order = new OrderProcessor(1, "John Doe");
  order.addItem("apple", 1, 5);
  order.addItem("banana", 0.5, 3);
  order.setDiscount(2);
  console.log(order.generateInvoice());
  console.log(order.getInventoryStatus());