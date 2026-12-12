class Program
{
    static void Main()
    {
        Printer p = new Printer();
        p.Print("Hello");
        p.Print(42);
        p.Print("Repeated message", 3);
    }
}