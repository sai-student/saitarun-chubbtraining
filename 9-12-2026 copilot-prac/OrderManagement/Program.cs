using OrderManagement.Models;
using OrderManagement.Services;

var service = new OrderService();
(string Label, Func<bool> Run)[] menu =
[
    ("Create order", CreateOrder),
    ("Display all orders", ListOrders),
    ("Search by ID", SearchOrder),
    ("Cancel order", () => ChangeStatus(OrderStatus.Cancelled)),
    ("Exit", () => false),
    ("Complete order", () => ChangeStatus(OrderStatus.Completed))
];

Console.WriteLine("Order Management - orders are kept only for this session.");
while (true)
{
    Console.WriteLine("\n" + string.Join('\n', menu.Select((item, index) => $"{index + 1}. {item.Label}")));
    Console.Write("Choice: ");
    var choice = Console.ReadLine()?.Trim();
    if (choice is null) return;
    if (!int.TryParse(choice, out int number) || number < 1 || number > menu.Length || choice != number.ToString())
    {
        Console.WriteLine($"Choose a menu option from 1 to {menu.Length}.");
        continue;
    }
    if (!menu[number - 1].Run()) return;
}

bool CreateOrder()
{
    var customer = ReadName("Customer name");
    if (customer is null) return false;
    var product = ReadName("Product name");
    if (product is null) return false;
    var quantity = ReadPositiveInt("Quantity");
    if (quantity is null) return false;
    var price = ReadPrice();
    if (price is null) return false;
    var discount = ReadDiscountPercent();
    if (discount is null) return false;

    try
    {
        var created = service.Create(customer, product, quantity.Value, price.Value, discount.Value);
        Console.WriteLine($"Created order #{created.OrderID}.");
    }
    catch (OverflowException)
    {
        Console.WriteLine("Cannot create order: the amount is too large.");
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine(error.Message);
    }
    return true;
}

bool ListOrders()
{
    if (service.Orders.Count == 0) Console.WriteLine("No orders.");
    foreach (var order in service.Orders) Display(order);
    return true;
}

bool SearchOrder()
{
    var id = ReadPositiveInt("Order ID");
    if (id is null) return false;
    var order = service.Find(id.Value);
    if (order is null) Console.WriteLine($"Order #{id} not found.");
    else Display(order);
    return true;
}

bool ChangeStatus(OrderStatus status)
{
    var id = ReadPositiveInt("Order ID");
    if (id is null) return false;
    try
    {
        var order = service.ChangeStatus(id.Value, status);
        Console.WriteLine(order is null ? $"Order #{id} not found." : $"{order.Status} order #{id}.");
    }
    catch (InvalidOperationException error)
    {
        Console.WriteLine(error.Message);
    }
    return true;
}

static void Display(Order order) =>
    Console.WriteLine($"ID: {order.OrderID} | Customer: {order.CustomerName} | Product: {order.ProductName} | Quantity: {order.Quantity} | Unit price: {order.UnitPrice}" +
        $" | Status: {order.Status} | Subtotal: {order.Subtotal:F2} | Discount: {order.DiscountPercent}% ({order.DiscountAmount:F2}) | Total: {order.Total:F2}");

static string? ReadName(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        var text = Console.ReadLine()?.Trim();
        if (text is null || OrderValidation.HasName(text)) return text;
        Console.WriteLine($"{label} cannot be blank.");
    }
}

static int? ReadPositiveInt(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        var text = Console.ReadLine();
        if (text is null) return null;
        if (int.TryParse(text, out int value) && OrderValidation.IsPositive(value)) return value;
        Console.WriteLine("Enter a positive whole number.");
    }
}

static decimal? ReadPrice()
{
    while (true)
    {
        Console.Write("Unit price: ");
        var text = Console.ReadLine();
        if (text is null) return null;
        if (decimal.TryParse(text, out decimal price) && OrderValidation.IsValidPrice(price)) return price;
        Console.WriteLine("Enter a non-negative unit price.");
    }
}

static decimal? ReadDiscountPercent()
{
    while (true)
    {
        Console.Write("Discount percentage (blank for 0%): ");
        var text = Console.ReadLine();
        if (text is null) return null;
        if (string.IsNullOrWhiteSpace(text)) return 0m;
        if (decimal.TryParse(text, out decimal percent) && OrderValidation.IsValidDiscount(percent)) return percent;
        Console.WriteLine($"Enter a percentage from 0 to {OrderValidation.MaxDiscount}.");
    }
}



