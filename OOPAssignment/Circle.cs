

using OOPAssignment;


    // Circle provides a concrete Area() using the circle formula.
    public class Circle : Shape
    {
    public double radius { get; set; }

        public Circle(double Radius, string colour) : base(colour)
        {
            radius = Radius;
        }

        public override double Area()
        {
            return Math.PI * radius * radius;
        }
    }


