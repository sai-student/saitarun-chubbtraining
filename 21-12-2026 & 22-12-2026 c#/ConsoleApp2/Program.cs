//class Program
//{
//    public static void Main(string[] args)
//    {
//        Employee emp1 = new Employee { Id = 101, Name = "Rahul" };
//        Employee emp2 = new Employee { Id = 101, Name = "Rahul" };
//        Console.WriteLine(emp1 == emp2);
//    }
//}
//class Program
//{
//    public static void Main(string[] args)
//    {
//        Car car=new Car();
//        car.startcar();
//        car.stopcar();
//    }
//}
//using ConsoleApp2;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        ReportService reportService = new ReportService();
//        reportService.GenerateReport(new PDFReport());
//        reportService.GenerateReport(new ExcelReport());
//        reportService.GenerateReport(new CSVReport());
//    }
//}
//using System.Collections;

//ArrayList items = new ArrayList();
//items.Add(100);
//items.Add(200);
//items.Add("Rahul");
//int first=(int)items[0];
//int second = (int)items[1];
//string name = (string)items[2];
//Console.WriteLine(first+second);
//Console.WriteLine(name);
//using System;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<int> numbers = new List<int>()
//        {
//            10, 20, 30, 40, 50
//        };

//        // Add
//        numbers.Add(60);

//        // Add multiple values
//        numbers.AddRange(new int[] { 70, 80 });

//        // Insert at index 2
//        numbers.Insert(2, 25);

//        // Access an element
//        Console.WriteLine(numbers[0]);

//        // Update an element
//        numbers[0] = 100;

//        // Remove by value
//        numbers.Remove(30);

//        // Remove by index
//        numbers.RemoveAt(1);

//        // Check if a value exists
//        Console.WriteLine(numbers.Contains(40));

//        // Find index
//        Console.WriteLine(numbers.IndexOf(40));

//        // Count
//        Console.WriteLine(numbers.Count);

//        // Capacity
//        Console.WriteLine(numbers.Capacity);

//        // Sort
//        numbers.Sort();

//        // Reverse
//        numbers.Reverse();

//        // Display all values
//        foreach (int number in numbers)
//        {
//            Console.WriteLine(number);
//        }

//        for (int i = 2; i < numbers.Count; i++)
//        {

//        }

//        // Clear the list
//        numbers.Clear();
//    }
//}

//using System;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Dictionary<int, string> employees = new Dictionary<int, string>();

//        // 1. Add elements
//        employees.Add(101, "Rahul");
//        employees.Add(102, "Priya");
//        employees.Add(103, "Arjun");
//        employees.Add(104, "Sneha");

//        // 2. Access by key
//        Console.WriteLine(employees[102]);

//        // 3. Update a value
//        employees[102] = "Anjali";

//        // 4. Remove an element
//        employees.Remove(103);

//        // 5. Check if a key exists
//        Console.WriteLine(employees.ContainsKey(101));

//        // 6. Check if a value exists
//        Console.WriteLine(employees.ContainsValue("Rahul"));

//        // 7. Add without throwing a duplicate key exception
//        bool added = employees.TryAdd(101, "Kiran");
//        Console.WriteLine("Added: " + added);

//        // 8. Safely retrieve a value
//        if (employees.TryGetValue(999, out string? name))
//        {
//            Console.WriteLine(name);
//        }
//        else
//        {
//            Console.WriteLine("Employee not found");
//        }

//        // 9. Display all keys
//        foreach (int key in employees.Keys)
//        {
//            Console.WriteLine(key);
//        }

//        // 10. Display all values
//        foreach (string value in employees.Values)
//        {
//            Console.WriteLine(value);
//        }

//        // 11. Display all key-value pairs
//        foreach (var emp in employees)
//        {
//            Console.WriteLine($"{emp.Key} - {emp.Value}");
//        }

//        // 12. Count elements
//        Console.WriteLine(employees.Count);

//        // 13. Clear all elements
//        employees.Clear();

//        Console.WriteLine(employees.Count);
//    }
//}



//class Program
//{
//    static void Main(string[] args)
//    {
//        List<string> students = new List<string>()
//        {
//            "Rahul", "Priya", "Arjun", "Sneha", "Kiran"
//        };

//        students.Add("Aman");
//        students.Add("Riya");
//        students.Insert(2, "Vikram");
//        students.Remove("Arjun");

//        int index = students.IndexOf("Priya");
//        if (index != -1)
//            students[index] = "Anjali";

//        Console.WriteLine(students.Contains("Sneha"));

//        students.Sort();

//        foreach (string student in students)
//            Console.WriteLine(student);

//        Console.WriteLine("Total Students: " + students.Count);
//    }
//}





//class Program
//{
//    static void Main(string[] args)
//    {
//        Dictionary<string, int> products = new Dictionary<string, int>()
//        {
//            {"Laptop", 55000},
//            {"Mouse", 800},
//            {"Keyboard", 1500},
//            {"Monitor", 12000},
//            {"Headphones", 2500}
//        };

//        products.Add("Webcam", 3000);
//        products["Laptop"] = 52000;
//        products.Remove("Mouse");

//        Console.WriteLine("Monitor Price: " + products["Monitor"]);
//        Console.WriteLine("Printer Exists: " + products.ContainsKey("Printer"));

//        bool added = products.TryAdd("Keyboard", 2000);
//        Console.WriteLine("Keyboard Added: " + added);

//        if (products.TryGetValue("Printer", out int price))
//            Console.WriteLine("Printer Price: " + price);
//        else
//            Console.WriteLine("Printer Not Found");

//        foreach (var product in products)
//            Console.WriteLine(product.Key + " : " + product.Value);

//        Console.WriteLine("Total Products: " + products.Count);
//    }
//}




class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, List<string>> departments =
            new Dictionary<string, List<string>>()
            {
                {"IT", new List<string>() {"Rahul", "Priya", "Arjun"}},
                {"HR", new List<string>() {"Sneha", "Kiran"}},
                {"Finance", new List<string>() {"Amit", "Neha"}}
            };

        departments["IT"].Add("Vikram");
        departments["HR"].Remove("Kiran");

        departments.Add("Marketing", new List<string>()
        {
            "Ravi", "Pooja"
        });

        Console.WriteLine("IT Employees:");

        foreach (string employee in departments["IT"])
            Console.WriteLine(employee);

        Console.WriteLine("\nDepartment Employee Count:");

        foreach (var department in departments)
            Console.WriteLine(department.Key + " : " + department.Value.Count);

        Console.WriteLine("\nAll Departments:");

        foreach (var department in departments)
        {
            Console.WriteLine("\n" + department.Key);

            foreach (string employee in department.Value)
                Console.WriteLine(employee);
        }
    }
}