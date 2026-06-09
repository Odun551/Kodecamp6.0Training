


// A class called "Animal" with the properties, methods and constructors using inheritance and polymorphism

namespace OOPAssignment
{
    // Base class
    public class Animal
    {
        public string Name { get; set; }

        public Animal(string name)
        {
            Name = name;
        }

        public virtual void Speak()
        {
            Console.WriteLine($"{Name}: ...");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Animal[] animals =
            {
                new Dog("Buddy"),
                new Cat("Whiskers"),
                new Cow("Bessie"),
                new Dog("Max"),
            };

            // Polymorphism:
            // Even though the array type is Animal[],
            // the overridden Speak() method of each actual animal object is called.
            foreach (Animal animal in animals)
            {
                animal.Speak();
            }
        }
    }
}
