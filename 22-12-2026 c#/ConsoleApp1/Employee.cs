////using System;
////using System.Collections.Generic;
////using System.Text;

////namespace ConsoleApp1
////{
////    internal class Employee
////    {
////        //public int ID { get; set; }
////        //public string Name { get; set; }
////        //public string Department { get; set; }
////        //public int Salary { get; set; }
////        //public void DisplayDetails()
////        //{
////        //    Console.WriteLine($"Employee ID: {ID}");
////        //    Console.WriteLine($"Employee Name: {Name}");
////        //    Console.WriteLine($"Employee Department: {Department}");
////        //    Console.WriteLine($"Employee Salary: {Salary}");
////        //}
////        public int Id;
////        public string Name;
////        public string Department;
////        public decimal Salary;

////        // Parameterized Constructor

////        public Employee()
////        { 
////        }
////        public Employee(int id, string name,
////                        string department, decimal salary)
////        {
////            Id = id;
////            Name = name;
////            Department = department;
////            Salary = salary;

////            Console.WriteLine("Constructor executed");
////        }

////        // Method to display employee details
////        public void DisplayDetails()
////        {
////            Console.WriteLine($"ID: {Id}");
////            Console.WriteLine($"Name: {Name}");
////            Console.WriteLine($"Department: {Department}");
////            Console.WriteLine($"Salary: {Salary}");
////        }
////    }
////}
////class Employee
////{
////    private decimal salary;
////    public decimal Salary
////    {
////        get
////        {
////            return salary;
////        }
////        set
////        {
////            if ((value >= 0))
////            {
////                salary = value;
////            }
////            else
////            {
////                Console.WriteLine("Salary cannot be negative.");
////            }
////        }
////    }
////}
////class Employee
////{
////    public int Id { get; set; }

////    public string Name { get; set; } = "";

////    public decimal Salary { get; set; }

////    public void DisplayDetails()
////    {
////        Console.WriteLine($"ID: {Id}");
////        Console.WriteLine($"Name: {Name}");
////        Console.WriteLine($"Salary: {Salary}");
////    }
////}

////class Employee
////{
////    public string Name { get; set; }
////    public Employee(String name)
////    {
////        Name = name;
////        Console.WriteLine("Employee constructor" + Name);
////    }
////}
////class Employee
////{
////    public virtual void Work()
////    {
////        Console.WriteLine("Employee is working");
////    }
////}
////class Developer : Employee
////{
////    public override void Work()
////    {
////        Console.WriteLine("Developer is coding");
////    }
////}
////class Manager : Employee
////{
////    public override void Work()
////    {
////        Console.WriteLine("Manager is managing");
////    }
////}
////class Tester : Employee
////{
////    public override void Work()
////    {
////        Console.WriteLine("Tester is testing");
////    }
////}

////abstract class Report
////{
////    public string Title { get; set; } = "";

////    public abstract void Generate();

////    public void DisplayTitle()
////    {
////        Console.WriteLine($"Report: {Title}");
////    }
////}

////class PdfReport : Report // Take the data and generate pdf
////{
////    public override void Generate()
////    {
////        Console.WriteLine("Generating PDF report");
////    }
////}

////class ExcelReport : Report // // Take the data and generate Excel
////{
////    public override void Generate()
////    {
////        Console.WriteLine("Generating Excel report");
////    }
////}


////class CsvReport : Report // Take the data and generate Csv
////{
////    public override void Generate()
////    {
////        Console.WriteLine("Generating CSV report");
////    }
////}





////// class with Payment method -- abstract class

////// GPAY class -- Payment method

////// Phonepe class -- Payment method

////// Amazonpay class -- Payment method

////// UI -- radio buttons -- phonepe -- dynamically -- 

//interface INotification
//{
//    void Send(string message); // gmaps(lat,long)
//}

//class EmailNotification : INotification
//{
//    public void Send(string message)
//    {
//        Console.WriteLine($"Email sent: {message}");
//    }
//}

//class SmsNotification : INotification
//{
//    public void Send(string message)
//    {
//        Console.WriteLine($"SMS sent: {message}");
//    }
//}

//class WhatsAppNotification : INotification
//{
//    public void Send(string message)
//    {
//        Console.WriteLine($"WhatsApp sent: {message}");
//    }
//}