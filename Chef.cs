using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class Chef : IOrderProcessor, IPayable
    {
        public string Name { get; }
        public decimal SalaryPerOrder { get; }
        private int _completedOrders = 0;

        public event EventHandler<OrderCompletedEventArgs> OrderCompleted;

        public Chef(string name, decimal salaryPerOrder)
        {
            Name = name;
            SalaryPerOrder = salaryPerOrder;
        }

        void IOrderProcessor.ProcessOrder(Order order)
        {
            _completedOrders++;

            OrderCompleted?.Invoke(this, new OrderCompletedEventArgs(order));
        }

        public decimal CalculateSalary()
        {
            return _completedOrders * SalaryPerOrder;
        }
    }
}
