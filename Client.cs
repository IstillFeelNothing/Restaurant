using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class Client
    {
        public string Name { get; }
        public Client(string name) 
        {
            Name = name;
        }

        public Order CreateOrder()
        {
            return new Order(this);
        }
    }
}
