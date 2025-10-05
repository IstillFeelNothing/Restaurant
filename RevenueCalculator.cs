using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class RevenueCalculator
    {
        private List<Order> _orders = new List<Order>();

        public void AddOrder(Order order)
        {
            _orders.Add(order);
        }

        public decimal CalculateTotalRevenue()
        {
            return _orders.Sum(o => o.GetTotal());
        }
    }
}
