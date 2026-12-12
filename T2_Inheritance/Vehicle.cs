using System;

// Base class
public class Vehicle
{
    public string Brand { get; set; }
    public int Speed { get; set; }

    public void Start()
    {
        Console.WriteLine($"{Brand} started moving at {Speed} km/h.");
    }

    public void Stop()
    {
        Console.WriteLine($"{Brand} stopped.");
    }

    // 'virtual' lets child classes override this
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Speed: {Speed}");
    }
}

// Derived class 1
public class Car : Vehicle
{
    public int Seats { get; set; }   // unique field

    public override void DisplayInfo()
    {
        base.DisplayInfo();          // reuse parent's logic
        Console.WriteLine($"Seats: {Seats}");
    }
}

// Derived class 2
public class Motorcycle : Vehicle
{
    public bool HasSideCar { get; set; } // unique field

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Side Car: {HasSideCar}");
    }
}