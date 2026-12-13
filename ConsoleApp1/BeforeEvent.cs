using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/*
 The problem with this code:
1. Tight Coupling: Payment is directly dependent on SendEmail and Stock.
2. If we add a new service, such as SMS, we have to modify the Payment class.
3. Payment is responsible for more than just payment processing.
4. It's difficult to add or remove functionality without changing the Payment class.

Solution:
Use Events to achieve Loose Coupling.

Payment only announces that the payment is completed,
and any interested service can subscribe to the event and execute 
its own logic.
 */

namespace Delegates
{
    public static class Payment
    {
        public static void Pay()
        {
            Console.WriteLine("Payment done");
            SendEmail.Send();
            Stock.UpdateStock();
        }
    }
    public static class SendEmail
    {
        public static void Send()
        {
            Console.WriteLine("Email sent");
        }
    }

    public static class Stock
    {
        public static void UpdateStock()
        {
            Console.WriteLine("Stock updated");
        }
    }
}
