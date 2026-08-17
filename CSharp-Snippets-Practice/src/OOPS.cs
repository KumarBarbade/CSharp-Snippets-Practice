using System;
using System.Collections.Generic;

namespace OOPSConcepts
{
    // ==========================================
    // 1. ABSTRACTION
    // ==========================================
    // Abstract class hides internal complexity and specifies essential features/contracts.
    public abstract class BankAccount
    {
        // Encapsulated backing field
        private string _accountNumber;
        private decimal _balance;

        // Public properties providing controlled access (Encapsulation)
        public string AccountNumber 
        { 
            get => _accountNumber; 
            private set => _accountNumber = value; 
        }

        public decimal Balance 
        { 
            get => _balance; 
            protected set => _balance = value; 
        }

        public string AccountHolder { get; set; }

        protected BankAccount(string accountNumber, string accountHolder, decimal initialBalance)
        {
            _accountNumber = accountNumber;
            AccountHolder = accountHolder;
            _balance = initialBalance;
        }

        // Abstract method - subclasses MUST provide implementation details
        public abstract void Deposit(decimal amount);

        // Abstract method for withdrawal
        public abstract bool Withdraw(decimal amount);

        // Virtual method - default implementation that can be overridden (Polymorphism)
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"[Account: {AccountNumber}] Holder: {AccountHolder}, Balance: ${Balance:F2}");
        }
    }

    // ==========================================
    // 2. INHERITANCE
    // ==========================================
    // SavingsAccount inherits state and behavior from BankAccount
    public class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; } // e.g., 0.05 for 5%

        public SavingsAccount(string accountNumber, string accountHolder, decimal initialBalance, decimal interestRate)
            : base(accountNumber, accountHolder, initialBalance)
        {
            InterestRate = interestRate;
        }

        // Implementing mandatory abstract method
        public override void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Deposited ${amount:F2} to Savings Account {AccountNumber}. New Balance: ${Balance:F2}");
        }

        // Implementing mandatory abstract method
        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return false;
            }

            if (amount > Balance)
            {
                Console.WriteLine($"Insufficient funds in Savings Account {AccountNumber}.");
                return false;
            }

            Balance -= amount;
            Console.WriteLine($"Withdrew ${amount:F2} from Savings Account {AccountNumber}. New Balance: ${Balance:F2}");
            return true;
        }

        public void ApplyInterest()
        {
            decimal interest = Balance * InterestRate;
            Balance += interest;
            Console.WriteLine($"Applied ${interest:F2} interest to Savings Account {AccountNumber}. New Balance: ${Balance:F2}");
        }

        // Overriding virtual method (Polymorphism)
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Type: Savings Account | Interest Rate: {InterestRate * 100}%");
        }
    }

    // CheckingAccount inherits from BankAccount (Inheritance)
    public class CheckingAccount : BankAccount
    {
        // Encapsulated private field for overdraft limit
        private decimal _overdraftLimit;

        public decimal OverdraftLimit
        {
            get => _overdraftLimit;
            set => _overdraftLimit = value >= 0 ? value : 0;
        }

        public CheckingAccount(string accountNumber, string accountHolder, decimal initialBalance, decimal overdraftLimit)
            : base(accountNumber, accountHolder, initialBalance)
        {
            OverdraftLimit = overdraftLimit;
        }

        public override void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Deposit amount must be positive.");
                return;
            }

            Balance += amount;
            Console.WriteLine($"Deposited ${amount:F2} to Checking Account {AccountNumber}. New Balance: ${Balance:F2}");
        }

        // Custom withdrawal logic utilizing Overdraft limit
        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
                return false;
            }

            if (amount > Balance + OverdraftLimit)
            {
                Console.WriteLine($"Withdrawal exceeds overdraft limit for Checking Account {AccountNumber}.");
                return false;
            }

            Balance -= amount;
            Console.WriteLine($"Withdrew ${amount:F2} from Checking Account {AccountNumber}. New Balance: ${Balance:F2}");
            return true;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"  Type: Checking Account | Overdraft Limit: ${OverdraftLimit:F2}");
        }
    }

    // ==========================================
    // DEMONSTRATION PROGRAM
    // ==========================================
    public class OopsDemo
    {
        public static void Run()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("     4 PILLARS OF OOP DEMO              ");
            Console.WriteLine("========================================");

            // 1 & 2. Abstraction & Inheritance: Creating derived objects
            SavingsAccount savings = new SavingsAccount("SA-1001", "Alice", 1000.00m, 0.05m);
            CheckingAccount checking = new CheckingAccount("CA-2002", "Bob", 500.00m, 200.00m);

            // 3. Encapsulation: Accessing methods and properties controlled by class boundaries
            savings.Deposit(200.00m);
            savings.ApplyInterest();
            checking.Withdraw(600.00m); // Uses overdraft

            Console.WriteLine("\n--- POLYMORPHISM IN ACTION ---");
            // 4. Polymorphism: Treating different derived objects uniformly via abstract base class reference
            List<BankAccount> accounts = new List<BankAccount> { savings, checking };

            foreach (BankAccount account in accounts)
            {
                // Dynamic dispatch calls the appropriate overridden DisplayInfo() at runtime
                account.DisplayInfo();
                Console.WriteLine();
            }
        }
    }
}
