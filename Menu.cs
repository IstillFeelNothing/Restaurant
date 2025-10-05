using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaraunt
{
    public class Menu : IMenu
    {
        private List<MenuItem> _items = new List<MenuItem>();

        public void AddItem(MenuItem item)
        {
            _items.Add(item);
        }

        public IEnumerable<MenuItem> GetAllItems()
        {
            return _items;
        }

        public MenuItem GetItemByName(string name)
        {
            return _items.Find(i => i.Name == name);
        }
    }
}
