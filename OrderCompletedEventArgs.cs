using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class OrderCompletedEventArgs : EventArgs
    {
        public Order Order { get; }

        public OrderCompletedEventArgs(Order order)
        {
            Order = order;
        }
    }
}
