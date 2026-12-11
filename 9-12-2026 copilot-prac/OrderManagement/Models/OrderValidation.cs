namespace OrderManagement.Models;

static class OrderValidation
{
    public const decimal MaxDiscount = 100m;

    public static bool HasName(string? value) => !string.IsNullOrWhiteSpace(value);
    public static bool IsPositive(int value) => value > 0;
    public static bool IsValidPrice(decimal value) => value >= 0;
    public static bool IsValidDiscount(decimal value) => value is >= 0 and <= MaxDiscount;
}
