using OrderManagement.Models;

namespace OrderManagement.Services;

sealed class OrderService
{
    private readonly List<Order> orders = new();
    private int nextId = 1;

    public IReadOnlyList<Order> Orders { get; }

    public OrderService() => Orders = orders.AsReadOnly();

    public Order Create(string customer, string product, int quantity, decimal price, decimal discount)
    {
        if (!OrderValidation.HasName(customer)) throw new ArgumentException("Customer name cannot be blank.", nameof(customer));
        if (!OrderValidation.HasName(product)) throw new ArgumentException("Product name cannot be blank.", nameof(product));
        if (!OrderValidation.IsPositive(quantity)) throw new ArgumentOutOfRangeException(nameof(quantity));
        if (!OrderValidation.IsValidPrice(price)) throw new ArgumentOutOfRangeException(nameof(price));
        if (!OrderValidation.IsValidDiscount(discount)) throw new ArgumentOutOfRangeException(nameof(discount));

        var order = new Order(nextId, customer.Trim(), product.Trim(), quantity, price, discount);
        // Check that the total is representable before consuming the ID or storing the order.
        _ = order.Total;
        nextId++;
        if (Find(order.OrderID) is not null)
            throw new InvalidOperationException($"Cannot create order: ID {order.OrderID} already exists.");

        orders.Add(order);
        return order;
    }

    public Order? Find(int id) => orders.Find(order => order.OrderID == id);

    public Order? ChangeStatus(int id, OrderStatus status)
    {
        int index = orders.FindIndex(order => order.OrderID == id);
        if (index < 0) return null;

        var updated = orders[index].TransitionTo(status);
        orders[index] = updated;
        return updated;
    }
}
