

namespace OOPAssignment
{
    // Child class - Cat
    public class Cat : Animal
    {
        public Cat(string name) : base(name)
        {
        }

        public override void Speak()
        {
            Console.WriteLine($"{Name}: Meow!");
        }
    }
}
