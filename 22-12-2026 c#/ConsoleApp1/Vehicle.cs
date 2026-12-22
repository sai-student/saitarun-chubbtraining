using System;

namespace ConsoleApp1
{
    internal class Vehicle
    {
        public string RegistrationNumber { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }

        public void Accelerate(int value)
        {
            Speed = Speed + value;
            Console.WriteLine($"Speed after acceleration: {Speed}");
        }

        public void Brake(int value)
        {
            Speed = Math.Max(0, Speed - value);
            Console.WriteLine($"Speed after braking: {Speed}");
        }

        public void DisplayDetails()
        {
            Console.WriteLine($"Registration Number: {RegistrationNumber}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Current Speed: {Speed}");
            Console.WriteLine("----------------------");
        }
    }
}