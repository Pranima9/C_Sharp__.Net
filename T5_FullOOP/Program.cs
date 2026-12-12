class Program
{
    static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 1200.50);
        Smartphone phone = new Smartphone("Samsung", 800.00);

        store.AddDevice(laptop);
        store.AddDevice(phone);

        Console.WriteLine("--- Device Details ---");
        store.ShowAllDeviceDetails();

        Console.WriteLine("\nRemoving laptop...");
        store.RemoveDevice(laptop);
        store.ShowAllDeviceDetails();
    }
}