using System.Diagnostics;


//Single-Responsibility Principle

public class Order
{
    public string ProductName { get; set; }

    public int Quantity { get; set; }

    public double Price { get; set; }

}

public class CalculateOrder
{
    public double CalculateTotalPrice(Order order)
    {
        //
        return Quantity * Price * 0.9;
    }
}

public class ProcessPayment
{
    public void ProcessPayment(string paymentDetails)

    {
        // Логика обработки платежа

        Console.WriteLine("Payment processed using: " + paymentDetails);

    }
}

public class SendEmail
{
    public void SendConfirmationEmail(string email)
    {

        {

            // Логика отправки уведомления

            Console.WriteLine("Confirmation email sent to: " + email);

        }
    }
}



//Open-Closed Principle

public class Employee
{
    public string Name { get; set; }

    public double BaseSalary { get; set; }

    public string EmployeeType { get; set; } // "Permanent", "Contract", "Intern"
}

public interface IEmployee
{

    double CalculateSalary(Employee employee);
}

public class Permanent : IEmployee
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.2;
    }
}

public class Contract : IEmployee
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 1.1;
    }
}

public class Intern : IEmployee
{
    public double CalculateSalary(Employee employee)
    {
        return employee.BaseSalary * 0.8;
    }
}


//Interface Segregation Principle

public interface IPrint
{
    void Print(string content);
}
public interface IScan

{
    void Scan(string content);

}

public interface IFax
{
    void Fax(string content);
}


public class AllInOnePrinter : IFax,IScan,IPrint

{
    public void Print(string content)

    {
        Console.WriteLine("Printing: " + content);

    }
    public void Scan(string content)

    {

        Console.WriteLine("Scanning: " + content);

    }
    public void Fax(string content)

    {

        Console.WriteLine("Faxing: " + content);

    }

}


public class BasicPrinter : IPrint

{

    public void Print(string content)

    {

        Console.WriteLine("Printing: " + content);

    }

}



//Dependency-Inversion Principle

public interface INotification
{
    void Send(string message);
}
public class EmailSender : INotification

{
    public void Send(string message)

    {
        Console.WriteLine("Email sent: " + message);

    }

}
public class SmsSender : INotification

{
    public void Send(string message)

    {
        Console.WriteLine("SMS sent: " + message);

    }
}
public class NotificationService

{
    INotification notification;
    public NotificationService(INotification notification)
    {
        this.notification = notification;
    }
    public void SendNotification(string message)

    {
        notification.Send(message);

    }
}
