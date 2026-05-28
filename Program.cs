using System;

class Program
{
    static void Main(string[] args)
    {
        // Instantiate an Employee object and set its properties.
        Employee employee = new Employee()
        {
            FirstName = "Sample",
            LastName = "Student",
            Id = 1
        };

        // Call the SayName() method from the Employee class.
        employee.SayName();

        // POLYMORPHISM:
        // Create an object of type IQuittable, but assign it an Employee instance.
        // This works because Employee implements the IQuittable interface.
        IQuittable quitter = employee;

        // Call the Quit() method using the interface type.
        quitter.Quit();

        // Keep the console window open.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
