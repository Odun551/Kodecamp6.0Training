

using OOPAssignment;

// Class Person 

Console.WriteLine("Task 1:Person");
Console.WriteLine();


// Person created using default constructor
Person person1 = new Person();
person1.Name = "Unknown";
person1.Age = 0;
person1.City = " Not set";


// Person created using parameterized constructor

Person person2 = new Person("Odunayo", 99, "Lagos");

// Call method Greet() on both Constructors

person1.Greet();

Console.WriteLine();

person2.Greet();

// Testing Age Validation
Console.WriteLine();
Console.WriteLine("//Testing Age Validation");
Console.WriteLine();
try
{
    person1.Age = -5;
}
catch (Exception ex)
{
    Console.WriteLine("An error occurred.");
    Console.WriteLine(ex.Message);
}




Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Task 2: Bank Account");
Console.WriteLine();




// Class Bank Account


BankAccount account = new BankAccount("Odunayo", 2500);

account.Deposit(700);
account.Deposit(-50); // This should fail because it is less than 0

bool successful1 = account.Withdraw(1500);
bool successful2 = account.Withdraw(3000); // This should fail because it is more than the balance

Console.WriteLine("Withdraw 1500: " + successful1);
Console.WriteLine("Withdraw 3000: " + successful2);

account.PrintStatement();


Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Task 3: Animal Hierarchy");
Console.WriteLine();

// Class Animal Hierarchy


Animal[] animals = new Animal[]
{
    new Dog("Rex"),
    new Cat("Whiskers"),
    new Cow("Tweety"),
    new Dog("Buddy"),
};

for (int i = 0; i < animals.Length; i++)
{
    Console.WriteLine($"{i + 1}. {animals[i].Name}");
    animals[i].Speak();
}




// Class Shape Calculator

Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Task 4: Shape Calculator");
Console.WriteLine();

Circle circle = new Circle(9.0, "red");
Rectangle rectangle = new Rectangle(7.0, 8.0, "blue");

circle.Describe();
rectangle.Describe();


// Class Interface In Practice

Console.WriteLine();
Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Task 5: Interface In Practice");
Console.WriteLine();



static void MoveAnything(IMovable thing, int x, int y)
{
    thing.Move(x, y);
}

static void Main(string[] args)
{
    Player player = new Player(10);

    MoveAnything(player, 10, 25);
}



Console.WriteLine("Challenge Task: Hospital Management System");

// Mixed array of base-type HospitalStaff.
HospitalStaff[] staff = new HospitalStaff[]
{
                new Doctor("Amaka Obi",    "D-001", 850_000, "Cardiology"),
                new Doctor("Emeka Nwosu",  "D-002", 790_000, "Paediatrics"),
                new Nurse ("Blessing Ada", "N-001", 320_000, 4),
                new Nurse ("Chidi Eze",    "N-002", 310_000, 7),
                new Pharmacist("Tunde Bello", "P-001", 450_000)
};

// Polymorphic loop — each ClockIn() calls the correct
// PerformDuty() override without any type-checking.
foreach (HospitalStaff member in staff)
{
    member.ClockIn();
}

Console.WriteLine("\n--- Diagnostic Round ---\n");

// Interface-based loop — only process staff that can diagnose.
foreach (HospitalStaff member in staff)
{
    if (member is IDiagnosable diagnosable)
    {
        diagnosable.Diagnose("Mr. Hassan", "hypertension");
    }
}

        