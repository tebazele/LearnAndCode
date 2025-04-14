package main

import (
	"fmt"
	"strings"
)

type Item struct {
	Name     string
	Price    float64
	Quantity int
}

type OrderProcessor struct {
	OrderID      int
	CustomerName string
	Items        []Item
	Inventory    map[string]int
	Discount     float64
}

func NewOrderProcessor(orderID int, customerName string) *OrderProcessor {
	return &OrderProcessor{
		OrderID:      orderID,
		CustomerName: customerName,
		Items:        []Item{},
		Inventory: map[string]int{
			"apple":  100,
			"banana": 50,
		},
		Discount: 0.0,
	}
}

func (op *OrderProcessor) AddItem(name string, price float64, quantity int) {
	currentStock, ok := op.Inventory[name]
	if ok && currentStock >= quantity {
		op.Items = append(op.Items, Item{Name: name, Price: price, Quantity: quantity})
		op.Inventory[name] -= quantity
	} else {
		fmt.Printf("Not enough %s in stock\n", name)
	}
}

func (op *OrderProcessor) SetDiscount(discount float64) {
	op.Discount = discount
}

func (op *OrderProcessor) CalculateTotal() float64 {
	total := 0.0
	for _, item := range op.Items {
		total += item.Price * float64(item.Quantity)
	}
	return total - op.Discount
}

func (op *OrderProcessor) GenerateInvoice() string {
	var invoice strings.Builder
	invoice.WriteString(fmt.Sprintf("Invoice for Order #%d\n", op.OrderID))
	invoice.WriteString(fmt.Sprintf("Customer: %s\n", op.CustomerName))
	invoice.WriteString("Items:\n")
	for _, item := range op.Items {
		itemTotal := item.Price * float64(item.Quantity)
		invoice.WriteString(fmt.Sprintf("%s - %d x $%.2f = $%.2f\n", item.Name, item.Quantity, item.Price, itemTotal))
	}
	invoice.WriteString(fmt.Sprintf("Discount: $%.2f\n", op.Discount))
	invoice.WriteString(fmt.Sprintf("Total: $%.2f\n", op.CalculateTotal()))
	return invoice.String()
}

func (op *OrderProcessor) GetInventoryStatus() string {
	var status strings.Builder
	status.WriteString("Inventory Status:\n")
	for item, qty := range op.Inventory {
		status.WriteString(fmt.Sprintf("%s: %d remaining\n", item, qty))
	}
	return status.String()
}

func main() {
	order := NewOrderProcessor(1, "Alice Smith")
	order.AddItem("apple", 1.0, 5)
	order.AddItem("banana", 0.5, 3)
	order.SetDiscount(2.0)
	fmt.Println(order.GenerateInvoice())
	fmt.Println(order.GetInventoryStatus())
}
