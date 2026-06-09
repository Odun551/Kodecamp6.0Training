
// Rectangle provides a concrete Area() using width × height.

namespace OOPAssignment;

    public class Rectangle : Shape
{
    public double width {get; set;}
    public double height {get; set;}

    public Rectangle(double Width, double Height, string colour) : base(colour)
    {
        Width = width;
        Height = height;
    }

    public override double Area()
    {
        return width * height;
    }
}


