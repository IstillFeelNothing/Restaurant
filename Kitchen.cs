using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class Kitchen
    {
        private readonly IOrderProcessor _processor;

        public Kitchen(IOrderProcessor processor) 
        {
            _processor = processor;
        }

        public void SendOrder(Order order)
        {
            _processor.ProcessOrder(order);
        }
    }
}
