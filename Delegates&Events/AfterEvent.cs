using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegates
{
    public static class PaymentV2
    {
        public static event Action PaymentDone;
        public static void Pay()
        {
            Console.WriteLine("Payment done");
            PaymentDone?.Invoke();
        }
    }
    public static class SendEmailV2
    {
        public static void Send()
        {
            Console.WriteLine("Email sent");
        }
    }

    public static class StockV2
    {
        public static void UpdateStock()
        {
            Console.WriteLine("Stock updated");
        }
    }




}
