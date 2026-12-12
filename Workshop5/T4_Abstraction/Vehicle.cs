using System;

public abstract class Vehicle
{
    // No body - children MUST implement
    public abstract void StartEngine();
    public abstract void StopEngine();

    // Concrete method - shared by all
    public void Display()
    {
        Console.WriteLine("This is a vehicle");
    }
}

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine started with a key turn.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Car engine stopped.");
    }
}

public class Bike : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine started with a kick.");
    }

    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stopped.");
    }
}