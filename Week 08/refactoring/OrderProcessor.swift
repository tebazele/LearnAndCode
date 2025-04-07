import Foundation

struct Item {
    let name: String
    let price: Double
    let quantity: Int
}

class OrderProcessor {
    let orderId: Int
    let customerName: String
    private(set) var items: [Item] = []
    private(set) var inventory: [String: Int]
    var discount: Double = 0.0

    init(orderId: Int, customerName: String) {
        self.orderId = orderId
        self.customerName = customerName
        self.inventory = ["apple": 100, "banana": 50]
    }

    func addItem(name: String, price: Double, quantity: Int) {
        if let currentStock = inventory[name], currentStock >= quantity {
            items.append(Item(name: name, price: price, quantity: quantity))
            inventory[name] = currentStock - quantity
        } else {
            print("Not enough \(name) in stock")
        }
    }

    func calculateTotal() -> Double {
        let total = items.reduce(0.0) { $0 + ($1.price * Double($1.quantity)) }
        return total - discount
    }

    func generateInvoice() -> String {
        var invoice = ""
        invoice += "Invoice for Order #\(orderId)\n"
        invoice += "Customer: \(customerName)\n"
        invoice += "Items:\n"
        for item in items {
            let itemTotal = item.price * Double(item.quantity)
            invoice += String(format: "%@ - %d x $%.2f = $%.2f\n",
                              item.name, item.quantity, item.price, itemTotal)
        }
        invoice += String(format: "Discount: $%.2f\n", discount)
        invoice += String(format: "Total: $%.2f\n", calculateTotal())
        return invoice
    }

    func getInventoryStatus() -> String {
        var status = "Inventory Status:\n"
        for (item, qty) in inventory {
            status += "\(item): \(qty) remaining\n"
        }
        return status
    }
}

let order = OrderProcessor(orderId: 1, customerName: "Charlie Brown")
order.addItem(name: "apple", price: 1.0, quantity: 5)
order.addItem(name: "banana", price: 0.5, quantity: 3)
order.discount = 2.0
print(order.generateInvoice())
print(order.getInventoryStatus())
