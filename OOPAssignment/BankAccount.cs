


// A class called "Bank Account" with the properties, methods and constructors.

namespace OOPAssignment
{
    public class BankAccount

    //Properties
    {
        private double _balance;
        public double Balance
        {
            get { return _balance; }
        }
        public string Owner { get; private set; }
    

    //Constructor
        public BankAccount(string owner, double openingBalance)
        {
            Owner = owner;
            _balance = openingBalance;
        }


        //  Deposit Methods
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit failed: amount must be greater than 0.");
                return;
            }

            _balance += amount;
        }

        //  Withdrawal  Methods

         
           public bool Withdraw(double amount)
        {
            if (amount <= 0)
            {
                return false;
            }

            if (amount > _balance)
            {
                return false;
            }

            _balance -= amount;
            return true;
        }

        public void PrintStatement()
        {
            Console.WriteLine($"Account Owner: {Owner}");
            Console.WriteLine($"Current Balance: {_balance}");
        }
    }
    }