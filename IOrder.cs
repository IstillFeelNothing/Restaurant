using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public interface IOrder
    {
        public void AddItem(MenuItem item);
        public decimal GetTotal();
    }
}
