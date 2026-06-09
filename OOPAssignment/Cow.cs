

namespace OOPAssignment
{
    // Child class - Cow
    public class Cow : Animal
    {
        public Cow(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Moo!");
        }
    }
}
