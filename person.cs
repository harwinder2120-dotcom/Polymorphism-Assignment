using System;

// This abstract class represents a person with a first and last name.
// It cannot be instantiated directly.
public abstract class Person
{
    public string FirstName { get; set; }
    public string LastName { get; set; }

    // Abstract method that must be implemented in any derived class.
    public abstract void SayName();
}
