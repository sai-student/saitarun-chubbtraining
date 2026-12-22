
using System;

class Inventory
{
    public int ItemId { get; set; }
    public string ItemName { get; set; }

    private int availableQuantity;

    public int AvailableQuantity
    {
        get { return availableQuantity; }
    }

    public Inventory(int itemId, string itemName, int quantity)
    {
        ItemId = itemId;
        ItemName = itemName;

        if (quantity >= 0)
        {
            availableQuantity = quantity;
        }
        else
        {
            availableQuantity = 0;
        }
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be positive.");
            return;
        }

        availableQuantity += quantity;
        Console.WriteLine(quantity + " items added successfully.");
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Quantity must be positive.");
            return;
        }

        if (quantity > availableQuantity)
        {
            Console.WriteLine("Insufficient stock!");
            return;
        }

        availableQuantity -= quantity;
        Console.WriteLine(quantity + " items removed successfully.");
    }

    public void DisplayStock()
    {
        Console.WriteLine("Item ID: " + ItemId);
        Console.WriteLine("Item Name: " + ItemName);
        Console.WriteLine("Available Quantity: " + AvailableQuantity);
        Console.WriteLine("----------------------------");
    }
}
