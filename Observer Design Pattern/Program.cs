using System.Security.Cryptography.X509Certificates;

namespace Observer_Design_Pattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order();
            SMSNotifier smsNotifier = new SMSNotifier();
            EmailNotifier emailNotifier = new EmailNotifier();
            order.OrderStatusChanged += smsNotifier.notify;
            order.OrderStatusChanged += emailNotifier.notify;

            order.UpdateOrderStatus("1234", "Shipped");

        }
    }
}
