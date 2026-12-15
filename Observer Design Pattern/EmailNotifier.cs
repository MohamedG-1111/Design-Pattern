using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design_Pattern
{
    public class EmailNotifier : INotify
    {
        public void notify(object sender, OrderEventArgs e)
        {
            Console.WriteLine($"from class EmailNotifier: Sending email for order {e.OrderId}: {e.OrderStatus} \n");
        }
    }
}
