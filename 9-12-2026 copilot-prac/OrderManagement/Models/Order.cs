namespace OrderManagement.Models;

enum OrderStatus { Pending, Completed, Cancelled }

record Order(int OrderID, string CustomerName, string ProductName, int Quantity, decimal UnitPrice,
    decimal DiscountPercent, OrderStatus Status = OrderStatus.Pending)
{
    private static readonly HashSet<(OrderStatus From, OrderStatus To)> Transitions =
    [
        (OrderStatus.Pending, OrderStatus.Cancelled),
        (OrderStatus.Pending, OrderStatus.Completed)
    ];

    public Order TransitionTo(OrderStatus status)
    {
        if (!Transitions.Contains((Status, status)))
            throw new InvalidOperationException($"Cannot change order #{OrderID}: already {Status}.");

        return this with { Status = status };
    }

    public decimal Subtotal => decimal.Round(Quantity * UnitPrice, 2, MidpointRounding.AwayFromZero);
    public decimal DiscountAmount => decimal.Round(Subtotal * (DiscountPercent / 100m), 2, MidpointRounding.AwayFromZero);
    public decimal Total => Subtotal - DiscountAmount;
}
