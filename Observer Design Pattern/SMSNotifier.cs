using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design_Pattern
{
    public class SMSNotifier : INotify
    {
        public void notify(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"from class SMSNotifier: Sending SMS for order {e.OrderId}: {e.OrderStatus} \n");
        }
    }
}
