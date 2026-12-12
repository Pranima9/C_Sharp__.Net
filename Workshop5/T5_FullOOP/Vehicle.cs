using System;
using System.Collections.Generic;

// ---------- ABSTRACT BASE CLASS ----------
public abstract class ElectronicDevice
{
    // Encapsulation: private fields
    private string brand;
    private double price;

    // Public properties to access fields
    public string Brand
    {
        get { return brand; }
        set { brand = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    // Constructor
    public ElectronicDevice(string brand, double price)
    {
        this.brand = brand;
        this.price = price;
    }

    // Abstract method - children must implement
    public abstract void ShowInfo();
}

// ---------- DERIVED CLASS: LAPTOP ----------
public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price) : base(brand, price) { }

    public void TurnOnBattery()
    {
        Console.WriteLine($"{Brand} laptop battery is now ON.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Laptop] Brand: {Brand}, Price: {Price}");
    }
}

// ---------- DERIVED CLASS: SMARTPHONE ----------
public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price) : base(brand, price) { }

    public void EnableCamera()
    {
        Console.WriteLine($"{Brand} smartphone camera is ENABLED.");
    }

    public override void ShowInfo()
    {
        Console.WriteLine($"[Smartphone] Brand: {Brand}, Price: {Price}");
    }
}

// ---------- STORE CLASS ----------
public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
    }

    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();   // polymorphic call

            // Downcasting: check the real runtime type, then call child-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }
        }
    }
}
