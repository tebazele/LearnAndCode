<?php

class OrderProcessor {
    private int $orderId;
    private array $items = [];
    private array $inventory = [];
    private float $discount = 0.0;
    private string $customerName;

    public function __construct(int $orderId, string $customerName) {
        $this->orderId = $orderId;
        $this->customerName = $customerName;
        $this->inventory = ["apple" => 100, "banana" => 50];
    }

    public function addItem(string $name, float $price, int $quantity): void {
        if (isset($this->inventory[$name]) && $this->inventory[$name] >= $quantity) {
            $this->items[] = ["name" => $name, "price" => $price, "quantity" => $quantity];
            $this->inventory[$name] -= $quantity;
        } else {
            echo "Not enough {$name} in stock\n";
        }
    }

    public function setDiscount(float $discount): void {
        $this->discount = $discount;
    }

    public function calculateTotal(): float {
        $total = 0.0;
        foreach ($this->items as $item) {
            $total += $item["price"] * $item["quantity"];
        }
        return $total - $this->discount;
    }

    public function generateInvoice(): string {
        $invoice = "Invoice for Order #{$this->orderId}\n";
        $invoice .= "Customer: {$this->customerName}\n";
        $invoice .= "Items:\n";
        foreach ($this->items as $item) {
            $itemTotal = $item["price"] * $item["quantity"];
            $invoice .= sprintf("%s - %d x $%.2f = $%.2f\n",
                $item["name"], $item["quantity"], $item["price"], $itemTotal);
        }
        $invoice .= sprintf("Discount: $%.2f\n", $this->discount);
        $invoice .= sprintf("Total: $%.2f\n", $this->calculateTotal());
        return $invoice;
    }

    public function getInventoryStatus(): string {
        $status = "Inventory Status:\n";
        foreach ($this->inventory as $item => $qty) {
            $status .= "{$item}: {$qty} remaining\n";
        }
        return $status;
    }
}

$order = new OrderProcessor(1, "Bob Johnson");
$order->addItem("apple", 1.0, 5);
$order->addItem("banana", 0.5, 3);
$order->setDiscount(2.0);
echo $order->generateInvoice();
echo $order->getInventoryStatus();

?>
