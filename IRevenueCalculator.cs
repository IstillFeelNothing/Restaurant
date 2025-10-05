using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public interface IRevenueCalculator
    {
        public void AddOrder(Order order);
        public decimal CalculateTotalRevenue();
    }
}
