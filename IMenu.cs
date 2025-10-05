using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public interface IMenu
    {
        void AddItem(MenuItem item);
        IEnumerable<MenuItem> GetAllItems();
        MenuItem GetItemByName(string name);
    }
}
