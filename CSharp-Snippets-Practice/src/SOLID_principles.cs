using System;

namespace CSharp_Snippets_Practice.Demos
{
    public class SolidPrinciplesDemo
    {
        public static void Run()
        {
            Console.WriteLine("========================================");
            Console.WriteLine("        SOLID PRINCIPLES DEMO           ");
            Console.WriteLine("========================================");

            // 1. Single Responsibility Principle (SRP)
            Console.WriteLine("1. SRP Example:");
            Employee emp = new Employee { Name = "John Doe" };
            new EmployeeRepository().Save(emp);
            new EmailService().SendEmail(emp);
            new ReportService().Generate(emp);

            // 2. Open/Closed Principle (OCP)
            Console.WriteLine("\n2. OCP Example:");
            IPayment payment = new CreditCardPayment();
            payment.Process();

            // 3. Liskov Substitution Principle (LSP)
            Console.WriteLine("\n3. LSP Example:");
            IFlyingBird sparrow = new Sparrow();
            sparrow.Fly();

            // 4. Interface Segregation Principle (ISP)
            Console.WriteLine("\n4. ISP Example:");
            Human human = new Human();
            human.Work();
            human.Eat();

            // 5. Dependency Inversion Principle (DIP)
            Console.WriteLine("\n5. DIP Example:");
            IEmployeeRepository repo = new SqlRepository();
            EmployeeService empService = new EmployeeService(repo);
            empService.SaveEmployee();
        }
    }

    // -------------------------------------------------------------
    // 1. Single Responsibility Principle (SRP)
    // -------------------------------------------------------------
    public class Employee
    {
        public string? Name { get; set; }
    }

    public class EmployeeRepository
    {
        public void Save(Employee employee) => Console.WriteLine($"Saving employee {employee.Name} to database.");
    }

    public class EmailService
    {
        public void SendEmail(Employee employee) => Console.WriteLine($"Sending welcome email to {employee.Name}.");
    }

    public class ReportService
    {
        public void Generate(Employee employee) => Console.WriteLine($"Generating performance report for {employee.Name}.");
    }

    // -------------------------------------------------------------
    // 2. Open/Closed Principle (OCP)
    // -------------------------------------------------------------
    public interface IPayment
    {
        void Process();
    }

    public class CreditCardPayment : IPayment
    {
        public void Process() => Console.WriteLine("Processing Credit Card Payment...");
    }

    public class UpiPayment : IPayment
    {
        public void Process() => Console.WriteLine("Processing UPI Payment...");
    }

    // -------------------------------------------------------------
    // 3. Liskov Substitution Principle (LSP)
    // -------------------------------------------------------------
    public abstract class Bird { }

    public interface IFlyingBird
    {
        void Fly();
    }

    public class Sparrow : Bird, IFlyingBird
    {
        public void Fly() => Console.WriteLine("Sparrow flying high!");
    }

    public class Penguin : Bird { }

    // -------------------------------------------------------------
    // 4. Interface Segregation Principle (ISP)
    // -------------------------------------------------------------
    public interface IWork
    {
        void Work();
    }

    public interface IEat
    {
        void Eat();
    }

    public class Human : IWork, IEat
    {
        public void Work() => Console.WriteLine("Human working...");
        public void Eat() => Console.WriteLine("Human eating lunch...");
    }

    public class Robot : IWork
    {
        public void Work() => Console.WriteLine("Robot working 24/7...");
    }

    // -------------------------------------------------------------
    // 5. Dependency Inversion Principle (DIP)
    // -------------------------------------------------------------
    public interface IEmployeeRepository
    {
        void Save();
    }

    public class SqlRepository : IEmployeeRepository
    {
        public void Save() => Console.WriteLine("Saved via SQL Repository.");
    }

    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;

        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public void SaveEmployee()
        {
            _repository.Save();
        }
    }
}
