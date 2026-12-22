
using System;

class Patient
{
    public int PatientId { get; set; }
    public string Name { get; set; } = "";

    private int age;

    public int Age
    {
        get { return age; }
        set
        {
            if (value >= 0 && value <= 120)
            {
                age = value;
            }
            else
            {
                Console.WriteLine("Invalid age! Age must be between 0 and 120.");
            }
        }
    }

    public int NumberOfDays { get; set; }
    public decimal ChargePerDay { get; set; }

    public Patient()
    {
        PatientId = 0;
        Name = "";
        Age = 0;
        NumberOfDays = 0;
        ChargePerDay = 0;
    }

    public Patient(int patientId, string name, int age,
                   int numberOfDays, decimal chargePerDay)
    {
        PatientId = patientId;
        Name = name;
        Age = age;
        NumberOfDays = numberOfDays;
        ChargePerDay = chargePerDay;
    }

    public decimal CalculateBill()
    {
        return NumberOfDays * ChargePerDay;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("Patient ID: " + PatientId);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Number of Days: " + NumberOfDays);
        Console.WriteLine("Charge Per Day: " + ChargePerDay);
        Console.WriteLine("Total Bill: " + CalculateBill());
        Console.WriteLine("----------------------------");
    }
}
