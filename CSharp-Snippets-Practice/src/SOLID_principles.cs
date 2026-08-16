

//1. Single Responsibility Principle (SRP)

// Bad Examples 
public class Employee
{
    public void SaveToDatabase() { }

    public void SendEmail() { }

    public void GenerateReport() { }
}

// Good Example 
public class Employee
{
    public string Name { get; set; }
}

public class EmployeeRepository
{
    public void Save(Employee employee) { }
}

public class EmailService
{
    public void SendEmail(Employee employee) { }
}

public class ReportService
{
    public void Generate(Employee employee) { }
}


//2. Open/Closed Principle (OCP)

// Bad Example
public class PaymentService
{
    public void Process(string type)
    {
        if(type == "CreditCard")
        {
        }
        else if(type == "UPI")
        {
        }
    }
}

// Good Example
public interface IPayment
{
    void Process();
}

public class CreditCardPayment : IPayment
{
    public void Process()
    {
        Console.WriteLine("Credit Card");
    }
}

public class UpiPayment : IPayment
{
    public void Process()
    {
        Console.WriteLine("UPI");
    }
}


// 3. Liskov Substitution Principle (LSP)

// Bad Example
public class Bird
{
    public virtual void Fly() { }
}

public class Penguin : Bird
{
    public override void Fly()
    {
        throw new NotImplementedException();
    }
}

// Good Example
public abstract class Bird
{
}

public interface IFlyingBird
{
    void Fly();
}

public class Sparrow : Bird, IFlyingBird
{
    public void Fly() { }
}

public class Penguin : Bird
{
}

//4. Interface Segregation Principle (ISP)

// Bad Example
public interface IWorker
{
    void Work();
    void Eat();
}
public class Robot : IWorker
{
    public void Work() { }

    public void Eat()
    {
        throw new NotImplementedException();
    }
}

// Good Example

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
    public void Work() { }

    public void Eat() { }
}

public class Robot : IWork
{
    public void Work() { }
}


//5. Dependency Inversion Principle (DIP)

//Bad Example
public class EmployeeService
{
    private SqlRepository repository = new SqlRepository();
}

// Good Example 
public interface IEmployeeRepository
{
    void Save();
}

public class SqlRepository : IEmployeeRepository
{
    public void Save() { }
}
public class EmployeeService
{
    private readonly IEmployeeRepository _repository;

    public EmployeeService(IEmployeeRepository repository)
    {
        _repository = repository;
    }
}


/* S → Single Responsibility
   One class = One job

O → Open/Closed
   Extend, don't modify

L → Liskov Substitution
   Child should behave like Parent

I → Interface Segregation
   Small focused interfaces

D → Dependency Inversion
   Depend on interfaces, not implementations */

