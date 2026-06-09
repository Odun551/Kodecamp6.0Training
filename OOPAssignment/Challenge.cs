

//Challenge Task – Hospital Management System

namespace OOPAssignment;


    // ── Interface ──────────────────────────────────────────────
    // Only roles that can formally diagnose a patient implement this.
    public interface IDiagnosable
    {
        void Diagnose(string patientName, string condition);
    }

    // ── Abstract Base Class ────────────────────────────────────
    public abstract class HospitalStaff
    {
        // Private backing fields — validated through properties.
        private string _employeeId = string.Empty;
        private double _salary;

        public string Name { get; private set; }

        public string EmployeeId
        {
            get => _employeeId;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Employee ID cannot be empty.");
                _employeeId = value;
            }
        }

        public double Salary
        {
            get => _salary;
            protected set
            {
                if (value < 0)
                    throw new ArgumentException("Salary cannot be negative.");
                _salary = value;
            }
        }

        protected HospitalStaff(string name, string employeeId, double salary)
        {
            Name = name;
            EmployeeId = employeeId;
            Salary = salary;
        }

        // Abstract — each role defines its own core duty.
        public abstract void PerformDuty();

        // Concrete — shared by all staff; calls PerformDuty() polymorphically.
        public void ClockIn()
        {
            Console.WriteLine($"[{EmployeeId}] {Name} clocked in.");
            PerformDuty();
        }
    }

    // ── Concrete Class 1: Doctor ───────────────────────────────
    public class Doctor : HospitalStaff, IDiagnosable
    {
        public string Specialisation { get; private set; }

        public Doctor(string name, string employeeId, double salary, string specialisation)
            : base(name, employeeId, salary)
        {
            Specialisation = specialisation;
        }

        public override void PerformDuty()
        {
            Console.WriteLine($"  Dr. {Name} ({Specialisation}) is conducting ward rounds.");
        }

        // IDiagnosable implementation
        public void Diagnose(string patientName, string condition)
        {
            Console.WriteLine($"  Dr. {Name} diagnoses {patientName} with: {condition}.");
        }
    }

    // ── Concrete Class 2: Nurse ────────────────────────────────
    public class Nurse : HospitalStaff
    {
        private int _ward;

        public Nurse(string name, string employeeId, double salary, int ward)
            : base(name, employeeId, salary)
        {
            _ward = ward;
        }

        public override void PerformDuty()
        {
            Console.WriteLine($"  Nurse {Name} is administering medication on Ward {_ward}.");
        }
    }

// ── Concrete Class 3: Pharmacist ───────────────────────────
// A Pharmacist can also carry out basic clinical screening,
// so they implement IDiagnosable as well.
public class Pharmacist : HospitalStaff, IDiagnosable
{
    public Pharmacist(string name, string employeeId, double salary)
        : base(name, employeeId, salary) { }

    public override void PerformDuty()
    {
        Console.WriteLine($"  Pharmacist {Name} is dispensing prescriptions.");
    }

    public void Diagnose(string patientName, string condition)
    {
        Console.WriteLine($"  Pharmacist {Name} flags {patientName} for {condition} — referred to doctor.");
    } }
    
