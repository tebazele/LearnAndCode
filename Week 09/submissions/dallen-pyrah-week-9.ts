const INITIAL_APPLE_STOCK = 100;
const INITIAL_BANANA_STOCK = 50;

const APPLE_PRICE = 1;
const BANANA_PRICE = 0.5;

const DEFAULT_BULK_THRESHOLD = 10;
const DEFAULT_BULK_DISCOUNT_PERCENTAGE = 0.10;

interface IInventoryManager {
    checkStock(name: string, quantity: number): boolean;
    reduceStock(name: string, quantity: number): void;
    getStatus(): string;
}

class InventoryManager implements IInventoryManager {
    private inventory: Map<string, number> = new Map();

    constructor() {
        this.inventory.set("apple", INITIAL_APPLE_STOCK);
        this.inventory.set("banana", INITIAL_BANANA_STOCK);
    }

    public checkStock(name: string, quantity: number): boolean {
        return (this.inventory.get(name) ?? 0) >= quantity;
    }

    public reduceStock(name: string, quantity: number): void {
        if (!this.checkStock(name, quantity)) {
            throw new Error(`Insufficient stock for ${name}`);
        }

        this.inventory.set(name, this.inventory.get(name)! - quantity);
    }

    public getStatus(): string {
        let status = "Inventory Status:\n";
        for (const [item, qty] of this.inventory) {
            status += `${item}: ${qty} remaining\n`;
        }
        return status;
    }
}

interface IOrderItem {
    readonly name: string;
    readonly price: number;
    readonly quantity: number;
    getTotal(): number;
}

class OrderItem implements IOrderItem {
    public readonly name: string;
    public readonly price: number;
    public readonly quantity: number;

    constructor(name: string, price: number, quantity: number) {
        this.name = name;
        this.price = price;
        this.quantity = quantity;
    }

    public getTotal(): number {
        return this.price * this.quantity;
    }
}

interface IOrder {
    readonly orderId: number;
    readonly customerName: string;
    addItem(item: IOrderItem): void;
    setDiscount(discount: number): void;
    getItems(): ReadonlyArray<IOrderItem>;
    getDiscount(): number;
}

class Order implements IOrder {
    public readonly orderId: number;
    public readonly customerName: string;
    private items: IOrderItem[] = [];
    private discount: number = 0;

    constructor(orderId: number, customerName: string) {
        this.orderId = orderId;
        this.customerName = customerName;
    }

    public addItem(item: IOrderItem): void {
        this.items.push(item);
    }

    public setDiscount(discount: number): void {
        this.discount = discount;
    }

    public getItems(): ReadonlyArray<IOrderItem> {
        return this.items;
    }

    public getDiscount(): number {
        return this.discount;
    }
}

interface IPricingService {
    calculateSubtotal(items: ReadonlyArray<IOrderItem>): number;
    calculateTotal(items: ReadonlyArray<IOrderItem>, discount: number): number;
}

class PricingService implements IPricingService {
    public calculateSubtotal(items: ReadonlyArray<IOrderItem>): number {
        return items.reduce((total, item) => total + item.getTotal(), 0);
    }

    public calculateTotal(items: ReadonlyArray<IOrderItem>, discount: number): number {
        return this.calculateSubtotal(items) - discount;
    }
}

class BulkDiscountPricingService implements IPricingService {
    private readonly bulkThreshold: number;
    private readonly bulkDiscountPercentage: number;

    constructor(bulkThreshold: number = DEFAULT_BULK_THRESHOLD, bulkDiscountPercentage: number = DEFAULT_BULK_DISCOUNT_PERCENTAGE) {
        this.bulkThreshold = bulkThreshold;
        this.bulkDiscountPercentage = bulkDiscountPercentage;
    }

    public calculateSubtotal(items: ReadonlyArray<IOrderItem>): number {
        return items.reduce((total, item) => total + item.getTotal(), 0);
    }

    public calculateTotal(items: ReadonlyArray<IOrderItem>, discount: number): number {
        const subtotal = this.calculateSubtotal(items);
        const standardTotal = subtotal - discount;
        const totalQuantity = items.reduce((sum, item) => sum + item.quantity, 0);

        if (totalQuantity >= this.bulkThreshold) {
            console.log(`Applying ${this.bulkDiscountPercentage * 100}% bulk discount!`);
            return standardTotal * (1 - this.bulkDiscountPercentage);
        }

        return standardTotal;
    }
}

interface IInvoiceGenerator {
    generate(order: IOrder): string;
}

class InvoiceGenerator implements IInvoiceGenerator {
    private pricingService: IPricingService;

    constructor(pricingService: IPricingService) {
        this.pricingService = pricingService;
    }

    public generate(order: IOrder): string {
        const items = order.getItems();
        const discount = order.getDiscount();
        const subtotal = this.pricingService.calculateSubtotal(items);
        const total = this.pricingService.calculateTotal(items, discount);
        let invoice = this.buildInvoice(order, subtotal, total);
        return invoice;
    }

    private buildInvoice(order: IOrder, subtotal: number, total: number): string {
        let invoice = `Invoice for Order #${order.orderId}\n`;
        invoice += `Customer: ${order.customerName}\n`;
        invoice += "Items:\n";
        for (const item of order.getItems()) {
            invoice += `${item.name} - ${item.quantity} x $${item.price} = $${item.getTotal()}\n`;
        }
        invoice += `Subtotal: $${subtotal}\n`;
        invoice += `Discount: $${order.getDiscount()}\n`;
        invoice += `Total: $${total}\n`;
        return invoice;
    }
}

interface AddItemDetails {
    name: string;
    price: number;
    quantity: number;
}

interface IOrderService {
    addItemToOrder(order: IOrder, itemDetails: AddItemDetails): boolean;
}

class OrderService implements IOrderService {
    private inventoryManager: IInventoryManager;

    constructor(inventoryManager: IInventoryManager) {
        this.inventoryManager = inventoryManager;
    }

    public addItemToOrder(order: IOrder, itemDetails: AddItemDetails): boolean {
        const { name, price, quantity } = itemDetails;

        if (this.inventoryManager.checkStock(name, quantity)) {
            try {
                this.inventoryManager.reduceStock(name, quantity);
                const newItem = new OrderItem(name, price, quantity);
                order.addItem(newItem);
                return true;
            } catch (error) {
                if (error instanceof Error) {
                    console.error(`Failed to add item ${name}: ${error.message}`);
                } else {
                    console.error(`Failed to add item ${name} due to an unknown error.`);
                }
                return false;
            }
        } else {
            console.log(`Attempted to add item ${name}, but not enough in stock.`);
            return false;
        }
    }
}


const inventoryManager: IInventoryManager = new InventoryManager();
const orderService: IOrderService = new OrderService(inventoryManager);

const standardPricingService: IPricingService = new PricingService();
const bulkPricingService: IPricingService = new BulkDiscountPricingService(); // Uses defaults

const ORDER_1_ID = 1;
const ORDER_1_CUSTOMER = "John Doe";
const ORDER_1_APPLE_QTY = 5;
const ORDER_1_BANANA_QTY = 3;
const ORDER_1_DISCOUNT = 2;

const order1: IOrder = new Order(ORDER_1_ID, ORDER_1_CUSTOMER);
const invoiceGenerator1: IInvoiceGenerator = new InvoiceGenerator(standardPricingService);
orderService.addItemToOrder(order1, { name: "apple", price: APPLE_PRICE, quantity: ORDER_1_APPLE_QTY });
orderService.addItemToOrder(order1, { name: "banana", price: BANANA_PRICE, quantity: ORDER_1_BANANA_QTY });
order1.setDiscount(ORDER_1_DISCOUNT);

console.log("--- Invoice with Standard Pricing ---");
console.log(invoiceGenerator1.generate(order1));

const ORDER_2_ID = 2;
const ORDER_2_CUSTOMER = "Jane Smith";
const ORDER_2_APPLE_QTY = 8;
const ORDER_2_BANANA_QTY = 5;
const ORDER_2_DISCOUNT = 1;

const order2: IOrder = new Order(ORDER_2_ID, ORDER_2_CUSTOMER);
const invoiceGenerator2: IInvoiceGenerator = new InvoiceGenerator(bulkPricingService);
orderService.addItemToOrder(order2, { name: "apple", price: APPLE_PRICE, quantity: ORDER_2_APPLE_QTY });
orderService.addItemToOrder(order2, { name: "banana", price: BANANA_PRICE, quantity: ORDER_2_BANANA_QTY });
order2.setDiscount(ORDER_2_DISCOUNT);

console.log("\n--- Invoice with Bulk Pricing ---");
console.log(invoiceGenerator2.generate(order2));

console.log("\n--- Final Inventory Status ---");
console.log(inventoryManager.getStatus()); 