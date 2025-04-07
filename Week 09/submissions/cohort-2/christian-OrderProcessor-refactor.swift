import Foundation

struct Item {
    let name: String
    let price: Double
    let quantity: Int
}

struct Order {
    let orderId: UUID = UUID()
    let customerName: String
    var items: [Item] = []
    var discountPercentage: Double = 0.0
    var totalPrice: Double = 0.0
}

class OrderProcessor {
    private var order: Order
    private let inventoryManager: InventoryManager

    init(customerName: String, inventoryManager: InventoryManager) {
        self.order = Order(customerName: customerName)
        self.inventoryManager = inventoryManager
    }

    func addItem(name: String, price: Double, quantity: Int) {
        if let currentStock = inventoryManager.checkStock(for: name), currentStock >= quantity {
            order.items.append(Item(name: name, price: price, quantity: quantity))
            inventoryManager.updateStock(item: name, quantity: quantity)
        } else {
            print("Not enough \(name) in stock")
        }
    }

    func applyDiscount(discountPercentage: Double) {
        order.discountPercentage = discountPercentage
    }

    func calculateTotalPrice() {
            let subtotal = order.items.reduce(0.0) { $0 + ($1.price * Double($1.quantity)) }
            let discountAmount = subtotal * (order.discountPercentage / 100)
            order.totalPrice = subtotal - discountAmount
        }

    func getOrder() -> Order {
        return order
    }
}

class InvoiceGenerator {

   let order: Order

    init(order: Order) {
      self.order = order
    }

    func generateInvoice() -> String {
            var invoice = ""
            invoice += "Invoice for Order #\(order.orderId)\n"
            invoice += "Customer: \(order.customerName)\n"
            invoice += "Items:\n"
            for item in order.items {
                let itemTotal = item.price * Double(item.quantity)
                invoice += String(format: "%@ - %d x $%.2f = $%.2f\n",
                                  item.name, item.quantity, item.price, itemTotal)
            }
            invoice += String(format: "Discount: %.2f%%\n", order.discountPercentage)
            invoice += String(format: "Total: $%.2f\n", order.totalPrice)
            return invoice
    }
}

typealias Inventory = [String: Int]

class InventoryManager {
    private var inventory: Inventory

    init(inventory: Inventory) {
        self.inventory = inventory
    }

    func checkStock(for item: String) -> Int? {
        return inventory[item]
    }

    func updateStock(item: String, quantity: Int) {
        if var currentStock = inventory[item] {
           currentStock -= quantity
                inventory[item] = currentStock
           }
    }

    func getInventoryStatus() -> String {
        var status = "Inventory Status:\n"
        for (item, qty) in inventory {
            status += "\(item): \(qty) remaining\n"
        }
        return status
    }
}


let initialInventory: [String: Int] = [
    "apple": 100,
    "banana": 50,
    "oranges": 3
]

let inventoryManager = InventoryManager(inventory: initialInventory)

print("Starting inventory: \(inventoryManager.getInventoryStatus())")

let orderProcessor = OrderProcessor(customerName: "Charlie Brown", inventoryManager: inventoryManager)
orderProcessor.addItem(name: "apple", price: 1.0, quantity: 5)
orderProcessor.addItem(name: "banana", price: 0.5, quantity: 3)
orderProcessor.addItem(name: "oranges", price: 1.5, quantity: 7)
orderProcessor.applyDiscount(discountPercentage: 2)
orderProcessor.calculateTotalPrice()

print("Order placed")

print(inventoryManager.getInventoryStatus())

let invoiceGenerator = InvoiceGenerator(order: orderProcessor.getOrder())

print(invoiceGenerator.generateInvoice())
