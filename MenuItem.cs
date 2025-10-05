using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class MenuItem
    {
        public string Name { get; }
        public decimal Price { get; }

        public MenuItem(string name, decimal price)
        {
            Name = name;
            Price = price;
        }
    }
}
