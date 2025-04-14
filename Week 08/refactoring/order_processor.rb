class OrderProcessor
  attr_reader :order_id, :customer_name
  attr_accessor :discount

  def initialize(order_id, customer_name)
    @order_id = order_id
    @customer_name = customer_name
    @items = []
    @inventory = { 'apple' => 100, 'banana' => 50 }
    @discount = 0.0
  end

  def add_item(name, price, quantity)
    if @inventory.fetch(name, 0) >= quantity
      @items << { name: name, price: price, quantity: quantity }
      @inventory[name] -= quantity
    else
      puts "Not enough #{name} in stock"
    end
  end

  def calculate_total
    total = @items.sum { |item| item[:price] * item[:quantity] }
    total - @discount
  end

  def generate_invoice
    invoice = "Invoice for Order ##{@order_id}\n"
    invoice += "Customer: #{@customer_name}\n"
    invoice += "Items:\n"
    @items.each do |item|
      item_total = item[:price] * item[:quantity]
      invoice += "#{item[:name]} - #{item[:quantity]} x $#{'%.2f' % item[:price]} = $#{'%.2f' % item_total}\n"
    end
    invoice += "Discount: $#{'%.2f' % @discount}\n"
    invoice += "Total: $#{'%.2f' % calculate_total}\n"
    invoice
  end

  def get_inventory_status
    status = "Inventory Status:\n"
    @inventory.each do |item, qty|
      status += "#{item}: #{qty} remaining\n"
    end
    status
  end
end

order = OrderProcessor.new(1, "Jane Doe")
order.add_item('apple', 1.0, 5)
order.add_item('banana', 0.5, 3)
order.set_discount(2.0)
puts order.generate_invoice
puts order.get_inventory_status
