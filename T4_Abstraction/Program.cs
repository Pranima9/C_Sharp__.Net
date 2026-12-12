class Program
{
    static void Main()
    {
        Car car = new Car();
        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        Bike bike = new Bike();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}