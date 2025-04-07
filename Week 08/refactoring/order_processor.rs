use std::collections::HashMap;

struct Item {
    name: String,
    price: f64,
    quantity: i32,
}

struct OrderProcessor {
    order_id: i32,
    customer_name: String,
    items: Vec<Item>,
    inventory: HashMap<String, i32>,
    discount: f64,
}

impl OrderProcessor {
    fn new(order_id: i32, customer_name: String) -> Self {
        let mut inventory = HashMap::new();
        inventory.insert("apple".to_string(), 100);
        inventory.insert("banana".to_string(), 50);

        OrderProcessor {
            order_id,
            customer_name,
            items: Vec::new(),
            inventory,
            discount: 0.0,
        }
    }

    fn add_item(&mut self, name: String, price: f64, quantity: i32) {
        if let Some(current_stock) = self.inventory.get_mut(&name) {
            if *current_stock >= quantity {
                self.items.push(Item { name: name.clone(), price, quantity });
                *current_stock -= quantity;
            } else {
                println!("Not enough {} in stock", name);
            }
        } else {
             println!("Item {} not found in inventory", name);
        }
    }

    fn set_discount(&mut self, discount: f64) {
        self.discount = discount;
    }

    fn calculate_total(&self) -> f64 {
        let total: f64 = self.items.iter()
            .map(|item| item.price * item.quantity as f64)
            .sum();
        total - self.discount
    }

    fn generate_invoice(&self) -> String {
        let mut invoice = String::new();
        invoice.push_str(&format!("Invoice for Order #{}\n", self.order_id));
        invoice.push_str(&format!("Customer: {}\n", self.customer_name));
        invoice.push_str("Items:\n");
        for item in &self.items {
            let item_total = item.price * item.quantity as f64;
            invoice.push_str(&format!("{} - {} x ${:.2} = ${:.2}\n",
                item.name, item.quantity, item.price, item_total));
        }
        invoice.push_str(&format!("Discount: ${:.2}\n", self.discount));
        invoice.push_str(&format!("Total: ${:.2}\n", self.calculate_total()));
        invoice
    }

    fn get_inventory_status(&self) -> String {
        let mut status = String::new();
        status.push_str("Inventory Status:\n");
        for (item, qty) in &self.inventory {
            status.push_str(&format!("{}: {} remaining\n", item, qty));
        }
        status
    }
}

fn main() {
    let mut order = OrderProcessor::new(1, "Eve Davis".to_string());
    order.add_item("apple".to_string(), 1.0, 5);
    order.add_item("banana".to_string(), 0.5, 3);
    order.set_discount(2.0);
    println!("{}", order.generate_invoice());
    println!("{}", order.get_inventory_status());
}
