class Program
{
    static void Main()
    {
        Car car = new Car { Brand = "Toyota", Speed = 120, Seats = 5 };
        Motorcycle bike = new Motorcycle { Brand = "Honda", Speed = 80, HasSideCar = false };

        // Methods from the BASE class are reused
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}