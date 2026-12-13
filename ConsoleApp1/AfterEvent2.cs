using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// Event allows PaymentV3 to notify multiple methods when payment is completed.
// SendEmailV3 and StockV3 subscribe to PaymentDone and receive the same message.
// This reduces tight coupling because PaymentV3 doesn't directly depend on these services.
namespace Delegates
{
    public static class PaymentV3
    {
        public static event Action<string> PaymentDone;
        public static void Pay()
        {
            PaymentDone?.Invoke("Payment completed successfully");
        }
    }
    public static class SendEmailV3
    {
        public static void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }

    public static class StockV3
    {
        public static void UpdateStock(string message)
        {
            Console.WriteLine($"Stock updated: {message}");
        }
    }
}
