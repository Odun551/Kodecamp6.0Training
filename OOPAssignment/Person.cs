


// A class called "Person" with the properties, methods and constructors.


namespace OOPAssignment
{
    public class Person
    {
        // Properties
        public string Name { get; set; }
        public string City { get; set; }

        private int age;

        public int Age
            // Age Validation
        {
            get { return age; }
            set
            {
                if (value < 0 || value > 150)
                {
                    throw new ArgumentException("Age must be between 0 and 150.");
                }

                age = value;
            }
        }

        // Computed property called IsAdult
        public bool IsAdult
        {
            get
            {
                return Age >= 18;
            }
        }


        //Default/Parameterless Constructors

        public Person()
        {
            
        }

        // Parameter Constaructor
        public Person(string name, int age, string city)
        {
            Name= name;
            Age = age;
            City = city;
        }


        // Method

        public void Greet()
        {
            Console.WriteLine($"Hi, my name is {Name}, I am {Age} years old and I live in {City}.");
        }
    }
}

