using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class Order : IOrder
    {
        public Client Client { get; }
        public List<MenuItem> Items { get; }

        public Order(Client client)
        {
            Client = client;
            Items = new List<MenuItem>();
        }

        public void AddItem(MenuItem item)
        {
            Items.Add(item);
        }

        public decimal GetTotal()
        {
            return Items.Sum(i => i.Price);
        }
    }
}
