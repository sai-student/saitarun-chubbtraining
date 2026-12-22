using ConsoleApp1;

//public class Program
//{
//    public static void Main()
//    {
//        //Employee emp= new Employee();
//        //emp.ID = 87678;
//        //emp.Name = "Rohit";
//        //emp.Department= "IT";
//        //emp.Salary = 50000;
//        //emp.DisplayDetails();


//        //Calculator calc = new Calculator();

//        //calc.Add(20, 10);
//        //calc.Sub(20, 10);
//        //calc.Mul(20, 10);
//        //calc.Div(20, 10);


//        //Student s1 = new Student();

//        //s1.StudentId = 101;
//        //s1.Name = "Rohit";
//        //s1.Marks1 = 85;
//        //s1.Marks2 = 90;
//        //s1.Marks3 = 95;

//        //Student s2 = new Student();

//        //s2.StudentId = 102;
//        //s2.Name = "Virat";
//        //s2.Marks1 = 75;
//        //s2.Marks2 = 80;
//        //s2.Marks3 = 85;

//        //s1.DisplayDetails();
//        //s2.DisplayDetails();


//        //Rectangle r1 = new Rectangle();

//        //r1.Length = 10;
//        //r1.Width = 5;

//        //Rectangle r2 = new Rectangle();

//        //r2.Length = 20;
//        //r2.Width = 8;

//        //r1.DisplayDetails();
//        //r2.DisplayDetails();



//        //Vehicle v1 = new Vehicle();

//        //v1.RegistrationNumber = "AP39AB1234";
//        //v1.Brand = "Hyundai";
//        //v1.Model = "Creta";
//        //v1.Speed = 40;

//        //Vehicle v2 = new Vehicle();

//        //v2.RegistrationNumber = "AP39CD5678";
//        //v2.Brand = "Honda";
//        //v2.Model = "City";
//        //v2.Speed = 60;

//        //Console.WriteLine("Vehicle 1:");

//        //v1.Accelerate(30);
//        //v1.Brake(20);
//        //v1.DisplayDetails();

//        //Console.WriteLine("Vehicle 2:");

//        //v2.Accelerate(40);
//        //v2.Brake(120);
//        //v2.DisplayDetails();



//        //Book b1 = new Book();

//        //b1.BookId = 101;
//        //b1.Title = "C# Programming";
//        //b1.Author = "John";
//        //b1.IsAvailable = true;

//        //Book b2 = new Book();

//        //b2.BookId = 102;
//        //b2.Title = "Java Programming";
//        //b2.Author = "James";
//        //b2.IsAvailable = true;

//        //Book b3 = new Book();

//        //b3.BookId = 103;
//        //b3.Title = "Python Programming";
//        //b3.Author = "Guido";
//        //b3.IsAvailable = true;

//        //b1.BorrowBook();
//        //b2.BorrowBook();
//        //b2.BorrowBook();

//        //b1.DisplayDetails();
//        //b2.DisplayDetails();
//        //b3.DisplayDetails();

//        //b1.ReturnBook();

//        //b1.DisplayDetails();


//        //HotelRoom r1 = new HotelRoom();

//        //r1.RoomNumber = 101;
//        //r1.RoomType = "Deluxe";
//        //r1.PricePerNight = 3000;
//        //r1.IsOccupied = false;

//        //HotelRoom r2 = new HotelRoom();

//        //r2.RoomNumber = 102;
//        //r2.RoomType = "Premium";
//        //r2.PricePerNight = 5000;
//        //r2.IsOccupied = false;

//        //Console.WriteLine("Room 1:");

//        //r1.CheckIn();

//        //Console.WriteLine($"Total Bill: {r1.CalculateBill(3)}");

//        //r1.DisplayDetails();

//        //r1.CheckOut();

//        //Console.WriteLine("\nRoom 2:");

//        //r2.CheckIn();

//        //Console.WriteLine($"Total Bill: {r2.CalculateBill(2)}");

//        //r2.DisplayDetails();

//        ////r2.CheckOut();
//        //Employee emp1 = new Employee(101, "Rahul", "IT", 50000);

//        //emp1.DisplayDetails();

//        //Employee emp2 = new Employee(
//        //    102, "Priya", "HR", 45000
//        //);

//        //emp2.DisplayDetails();
//        //Employee emp1 = new Employee();
//        //emp1.Salary = 50000;
//        //Console.WriteLine($"Employee Salary: {emp1.Salary}");
//        //emp1.Salary = -20000; 
//        //Console.WriteLine($"Employee Salary: {emp1.Salary}");
//        //Library library = new Library();
//        //Console.WriteLine($"Available books: {library.AvailableBooks}");
//        //library.AddBooks(10);
//        //Console.WriteLine($"Available books: {library.AvailableBooks}");

//        //library.BorrowBooks(20);
//        //Console.WriteLine(library.AvailableBooks);
//        //library.BorrowBooks(100);
//        //Console.WriteLine(library.AvailableBooks);
//        //Developer dev = new Developer();
//        //dev.Id = 101;
//        //dev.Name = "Rahul";
//        //dev.Salary = 60000;
//        //dev.ProgrammingLanguage = "C#";

//        //dev.DisplayDetails();
//        //dev.WriteCode();

//        //Console.WriteLine();

//        //Manager mgr = new Manager();

//        //mgr.Id = 102;
//        //mgr.Name = "Priya";
//        //mgr.Salary = 90000;
//        //mgr.TeamSize = 10;

//        //mgr.DisplayDetails();
//        //mgr.ManageTeam();
//        //Developer dev = new Developer("Rahul");
//        //Console.WriteLine($"Developer Name: {dev.Name}");




//        calculator1 calc=new calculator1();
//        Console.WriteLine(calc.Add(10, 20));
//        Console.WriteLine(calc.Add(10, 20, 30)););
//        Console.WriteLine(calc.Add(10.5, 20.5));
//    }
//}


//class Program
//{
//    public static void Main(string[] args)
//    {
//        Employee emp1 = new Developer();
//        Employee emp2 = new Manager();
//        Employee emp3 = new Tester();

//        emp1.Work();
//        emp2.Work();
//        emp3.Work();
//    }
//}


//class Program
//{
//    public static void Main(string[] args)
//    {
//        Report report1 = new PdfReport();
//        report1.Title = "Employee Report";
//        report1.DisplayTitle();
//        report1.Generate();
//        Report report2 = new ExcelReport();
//        report2.Title = "Attendance Report";
//        report2.DisplayTitle();
//        report2.Generate();
//        Report report3 = new CsvReport();
//        report3.Title = "Sales Report";
//        report3.DisplayTitle();
//        report3.Generate();

//    }
//}

class Program
{
    public static void Main(string[] args)
    {
        INotification notification;
        notification = new EmailNotification();
        notification.Send("Hello via Email!");
        notification = new SmsNotification();
        notification.Send("Hello via SMS!");
        notification=new WhatsAppNotification();
        notification.Send("Hello via WhatsApp!");
    }
}




