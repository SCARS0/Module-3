using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1;

namespace ConsoleApp1
{
    public class OrderItem 
    {
        public string Name { get; }
        public double Price { get; }
        public int Quantity { get; }

        public OrderItem(string name, double price, int quantity)
        {
            Name = name;
            Quantity=quantity;
            Price = price;
        }

        public double GetTotalPrice()
        {
            return Quantity * Price;
        }
    }

    public interface IPayment
    {
        void ProcessPayment(double amount);
    }

    public class CreditCardPayment : IPayment 
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Paid{amount} using Credit Card");
        }
    }

    public class PayPalPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Paid {amount} using PayPal");
        }
    }

    public class BankTransferPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Paid{amount} using Bank Transfer");
        }
    }

    public interface IDelivery
    {
        void Delivery(Order order);
    }

    public class CourierDelivery : IDelivery
    {
        public void Delivery(Order order)
        {
            Console.WriteLine($"Order delivered by courier");
        }
    }

    public class PostCourier : IDelivery
    {
        public void Delivery(Order order)
        {
            Console.WriteLine($"Order delivered by post");
        }
    }

    public class PickUpPointDelivery : IDelivery
    {
        public void Delivery(Order order)
        {
            Console.WriteLine($"Order delivered to pick up point");
        }
    }

    public interface INotification
    {
        void SendNotification(string message);
    }

    public class EmailNotification:INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"Email sent:{message}");
        }
    }

    public class SmsNotification:INotification
    {
        public void SendNotification(string message)
        {
            Console.WriteLine($"SMS sent:{message}");
        }
    }

    public interface IDiscountRule
    {
        double Apply(double totalAmount);
    }

    public class PercentageDiscount : IDiscountRule
    {
        private readonly double percent;

        public PercentageDiscount(double percent)
        {
            this.percent = percent;
        }

        public double Apply(double totalAmount)
        {
            return totalAmount * (1 - percent / 100);
        }
    }

    public class FixedDiscount : IDiscountRule
    {
        private readonly double amount;

        public FixedDiscount(double amount)
        {
            this.amount = amount;
        }

        public double Apply(double totalAmount)
        {
            return totalAmount - amount;
        }
    }

    public class DiscountCalculator
    {
        private readonly List<IDiscountRule> discounts = new List<IDiscountRule>();

        public void AddDiscount(IDiscountRule discount)
        {
            discounts.Add(discount);
        }

        public double ApplyDiscounts(double total)
        {
            foreach (var discount in discounts)
            {
                total = discount.Apply(total);
            }
            return total;
        }
    }

    public enum OrderStatus
    {
        Created,
        Paid,
        Shipped,
        Delivered
    }

    public class Order
    {
        private readonly List<OrderItem> items = new();
        private readonly DiscountCalculator discountCalculator;
        private readonly INotification notification;

        public OrderStatus Status { get; private set; } = OrderStatus.Created;
        public IPayment Payment { get; set; }
        public IDelivery Delivery { get; set; }

        public Order(DiscountCalculator discountCalculator, INotification notification)
        {
            this.discountCalculator = discountCalculator;
            this.notification = notification;
        }

        public void AddItem(OrderItem item)
        {
            items.Add(item);
        }

        public double CalculateTotal()
        {
            double total = items.Sum(i => i.GetTotalPrice());
            return discountCalculator.ApplyDiscounts(total);
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            notification.SendNotification($"Order status changed to: {Status}");
        }
    }

    class Program
    {
        static void Main()
        {
            var discountCalculator = new DiscountCalculator();
            discountCalculator.AddDiscount(new PercentageDiscount(10));

            INotification notification = new EmailNotification();

            var order = new Order(discountCalculator, notification);

            order.AddItem(new OrderItem("Laptop", 1000, 1));

            order.ChangeStatus(OrderStatus.Paid);
            order.ChangeStatus(OrderStatus.Shipped);
            order.ChangeStatus(OrderStatus.Delivered);
        }
    }

}
