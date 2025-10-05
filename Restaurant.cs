using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    internal class Restaurant : IRestaurant
    {
        public Menu Menu { get; } = new Menu();
        private Kitchen _kitchen;
        private RevenueCalculator _revenueCalculator = new RevenueCalculator();

        public Restaurant(Chef chef)
        {
            _kitchen = new Kitchen(chef);
            chef.OrderCompleted += OnOrderCompleted;
        }

        private void OnOrderCompleted(object sender, OrderCompletedEventArgs e)
        {
            _revenueCalculator.AddOrder(e.Order);
        }

        public void TakeOrder(Order order)
        {
            _kitchen.SendOrder(order);
        }

        public decimal ShowRevenue()
        {
            return _revenueCalculator.CalculateTotalRevenue();
        }
    }
}
