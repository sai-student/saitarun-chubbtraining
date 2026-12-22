using System;

namespace ConsoleApp1
{
    internal class Calculator
    {
        public void Add(int a, int b)
        {
            Console.WriteLine($"Addition: {a + b}");
        }

        public void Sub(int a, int b)
        {
            Console.WriteLine($"Subtraction: {a - b}");
        }

        public void Mul(int a, int b)
        {
            Console.WriteLine($"Multiplication: {a * b}");
        }

        public void Div(int a, int b)
        {
            if (b != 0)
            {
                Console.WriteLine($"Division: {(double)a / b}");
            }
            else
            {
                Console.WriteLine("Cannot divide by zero");
            }
        }
    }
}