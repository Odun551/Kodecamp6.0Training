
// Task 4 – Shape Calculator (Abstract Class)


namespace OOPAssignment
{
    public abstract class Shape
    {

        public string Colour { get; set; }

        public Shape(string colour)
        {
            Colour = colour;
        }

        public abstract double Area();

        public void Describe()
        {
            Console.WriteLine($"I am a {Colour} shape with area {Area()}.");
        }


    }
}
