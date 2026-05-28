using System;

// The Employee class inherits from Person and implements the IQuittable interface.
// This means Employee MUST define the Quit() method.
public class Employee : Person, IQuittable
{
    // Property to store the employee's ID number.
    public int Id { get; set; }

    // Implement the SayName() method inherited from the abstract Person class.
    public override void SayName()
    {
        Console.WriteLine("Name: " + FirstName + " " + LastName);
    }

    // Implement the Quit() method required by the IQuittable interface.
    public void Quit()
    {
        Console.WriteLine("Employee has quit the job.");
    }
}
