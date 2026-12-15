using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Observer_Design_Pattern
{
    public class Order
    {
        public event EventHandler<OrderEventArgs> ?OrderStatusChanged;

        public void UpdateOrderStatus(string orderId, string orderStatus)
        {
            Console.WriteLine($"from class Order: Order status updated for order {orderId} \n");
            OrderStatusChanged?.Invoke(this, new OrderEventArgs(orderId, orderStatus));
        }
    }
     public class OrderEventArgs : EventArgs
    {
        public string OrderId { get; set; }
        public string OrderStatus { get; set; }

        public OrderEventArgs(string orderId, string orderStatus)
        {
            OrderId = orderId;
            OrderStatus = orderStatus;
        }
    }

}
