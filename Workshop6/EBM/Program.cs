public class Rectangle
{
    // private fields that hold the actual data.
    private double length;
    private double breadth;

    // 1. CONVERTING PROPERTIES
 
    // New way (Expression-bodied):
    // We use the '=>' arrow symbol to say "the getter returns this value".
    // For the setter, we use '=>' to assign the incoming 'value' to the field.
    public double Length
    {
        get => length;
        set => length = value;
    }

    // Same logic here for the Breadth property.
    public double Breadth
    {
        get => breadth;
        set => breadth = value;
    }

    // 2. CONVERTING METHODS
    // New way (Expression-bodied):
    // We remove the curly braces { } and the 'return' keyword.
    // We just point the method directly to the calculation.
    public double GetArea() => length * breadth;

    // Similar to GetArea, just pointing to the string format.
    public string ShowDetails() => $"Length: {length}, Breadth: {breadth}";

    // 3. ADDING THE NEW PERIMETER METHOD
    // The formula for perimeter is 2 * (length + breadth).
    // We write it as an expression-bodied member just like GetArea.
    public double GetPerimeter() => 2 * (length + breadth);
}