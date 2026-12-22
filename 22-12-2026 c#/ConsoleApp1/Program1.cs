
using System;

class Program1
{
    static void Main(string[] args)
    {
        Patient p1 = new Patient(101, "Rahul", 25, 5, 2000);
        Patient p2 = new Patient(102, "Priya", 30, 3, 1500);
        Patient p3 = new Patient(103, "Arun", 45, 7, 2500);

        p1.DisplayDetails();
        p2.DisplayDetails();
        p3.DisplayDetails();




        Inventory item = new Inventory(101, "Laptop", 50);

        item.DisplayStock();

        item.AddStock(20);
        item.DisplayStock();

        item.RemoveStock(10);
        item.DisplayStock();

        item.AddStock(-5);
        item.RemoveStock(100);
        item.RemoveStock(0);

        item.DisplayStock();




        Vehicle[] vehicles =
        {
            new Car("AP01AB1234", "Toyota", "Innova", 4),
            new Bike("AP02CD5678", "Honda", "Shine", 150),
            new Bus("AP03EF9012", "Volvo", "Express", 50)
        };

        foreach (Vehicle vehicle in vehicles)
        {
            Console.WriteLine("Vehicle Number: " + vehicle.VehicleNumber);
            Console.WriteLine("Brand: " + vehicle.Brand);
            Console.WriteLine("Model: " + vehicle.Model);

            vehicle.Start();

            Console.WriteLine("----------------------------");
        }



        Shape[] shapes =
        {
            new Rectangle(10, 5),
            new Circle(7),
            new Square(4)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine("Area: " + shape.CalculateArea());
            Console.WriteLine("Perimeter: " + shape.CalculatePerimeter());
            Console.WriteLine("----------------------------");
        }
    }
}
