//using System;
//using System.Collections;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Hashtable employees = new Hashtable();

//        // 1. Add elements
//        employees.Add(101, "Rahul");
//        employees.Add(102, "Priya");
//        employees.Add(103, "Arjun");

//        // 2. Add different data types
//        employees.Add("Department", "IT");
//        employees.Add("Active", true);

//        // 3. Access a value with casting
//        string name = (string)employees[101]!;
//        Console.WriteLine(name);

//        // 4. Update a value
//        employees[102] = "Anjali";

//        // 5. Remove an element
//        employees.Remove(103);

//        // 6. Check if a key exists
//        Console.WriteLine(employees.ContainsKey(101));

//        // 7. Check if a value exists
//        Console.WriteLine(employees.ContainsValue("Rahul"));

//        // 8. Safely add an element
//        if (!employees.ContainsKey(104))
//        {
//            employees.Add(104, "Sneha");
//        }

//        // 9. Display all keys
//        foreach (var key in employees.Keys)
//        {
//            Console.WriteLine(key);
//        }

//        // 10. Display all values
//        foreach (var value in employees.Values)
//        {
//            Console.WriteLine(value);
//        }

//        // 11. Display key-value pairs
//        foreach (DictionaryEntry emp in employees)
//        {
//            Console.WriteLine($"{emp.Key} - {emp.Value}");
//        }

//        // 12. Count elements
//        Console.WriteLine(employees.Count);

//        // 13. Clear all elements
//        employees.Clear();
//    }
//}




//using System;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        HashSet<int> numbers = new HashSet<int>()
//        {
//            10, 20, 30, 40
//        };

//        // Add
//        numbers.Add(50);

//        // Add duplicate - returns False
//        Console.WriteLine(numbers.Add(20));

//        // Remove
//        numbers.Remove(30);

//        // Search
//        Console.WriteLine(numbers.Contains(40));

//        // Count
//        Console.WriteLine(numbers.Count);

//        // Display
//        foreach (int n in numbers)
//        {
//            Console.WriteLine(n);
//        }

//        // Union
//        HashSet<int> other = new HashSet<int>()
//        {
//            40, 50, 60, 70
//        };

//        //numbers.UnionWith(other);
//        //numbers.IntersectWith(other);
//        numbers.ExceptWith(other);
//        Console.WriteLine(string.Join(", ", numbers));
//    }
//}




using System;
using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Stack<int> numbers = new Stack<int>();

//        numbers.Push(10);
//        numbers.Push(20);
//        numbers.Push(30);
//        numbers.Push(40);

//        Console.WriteLine("Stack: " + string.Join(", ", numbers));

//        Console.WriteLine("Peek: " + numbers.Peek()); // 40 -- read the element

//        Console.WriteLine("After Peek: " + string.Join(", ", numbers));

//        Console.WriteLine("Popped: " + numbers.Pop()); // 40 -- read the element and remove

//        Console.WriteLine("After Pop: " + string.Join(", ", numbers));

//        Console.WriteLine("Contains 20: " + numbers.Contains(20));

//        Console.WriteLine("Count: " + numbers.Count);

//        numbers.Push(50);

//        Console.WriteLine("After Push: " + string.Join(", ", numbers));

//        numbers.Clear();

//        Console.WriteLine("After Clear - Count: " + numbers.Count);
//    }


//    // google --- amazon --- flipkart --- stackoverflow -- history object of browser
//}





//using System;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        Queue<int> numbers = new Queue<int>();

//        // Add elements
//        numbers.Enqueue(10);
//        numbers.Enqueue(20);
//        numbers.Enqueue(30);
//        numbers.Enqueue(40);

//        Console.WriteLine("Queue: " + string.Join(", ", numbers));

//        // Read first element
//        Console.WriteLine("Peek: " + numbers.Peek());

//        // Remove first element
//        Console.WriteLine("Removed: " + numbers.Dequeue());

//        Console.WriteLine("Queue: " + string.Join(", ", numbers));

//        // Search
//        Console.WriteLine("Contains 20: " + numbers.Contains(20));

//        // Count
//        Console.WriteLine("Count: " + numbers.Count);

//        // Add another element
//        numbers.Enqueue(50);

//        Console.WriteLine("Queue: " + string.Join(", ", numbers));

//        // Clear
//        numbers.Clear();

//        Console.WriteLine("Count: " + numbers.Count);
//    }
//}





//using System;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        SortedDictionary<int, string> employees =
//            new SortedDictionary<int, string>();

//        // 1. Add elements in random order
//        employees.Add(104, "Sneha");
//        employees.Add(102, "Priya");
//        employees.Add(105, "Kiran");
//        employees.Add(101, "Rahul");
//        employees.Add(103, "Arjun");

//        // 2. Display all elements
//        foreach (var emp in employees)
//        {
//            Console.WriteLine($"{emp.Key} - {emp.Value}");
//        }

//        // 3. Access by key
//        Console.WriteLine("Employee: " + employees[102]);

//        // 4. Update a value
//        employees[102] = "Anjali";

//        // 5. Remove an element
//        employees.Remove(103);

//        // 6. Search by key
//        Console.WriteLine("Key exists: " + employees.ContainsKey(101));

//        // 7. Search by value
//        Console.WriteLine("Value exists: " + employees.ContainsValue("Rahul"));

//        // 8. Safely retrieve an element
//        if (employees.TryGetValue(104, out string? name))
//        {
//            Console.WriteLine("Found: " + name);
//        }

//        // 9. Count elements
//        Console.WriteLine("Count: " + employees.Count);

//        // 10. Display updated collection
//        Console.WriteLine("Updated collection:");

//        foreach (var emp in employees)
//        {
//            Console.WriteLine($"{emp.Key} - {emp.Value}");
//        }

//        // 11. Clear collection
//        employees.Clear();
//    }
//}










//using System;
//using System.Collections.Generic;

//class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public double Price { get; set; }
//    public int Quantity { get; set; }
//}

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public string Designation { get; set; }
//}

//class Ticket
//{
//    public int TicketId { get; set; }
//    public string Description { get; set; }
//    public string Status { get; set; }
//}

//class Program
//{
//    static void Main(string[] args)
//    {
//        InventoryManagement();
//        DepartmentManagement();
//        TechnicalSupport();
//        TrainingRegistration();
//    }

//    static void InventoryManagement()
//    {
//        Console.WriteLine("\n===== EXERCISE 1: INVENTORY MANAGEMENT =====");

//        List<Product> products = new List<Product>()
//        {
//            new Product { Id = 101, Name = "Laptop", Price = 55000, Quantity = 10 },
//            new Product { Id = 102, Name = "Mouse", Price = 800, Quantity = 25 },
//            new Product { Id = 103, Name = "Keyboard", Price = 1500, Quantity = 15 },
//            new Product { Id = 104, Name = "Monitor", Price = 12000, Quantity = 3 },
//            new Product { Id = 105, Name = "Webcam", Price = 3000, Quantity = 2 }
//        };

//        AddProduct(products, new Product { Id = 106, Name = "Printer", Price = 8000, Quantity = 4 });

//        SearchProduct(products, 102);

//        UpdateQuantity(products, 103, 20);

//        RemoveProduct(products, 105);

//        Console.WriteLine("\nProducts with quantity below 5:");

//        foreach (Product p in products)
//        {
//            if (p.Quantity < 5)
//            {
//                Console.WriteLine($"{p.Id} {p.Name} {p.Quantity}");
//            }
//        }

//        double total = 0;

//        foreach (Product p in products)
//        {
//            total += p.Price * p.Quantity;
//        }

//        Console.WriteLine("\nTotal Inventory Value: " + total);

//        Product expensive = products[0];

//        foreach (Product p in products)
//        {
//            if (p.Price > expensive.Price)
//            {
//                expensive = p;
//            }
//        }

//        Console.WriteLine("\nMost Expensive Product: " + expensive.Name);
//        Console.WriteLine("Price: " + expensive.Price);
//    }

//    static void AddProduct(List<Product> products, Product product)
//    {
//        foreach (Product p in products)
//        {
//            if (p.Id == product.Id)
//            {
//                Console.WriteLine("Product ID already exists.");
//                return;
//            }
//        }

//        products.Add(product);
//        Console.WriteLine("Product added successfully.");
//    }

//    static void SearchProduct(List<Product> products, int id)
//    {
//        foreach (Product p in products)
//        {
//            if (p.Id == id)
//            {
//                Console.WriteLine("\nProduct Found: " + p.Name);
//                Console.WriteLine("Price: " + p.Price);
//                Console.WriteLine("Quantity: " + p.Quantity);
//                return;
//            }
//        }

//        Console.WriteLine("Product not found.");
//    }

//    static void UpdateQuantity(List<Product> products, int id, int quantity)
//    {
//        foreach (Product p in products)
//        {
//            if (p.Id == id)
//            {
//                p.Quantity = quantity;
//                Console.WriteLine("Quantity updated successfully.");
//                return;
//            }
//        }

//        Console.WriteLine("Product not found.");
//    }

//    static void RemoveProduct(List<Product> products, int id)
//    {
//        for (int i = 0; i < products.Count; i++)
//        {
//            if (products[i].Id == id)
//            {
//                products.RemoveAt(i);
//                Console.WriteLine("Product removed successfully.");
//                return;
//            }
//        }

//        Console.WriteLine("Product not found.");
//    }

//    static void DepartmentManagement()
//    {
//        Console.WriteLine("\n===== EXERCISE 2: DEPARTMENT MANAGEMENT =====");

//        Dictionary<string, List<Employee>> departments =
//            new Dictionary<string, List<Employee>>();

//        departments["IT"] = new List<Employee>()
//        {
//            new Employee { Id = 1, Name = "Rahul", Designation = "Developer" },
//            new Employee { Id = 2, Name = "Priya", Designation = "Tester" },
//            new Employee { Id = 3, Name = "Arjun", Designation = "Manager" }
//        };

//        departments["HR"] = new List<Employee>()
//        {
//            new Employee { Id = 4, Name = "Sneha", Designation = "HR Executive" },
//            new Employee { Id = 5, Name = "Kiran", Designation = "HR Manager" }
//        };

//        departments["Operations"] = new List<Employee>()
//        {
//            new Employee { Id = 6, Name = "Amit", Designation = "Operator" },
//            new Employee { Id = 7, Name = "Neha", Designation = "Coordinator" }
//        };

//        departments.Add("Finance", new List<Employee>());

//        AddEmployee(departments, "IT",
//            new Employee { Id = 8, Name = "Ravi", Designation = "Developer" });

//        SearchEmployee(departments, 2);

//        TransferEmployee(departments, 3, "IT", "HR");

//        Console.WriteLine("\nDepartment-wise Employee Count:");

//        int total = 0;
//        string highestDepartment = "";
//        int highestCount = 0;

//        foreach (var dept in departments)
//        {
//            int count = dept.Value.Count;

//            Console.WriteLine(dept.Key + ": " + count);

//            total += count;

//            if (count > highestCount)
//            {
//                highestCount = count;
//                highestDepartment = dept.Key;
//            }
//        }

//        Console.WriteLine("\nDepartment with Highest Employees: " + highestDepartment);
//        Console.WriteLine("Total Employees: " + total);
//    }

//    static void AddEmployee(Dictionary<string, List<Employee>> departments,
//                            string department, Employee employee)
//    {
//        if (!departments.ContainsKey(department))
//        {
//            Console.WriteLine("Department not found.");
//            return;
//        }

//        foreach (var dept in departments)
//        {
//            foreach (Employee e in dept.Value)
//            {
//                if (e.Id == employee.Id)
//                {
//                    Console.WriteLine("Employee ID already exists.");
//                    return;
//                }
//            }
//        }

//        departments[department].Add(employee);
//        Console.WriteLine("Employee added successfully.");
//    }

//    static void SearchEmployee(Dictionary<string, List<Employee>> departments, int id)
//    {
//        foreach (var dept in departments)
//        {
//            foreach (Employee e in dept.Value)
//            {
//                if (e.Id == id)
//                {
//                    Console.WriteLine("\nEmployee Found: " + e.Name);
//                    Console.WriteLine("Department: " + dept.Key);
//                    Console.WriteLine("Designation: " + e.Designation);
//                    return;
//                }
//            }
//        }

//        Console.WriteLine("Employee not found.");
//    }

//    static void TransferEmployee(Dictionary<string, List<Employee>> departments,
//                                 int id, string from, string to)
//    {
//        if (!departments.ContainsKey(from) || !departments.ContainsKey(to))
//        {
//            Console.WriteLine("Department not found.");
//            return;
//        }

//        Employee employee = null;

//        foreach (Employee e in departments[from])
//        {
//            if (e.Id == id)
//            {
//                employee = e;
//                break;
//            }
//        }

//        if (employee == null)
//        {
//            Console.WriteLine("Employee not found.");
//            return;
//        }

//        departments[from].Remove(employee);
//        departments[to].Add(employee);

//        Console.WriteLine("Employee transferred successfully.");
//    }

//    static void TechnicalSupport()
//    {
//        Console.WriteLine("\n===== EXERCISE 3: TECHNICAL SUPPORT SYSTEM =====");

//        Queue<Ticket> pendingTickets = new Queue<Ticket>();
//        Stack<Ticket> resolvedTickets = new Stack<Ticket>();

//        pendingTickets.Enqueue(new Ticket { TicketId = 101, Description = "Password reset", Status = "Pending" });
//        pendingTickets.Enqueue(new Ticket { TicketId = 102, Description = "Network issue", Status = "Pending" });
//        pendingTickets.Enqueue(new Ticket { TicketId = 103, Description = "Software installation", Status = "Pending" });
//        pendingTickets.Enqueue(new Ticket { TicketId = 104, Description = "Printer issue", Status = "Pending" });
//        pendingTickets.Enqueue(new Ticket { TicketId = 105, Description = "Email configuration", Status = "Pending" });

//        pendingTickets.Enqueue(new Ticket
//        {
//            TicketId = 106,
//            Description = "System error",
//            Status = "Pending"
//        });

//        Console.WriteLine("\nProcessing Tickets:");

//        Ticket processed = pendingTickets.Dequeue();
//        processed.Status = "Resolved";
//        resolvedTickets.Push(processed);

//        Console.WriteLine(processed.TicketId + " " + processed.Description + " " + processed.Status);

//        processed = pendingTickets.Dequeue();
//        processed.Status = "Resolved";
//        resolvedTickets.Push(processed);

//        Console.WriteLine(processed.TicketId + " " + processed.Description + " " + processed.Status);

//        Console.WriteLine("\nPending Tickets:");

//        foreach (Ticket t in pendingTickets)
//        {
//            Console.WriteLine(t.TicketId + " " + t.Description + " " + t.Status);
//        }

//        if (resolvedTickets.Count > 0)
//        {
//            Ticket latest = resolvedTickets.Peek();

//            Console.WriteLine("\nMost Recently Resolved Ticket:");
//            Console.WriteLine(latest.TicketId + " " + latest.Description);
//        }

//        if (resolvedTickets.Count > 0)
//        {
//            Ticket reopened = resolvedTickets.Pop();

//            reopened.Status = "Pending";

//            pendingTickets.Enqueue(reopened);

//            Console.WriteLine("\nTicket Reopened: " + reopened.TicketId);
//        }

//        Console.WriteLine("\nPending Ticket Count: " + pendingTickets.Count);
//        Console.WriteLine("Resolved Ticket Count: " + resolvedTickets.Count);
//    }

//    static void TrainingRegistration()
//    {
//        Console.WriteLine("\n===== EXERCISE 4: TRAINING REGISTRATION =====");

//        Dictionary<string, HashSet<string>> courses =
//            new Dictionary<string, HashSet<string>>();

//        courses["C#"] = new HashSet<string>()
//        {
//            "Rahul", "Priya", "Amit"
//        };

//        courses["Angular"] = new HashSet<string>()
//        {
//            "Priya", "Sneha", "Rahul"
//        };

//        courses["SQL"] = new HashSet<string>()
//        {
//            "Amit", "Kiran", "Sneha"
//        };

//        RegisterParticipant(courses, "C#", "Kiran");

//        RegisterParticipant(courses, "Angular", "Priya");

//        courses["SQL"].Remove("Kiran");

//        Console.WriteLine("\nParticipants Removed: Kiran from SQL");

//        HashSet<string> allParticipants = new HashSet<string>();

//        foreach (var course in courses)
//        {
//            foreach (string participant in course.Value)
//            {
//                allParticipants.Add(participant);
//            }
//        }

//        Console.WriteLine("\nAll Unique Participants:");

//        foreach (string name in allParticipants)
//        {
//            Console.WriteLine(name);
//        }

//        Console.WriteLine("\nParticipants attending both C# and Angular:");

//        foreach (string name in courses["C#"])
//        {
//            if (courses["Angular"].Contains(name))
//            {
//                Console.WriteLine(name);
//            }
//        }

//        Console.WriteLine("\nParticipants attending all three courses:");

//        foreach (string name in courses["C#"])
//        {
//            if (courses["Angular"].Contains(name) &&
//                courses["SQL"].Contains(name))
//            {
//                Console.WriteLine(name);
//            }
//        }

//        Console.WriteLine("\nCourse-wise Participant Count:");

//        foreach (var course in courses)
//        {
//            Console.WriteLine(course.Key + ": " + course.Value.Count);
//        }

//        Console.WriteLine("\nTotal Unique Participants: " + allParticipants.Count);
//    }

//    static void RegisterParticipant(Dictionary<string, HashSet<string>> courses,
//                                    string course, string participant)
//    {
//        if (!courses.ContainsKey(course))
//        {
//            Console.WriteLine("Course not found.");
//            return;
//        }

//        if (courses[course].Add(participant))
//        {
//            Console.WriteLine(participant + " registered successfully.");
//        }
//        else
//        {
//            Console.WriteLine("Participant already registered.");
//        }
//    }
//}

//using System;
//class Program
//{
//    public delegate int Operation(int a, int b);
//    public static int Add(int a ,int b)
//    {
//        return a + b;
//    }
//    public static int Multiply(int a, int b)
//    {
//        return a * b;
//    }
//    public static void Main(string[] args)
//    {
//        Operation op = Add;
//        Console.WriteLine(op(10, 20));
//        op = Multiply;
//        Console.WriteLine(op(10, 20);
//    }
//}








//using System;

//class Program
//{
//    public delegate double DeliveryCharge(double distance);

//    public static double StandardDelivery(double distance)
//    {
//        return distance * 10;
//    }

//    public static double ExpressDelivery(double distance)
//    {
//        return distance * 20;
//    }

//    public static void ProcessDelivery(double distance, DeliveryCharge calculate)
//    {
//        double charge = calculate(distance);

//        Console.WriteLine("Delivery charge: " + charge);
//    }

//    public static void Main(string[] args)
//    {
//        ProcessDelivery(15, StandardDelivery);

//        ProcessDelivery(15, ExpressDelivery);
//    }
//}









//using System;

//class OrderService
//{
//    public delegate void OrderHandler(string orderId);

//    public event OrderHandler? OrderPlaced;

//    public void PlaceOrder(string orderId)
//    {
//        Console.WriteLine("Order placed: " + orderId);

//        OrderPlaced?.Invoke(orderId);
//    }
//}

//class Program
//{
//    public static void SendEmail(string orderId)
//    {
//        Console.WriteLine("Email sent for: " + orderId);
//    }

//    public static void SendSMS(string orderId)
//    {
//        Console.WriteLine("SMS sent for: " + orderId);
//    }

//    public static void NotifyWarehouse(string orderId)
//    {
//        Console.WriteLine("Warehouse notified: " + orderId);
//    }

//    public static void Main(string[] args)
//    {
//        OrderService service = new OrderService();

//        // Subscribe to the event
//        service.OrderPlaced += SendEmail;
//        service.OrderPlaced += SendSMS;
//        service.OrderPlaced += NotifyWarehouse;

//        service.PlaceOrder("ORD101");

//        // Unsubscribe from the event
//        service.OrderPlaced -= SendSMS;

//        Console.WriteLine();

//        service.PlaceOrder("ORD102");
//    }
//}



//using System;

//class Program
//{
//    public delegate int Operation(int a, int b);

//    public static void Main(string[] args)
//    {
//        Operation add = (a, b) => a + b; // Lambda Expression

//        Operation subtract = (a, b) => a - b;

//        Operation multiply = (a, b) => a * b;

//        Console.WriteLine("Addition: " + add(20, 10));

//        Console.WriteLine("Subtraction: " + subtract(20, 10));

//        Console.WriteLine("Multiplication: " + multiply(20, 10));

//        Operation calculate = (a, b) =>
//        {
//            int result = a + b;
//            Console.WriteLine("Calculating...");
//            return result;
//        };
//        Console.WriteLine(calculate(10, 20));
//    }
//}








//using System;
//using System.Collections.Generic;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<int> numbers = new List<int>()
//        {
//            10, 15, 20, 25, 30, 35, 40
//        };

//        // Find the first number greater than 25
//        int result = numbers.Find(n => n > 25);

//        Console.WriteLine("First match: " + result);

//        // Find all even numbers
//        List<int> even = numbers.FindAll(n => n % 2 == 0);

//        Console.WriteLine("Even numbers: " + string.Join(", ", even));

//        // Check whether any number is greater than 35
//        bool exists = numbers.Exists(n => n > 35);

//        Console.WriteLine("Exists: " + exists);

//        // Remove all numbers below 25
//        numbers.RemoveAll(n => n < 25);

//        Console.WriteLine("Remaining: " + string.Join(", ", numbers));
//    }
//}






//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<int> numbers = new List<int>()
//        {
//            40, 10, 30, 20, 50, 20, 60
//        };

//        // 1. Where - Filter elements -- Language Integrated Query -- LINQ
//        var filtered = numbers.Where(n => n > 30);
//        Console.WriteLine("Filtered: " + string.Join(", ", filtered));

//        // 2. Select - Transform elementsA
//        var squares = numbers.Select(n => n * n);
//        Console.WriteLine("Squares: " + string.Join(", ", squares));

//        // 3. OrderBy - Ascending order
//        var ascending = numbers.OrderBy(n => n);
//        Console.WriteLine("Ascending: " + string.Join(", ", ascending));

//        // 4. OrderByDescending - Descending order
//        var descending = numbers.OrderByDescending(n => n);
//        Console.WriteLine("Descending: " + string.Join(", ", descending));

//        // 5. Distinct - Remove duplicates from result
//        var unique = numbers.Distinct();
//        Console.WriteLine("Unique: " + string.Join(", ", unique));

//        // 6. Aggregate operations
//        Console.WriteLine("Count: " + numbers.Count());
//        Console.WriteLine("Sum: " + numbers.Sum());
//        Console.WriteLine("Average: " + numbers.Average());
//        Console.WriteLine("Maximum: " + numbers.Max());
//        Console.WriteLine("Minimum: " + numbers.Min());

//        // 7. First matching element
//        Console.WriteLine("First match: " + numbers.First(n => n > 25));

//        // 8. Last element
//        Console.WriteLine("Last: " + numbers.Last());

//        // 9. Any - Check if at least one element matches
//        Console.WriteLine("Any above 50: " + numbers.Any(n => n > 50));

//        // 10. All - Check if every element matches
//        Console.WriteLine("All above 0: " + numbers.All(n => n > 0));

//        // 11. Take - Retrieve first 3 elements
//        var firstThree = numbers.Take(3);
//        Console.WriteLine("Take: " + string.Join(", ", firstThree));

//        // 12. Skip - Skip first 3 elements
//        var remaining = numbers.Skip(3);
//        Console.WriteLine("Skip: " + string.Join(", ", remaining));

//        // 13. Combine multiple operations
//        var result = numbers
//            .Where(n => n > 20)
//            .OrderByDescending(n => n)
//            .Take(3);

//        Console.WriteLine("Combined: " + string.Join(", ", result));
//    }
//}



//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; } = "";
//    public string Department { get; set; } = "";
//    public decimal Salary { get; set; }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Employee> employees = new List<Employee>()
//        {
//            new Employee { Id = 101, Name = "Rahul", Department = "IT", Salary = 60000 },
//            new Employee { Id = 102, Name = "Priya", Department = "HR", Salary = 45000 },
//            new Employee { Id = 103, Name = "Amit", Department = "IT", Salary = 80000 },
//            new Employee { Id = 104, Name = "Sneha", Department = "HR", Salary = 50000 },
//            new Employee { Id = 105, Name = "Kiran", Department = "Finance", Salary = 70000 }
//        };

//        // 1. Filtering
//        Console.WriteLine("IT Employees:");

//        var itEmployees = employees.Where(e => e.Department == "IT");

//        foreach (var emp in itEmployees)
//        {
//            Console.WriteLine(emp.Name);
//        }

//        // 2. Projection - Retrieve only names
//        var names = employees.Select(e => e.Name);

//        Console.WriteLine("Names: " + string.Join(", ", names));

//        // 3. Sorting
//        Console.WriteLine("Sorted by Salary:");

//        var sorted = employees.OrderByDescending(e => e.Salary);

//        foreach (var emp in sorted)
//        {
//            Console.WriteLine($"{emp.Name} - {emp.Salary}");
//        }

//        // 4. Aggregation
//        Console.WriteLine("Total Salary: " + employees.Sum(e => e.Salary));

//        Console.WriteLine("Average Salary: " + employees.Average(e => e.Salary));

//        Console.WriteLine("Maximum Salary: " + employees.Max(e => e.Salary));

//        // 5. Find a particular employee
//        var employee = employees.FirstOrDefault(e => e.Id == 103);

//        Console.WriteLine("Employee Found: " + employee?.Name);

//        // 6. Group by Department
//        var groups = employees.GroupBy(e => e.Department);

//        foreach (var group in groups)
//        {
//            Console.WriteLine("Department: " + group.Key);

//            foreach (var emp in group)
//            {
//                Console.WriteLine(emp.Name);
//            }
//        }

//        // 7. Department-wise salary aggregation
//        foreach (var group in groups)
//        {
//            Console.WriteLine($"{group.Key} - {group.Sum(e => e.Salary)}");
//        }

//        // 8. Top 2 highest-paid employees
//        var top = employees
//            .OrderByDescending(e => e.Salary)
//            .Take(2);

//        foreach (var emp in top)
//        {
//            Console.WriteLine($"{emp.Name} - {emp.Salary}");
//        }
//    }
//}


//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; } = "";
//    public int DepartmentId { get; set; }
//}

//class Department
//{
//    public int DepartmentId { get; set; }
//    public string DepartmentName { get; set; } = "";
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        List<Employee> employees = new List<Employee>()
//        {
//            new Employee { Id = 101, Name = "Rahul", DepartmentId = 1 },
//            new Employee { Id = 102, Name = "Priya", DepartmentId = 2 },
//            new Employee { Id = 103, Name = "Amit", DepartmentId = 1 },
//            new Employee { Id = 104, Name = "Sneha", DepartmentId = 3 },
//            new Employee { Id = 105, Name = "Kiran", DepartmentId = 5 }
//        };

//        List<Department> departments = new List<Department>()
//        {
//            new Department { DepartmentId = 1, DepartmentName = "IT" },
//            new Department { DepartmentId = 2, DepartmentName = "HR" },
//            new Department { DepartmentId = 3, DepartmentName = "Finance" },
//            new Department { DepartmentId = 4, DepartmentName = "Marketing" }
//        };

//var result = employees.Join(
//    departments,
//    e => e.DepartmentId,
//    d => d.DepartmentId,
//    (e, d) => new
//    {
//        e.Name,
//        d.DepartmentName
//    }
//);
//        var result = from e in employees
//                     join d in departments
//                     on e.DepartmentId equals d.DepartmentId
//                     select new
//                     {
//                         e.Name,
//                         d.DepartmentName
//                     };

//        foreach (var item in result)
//        {
//            Console.WriteLine($"{item.Name} - {item.DepartmentName}");
//        }
//    }
//}



//using System;

//public static class NumberExtensions
//{
//    public static bool IsEven(this int number)
//    {
//        return number % 2 == 0;
//    }

//    public static int Square(this int number)
//    {
//        return number * number;
//    }

//    public static bool IsPositive(this int number)
//    {
//        return number > 0;
//    }
//}

//class Program
//{
//    public static void Main(string[] args)
//    {
//        int number = 10;

//        Console.WriteLine("Even: " + number.IsEven());

//        Console.WriteLine("Square: " + number.Square());

//        Console.WriteLine("Positive: " + number.IsPositive());
//    }
//}


//class Program
//{
//    public static void Main(string[] args)
//    {
//        object[] values = {100, 100.5, "Hello", true, 'A' };
//        foreach (object value in values)
//        {
//            switch (value)
//            {
//                case int i:
//                    Console.WriteLine($"Integer: {i}");
//                    break;
//                case double d:
//                    Console.WriteLine($"Double: {d}");
//                    break;
//                case string s:
//                    Console.WriteLine($"String: {s}");
//                    break;
//                case bool b:
//                    Console.WriteLine($"Boolean: {b}");
//                    break;
//                case char c:
//                    Console.WriteLine($"Character: {c}");
//                    break;
//                default:
//                    Console.WriteLine("Unknown type");
//                    break;
//            }
//        }
//    }
//}



//using System;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        try
//        {
//            int a = 100;
//            int b = 0;

//            int result = a / b;
//            // 1000 records -- they are in memory
//            // some LINQ Statements
//            // Exception

//            Console.WriteLine(result);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Error: " + ex.Message);
//        }
//        finally
//        {
//            // Freeing up your memory
//            Console.WriteLine("Execution completed");
//        }

//        Console.WriteLine("Application continues...");
//    }
//}





//using System;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        try
//        {
//            Console.Write("Enter a number: ");

//            int number = int.Parse(Console.ReadLine()!);

//            int result = 100 / number;

//            Console.WriteLine("Result: " + result);
//        }
//        catch (FormatException)
//        {
//            Console.WriteLine("Please enter a valid integer");
//        }
//        catch (DivideByZeroException)
//        {
//            Console.WriteLine("Cannot divide by zero");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine("Unexpected error: " + ex.Message);
//        }
//        finally
//        {
//            Console.WriteLine("Operation completed");
//        }
//    }
//}








//using System;

//class Program
//{
//    public static void RegisterStudent(int age)
//    {
//        if (age < 18)
//        {
//            throw new ArgumentException("Minimum age is 18");
//        }

//        Console.WriteLine("Registration successful");
//    }

//    public static void Main(string[] args)
//    {
//        try
//        {
//            RegisterStudent(15);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//        }

//        Console.WriteLine("Application continues");
//    }
//}


//using System;

//class InsufficientStockException : Exception
//{
//    public InsufficientStockException(string message)
//        : base(message)
//    {
//    }
//}

//class Program
//{
//    public static void PlaceOrder(int quantity)
//    {
//        int availableStock = 10;

//        if (quantity > availableStock)
//        {
//            throw new InsufficientStockException(
//                "Requested quantity exceeds available stock");
//        }

//        Console.WriteLine("Order placed successfully");
//    }

//    public static void Main(string[] args)
//    {
//        try
//        {
//            PlaceOrder(15);
//        }
//        catch (InsufficientStockException ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//    }
//}


////Exercise
//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public string Category { get; set; }
//    public double Price { get; set; }
//    public int Quantity { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<Product> products = new List<Product>
//        {
//            new Product { Id = 101, Name = "Laptop", Category = "Electronics", Price = 55000, Quantity = 10 },
//            new Product { Id = 102, Name = "Mouse", Category = "Accessories", Price = 800, Quantity = 20 },
//            new Product { Id = 103, Name = "Keyboard", Category = "Accessories", Price = 1500, Quantity = 15 },
//            new Product { Id = 104, Name = "Monitor", Category = "Electronics", Price = 12000, Quantity = 5 },
//            new Product { Id = 105, Name = "Webcam", Category = "Accessories", Price = 3000, Quantity = 3 },
//            new Product { Id = 106, Name = "Tablet", Category = "Electronics", Price = 25000, Quantity = 8 }
//        };

//        Console.WriteLine("Products above 5000:");
//        var above5000 = products.Where(p => p.Price > 5000);
//        foreach (var p in above5000)
//            Console.WriteLine(p.Name);

//        Console.WriteLine("\nProduct Names:");
//        var names = products.Select(p => p.Name);
//        foreach (var name in names)
//            Console.WriteLine(name);

//        Console.WriteLine("\nProducts sorted by price:");
//        var sorted = products.OrderByDescending(p => p.Price);
//        foreach (var p in sorted)
//            Console.WriteLine(p.Name + " " + p.Price);

//        Console.WriteLine("\nThree most expensive products:");
//        var top3 = products.OrderByDescending(p => p.Price).Take(3);
//        foreach (var p in top3)
//            Console.WriteLine(p.Name + " " + p.Price);

//        Console.WriteLine("\nProducts grouped by category:");
//        var groups = products.GroupBy(p => p.Category);
//        foreach (var group in groups)
//        {
//            Console.WriteLine(group.Key);
//            foreach (var p in group)
//                Console.WriteLine(p.Name);
//        }

//        Console.WriteLine("\nAverage Price:");
//        Console.WriteLine(products.Average(p => p.Price));

//        Console.WriteLine("\nTotal Inventory Value:");
//        Console.WriteLine(products.Sum(p => p.Price * p.Quantity));

//        Console.WriteLine("\nProducts with quantity below 5:");
//        var lowStock = products.Where(p => p.Quantity < 5);
//        foreach (var p in lowStock)
//            Console.WriteLine(p.Name);
//    }
//}





//using System;

//delegate double DeliveryCharge(double distance);

//class Program
//{
//    static double CalculateDelivery(double distance, DeliveryCharge charge)
//    {
//        return charge(distance);
//    }

//    static void Main()
//    {
//        DeliveryCharge standard = distance => distance * 10;
//        DeliveryCharge express = distance => distance * 20;
//        DeliveryCharge premium = distance => distance * 30;

//        double distance = 25;

//        Console.WriteLine("Standard: " + CalculateDelivery(distance, standard));
//        Console.WriteLine("Express: " + CalculateDelivery(distance, express));
//        Console.WriteLine("Premium: " + CalculateDelivery(distance, premium));
//    }
//}




//using System;

//class TemperatureSensor
//{
//    public int Temperature { get; set; }

//    public event Action<int> TemperatureExceeded;

//    public void UpdateTemperature(int temperature)
//    {
//        Temperature = temperature;

//        Console.WriteLine("Temperature: " + Temperature);

//        if (Temperature > 40)
//        {
//            TemperatureExceeded?.Invoke(Temperature);
//        }
//    }
//}

//class Program
//{
//    static void SendAlert(int temperature)
//    {
//        Console.WriteLine("Alert! High temperature: " + temperature);
//    }

//    static void LogTemperature(int temperature)
//    {
//        Console.WriteLine("Logged temperature: " + temperature);
//    }

//    static void Main()
//    {
//        TemperatureSensor sensor = new TemperatureSensor();

//        sensor.TemperatureExceeded += SendAlert;
//        sensor.TemperatureExceeded += LogTemperature;

//        sensor.UpdateTemperature(30);
//        sensor.UpdateTemperature(38);
//        sensor.UpdateTemperature(42);
//        sensor.UpdateTemperature(45);

//        sensor.TemperatureExceeded -= SendAlert;

//        Console.WriteLine("\nAfter unsubscribing SendAlert:");

//        sensor.UpdateTemperature(50);
//    }
//}




//using System;
//using System.Collections.Generic;
//using System.Linq;

//class Student
//{
//    public int StudentId { get; set; }
//    public string Name { get; set; }
//    public int CourseId { get; set; }
//}

//class Course
//{
//    public int CourseId { get; set; }
//    public string CourseName { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<Student> students = new List<Student>
//        {
//            new Student { StudentId = 101, Name = "Rahul", CourseId = 1 },
//            new Student { StudentId = 102, Name = "Priya", CourseId = 2 },
//            new Student { StudentId = 103, Name = "Amit", CourseId = 1 },
//            new Student { StudentId = 104, Name = "Sneha", CourseId = 3 },
//            new Student { StudentId = 105, Name = "Kiran", CourseId = 5 }
//        };

//        List<Course> courses = new List<Course>
//        {
//            new Course { CourseId = 1, CourseName = "C#" },
//            new Course { CourseId = 2, CourseName = "Angular" },
//            new Course { CourseId = 3, CourseName = "SQL" },
//            new Course { CourseId = 4, CourseName = "Python" }
//        };

//        Console.WriteLine("Inner Join:");

//        var innerJoin = from s in students
//                        join c in courses
//                        on s.CourseId equals c.CourseId
//                        select new { s.Name, c.CourseName };

//        foreach (var item in innerJoin)
//            Console.WriteLine(item.Name + " - " + item.CourseName);

//        Console.WriteLine("\nLeft Join:");

//        var leftJoin = from s in students
//                       join c in courses
//                       on s.CourseId equals c.CourseId into studentCourses
//                       from c in studentCourses.DefaultIfEmpty()
//                       select new
//                       {
//                           s.Name,
//                           CourseName = c == null ? "Not Assigned" : c.CourseName
//                       };

//        foreach (var item in leftJoin)
//            Console.WriteLine(item.Name + " - " + item.CourseName);

//        Console.WriteLine("\nStudents Grouped by CourseId:");

//        var groups = students.GroupBy(s => s.CourseId);

//        foreach (var group in groups)
//        {
//            Console.WriteLine("CourseId: " + group.Key +
//                              " Count: " + group.Count());
//        }
//    }
//}




//using System;

//static class StringExtensions
//{
//    public static int WordCount(this string text)
//    {
//        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
//    }

//    public static string ReverseText(this string text)
//    {
//        char[] chars = text.ToCharArray();
//        Array.Reverse(chars);
//        return new string(chars);
//    }

//    public static bool IsPalindrome(this string text)
//    {
//        string reversed = text.ReverseText();
//        return text.Equals(reversed, StringComparison.OrdinalIgnoreCase);
//    }

//    public static string RemoveSpaces(this string text)
//    {
//        return text.Replace(" ", "");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        string text = "Welcome to C Sharp";
//        string word = "madam";

//        Console.WriteLine("Word Count: " + text.WordCount());

//        Console.WriteLine("Reverse Text: " + text.ReverseText());

//        Console.WriteLine("Is Palindrome: " + word.IsPalindrome());

//        Console.WriteLine("Remove Spaces: " + text.RemoveSpaces());
//    }
//}





//using System;
//using System.Collections.Generic;

//class SupportTicket
//{
//    public int TicketId { get; set; }
//    public string Description { get; set; }
//    public int Priority { get; set; }
//    public string Status { get; set; }
//}

//class Program
//{
//    static void Main()
//    {
//        List<SupportTicket> tickets = new List<SupportTicket>
//        {
//            new SupportTicket { TicketId = 101, Description = "Server Down", Priority = 1, Status = "Open" },
//            new SupportTicket { TicketId = 102, Description = "Login Issue", Priority = 2, Status = "Open" },
//            new SupportTicket { TicketId = 103, Description = "UI Bug", Priority = 3, Status = "Closed" },
//            new SupportTicket { TicketId = 104, Description = "Minor Error", Priority = 4, Status = "Open" },
//            new SupportTicket { TicketId = 105, Description = "Network Issue", Priority = 5, Status = "Closed" }
//        };

//        foreach (var ticket in tickets)
//        {
//            string classification = ticket.Priority switch
//            {
//                1 => "Critical",
//                2 => "High",
//                3 => "Medium",
//                4 => "Low",
//                _ => "Invalid"
//            };

//            Console.WriteLine(ticket.TicketId + " - " + classification);

//            if (ticket is { Priority: 1, Status: "Open" })
//            {
//                Console.WriteLine("Critical Open Ticket Found: " + ticket.Description);
//            }
//        }

//        SupportTicket missingTicket = null;

//        if (missingTicket is null)
//        {
//            Console.WriteLine("Ticket not found");
//        }
//    }
//}






//using System;

//class InsufficientStockException : Exception
//{
//    public InsufficientStockException(string message) : base(message)
//    {
//    }
//}

//class Product
//{
//    public int Stock { get; set; } = 20;

//    public void Purchase(int quantity)
//    {
//        if (quantity <= 0)
//        {
//            throw new ArgumentException("Quantity must be greater than zero");
//        }

//        if (quantity > Stock)
//        {
//            throw new InsufficientStockException("Insufficient stock available");
//        }

//        Stock -= quantity;

//        Console.WriteLine("Order successful");
//        Console.WriteLine("Remaining Stock: " + Stock);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Product product = new Product();

//        try
//        {
//            Console.Write("Enter quantity to purchase: ");

//            int quantity = int.Parse(Console.ReadLine());

//            product.Purchase(quantity);
//        }
//        catch (FormatException)
//        {
//            Console.WriteLine("Invalid input. Please enter a number.");
//        }
//        catch (ArgumentException ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//        catch (InsufficientStockException ex)
//        {
//            Console.WriteLine(ex.Message);
//        }
//        finally
//        {
//            Console.WriteLine("Order processing completed");
//        }
//    }
//}

