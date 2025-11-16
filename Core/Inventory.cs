//inventory file

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;
using System.Collections.Generic;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Inventory
    {
        private List<Item> items = new List<Item>();

        public void Add(Item item) => items.Add(item);

        public bool Deliver(string name)
        {
            Item item = Find(name);
            if (item != null && item.IsDeliverable)
            {
                items.Remove(item);
                return true;
            }
            return false;
        }

        public Item Find(string name)
        {
            return items.Find(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public void ListItems()
        {
            TW.WriteLine("\nInventory:");
            if (items.Count == 0) { TW.WriteLine(" - (empty)"); return; }

            foreach (Item item in items)
                TW.WriteLine($" - {item.Name}");
        }

        public bool IsEmpty() => items.Count == 0;
    }
}
