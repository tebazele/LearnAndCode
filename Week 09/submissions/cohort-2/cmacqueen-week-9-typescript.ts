// I broker this down into four main classes:
// * OrderProcessor is responsible for enuring all necessary steps for placing an order occur. 
//    It needs to be given a cart object to checkout.
// * InventoryManager is resposible for maintain inventory levels and preventing those limits from
//    being exceeded
// * InvoiceGenerator is responsible for creating a displayable invoice for the order 
//    (a string in this case)
// * ShoppingCart is responsible for holding the list of items that will be checked out 
//    during an order
// With a bonus class for cart items just to specify the schema for a cart item and to 
// simplify passing it around.
// InventoryManager currently stands alone, and classes that referrence it should probably either 
// create their own or ensure that it exists
// Shopping cart currently removes items from the inventory after checking that there is 
// enough inventory. It probably should not remove items from inventory
// Instead, it should only check availability. Then at checkout, OrderProcessor should 
// check availability again and remove from inventory

class OrderProcessor {
  private cart: ShoppingCart
  private invoiceGenerator:InvoiceGenerator = new InvoiceGenerator(1, "John Doe");

  constructor(cart: ShoppingCart){
    this.cart = cart;
  }

  public applyDiscount(discount: number): void {
    this.invoiceGenerator.setDiscount(discount);
  }

  public processOrder(): void {
    let items = this.cart.getItems();
    let invoiceDocument = this.invoiceGenerator.generate(items);
    console.log(invoiceDocument);
  }
}

class InventoryManager {
  private inventory: Map<string, number> = new Map();

  constructor(){
    this.inventory.set("apple", 100);
    this.inventory.set("banana", 50);
  }

  public checkQuantity(name: string, desiredQuantity: number): boolean {
    if(this.inventory.get(name)! >= desiredQuantity) {
      return true;
    } else {
      return false;
    }
  }

  public removeItem(name: string, quantity: number): void {
    this.inventory.set(name, this.inventory.get(name)! - quantity)
  }
  
  public getInventoryStatus(): string {
    let status = "Inventory Status:\n";
    for (const [item, qty] of this.inventory) {
      status += `${item}: ${qty} remaining\n`;
    }
    return status;
  }
}

class ShoppingCart {
  private items: CartItem[] = [];

  public addItem(item: CartItem): void {
    if (inventory.checkQuantity(item.name, item.quantity)) {
      this.items.push(item);
      inventory.removeItem(item.name, item.quantity);
    } else {
      console.log(`Not enough ${item.name} in stock`);
    }
  }

  public getItems(): CartItem[] {
    return this.items;
  }
}

class InvoiceGenerator {
  private orderId: number;
  private discount: number = 0;
  private customerName: string;

  constructor(orderId: number, customerName: string) {
    this.orderId = orderId;
    this.customerName = customerName;
  }

  public generate(items: CartItem[]): string {
    let invoice = `Invoice for Order #${this.orderId}\n`;
    invoice += `Customer: ${this.customerName}\n`;
    invoice += "Items:\n";
    for (const item of items) {
      invoice += `${item.name} - ${item.quantity} x $${item.price} = $${item.price * item.quantity}\n`;
    }
    invoice += `Discount: $${this.discount}\n`;
    invoice += `Total: $${this.calculateTotal(items)}\n`;
    return invoice;
  }

  public setDiscount(discount: number): void {
    this.discount = discount;
  }

  private calculateTotal(items: CartItem[]): number {
    let total = 0;
    for (const item of items) {
      total += item.price * item.quantity;
    }
    return total - this.discount;
  }
}

class CartItem {
  constructor(
    public name: string,
    public price: number,
    public quantity: number,
  ){}
}

const apple = new CartItem("apple", 1, 5);
const banana = new CartItem("banana", 0.5, 3);
const inventory = new InventoryManager();
const cart = new ShoppingCart();
cart.addItem(apple);
cart.addItem(banana);
const order = new OrderProcessor(cart);
order.applyDiscount(2);
order.processOrder();
console.log(inventory.getInventoryStatus());
