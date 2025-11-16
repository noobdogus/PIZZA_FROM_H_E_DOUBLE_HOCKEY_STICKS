//item categorization file

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Item
    {
        public string Name { get; }
        public string Description { get; }
        public bool IsDeliverable { get; }
        public bool IsConsumable { get; }

        //defines item characteristics from method
        public Item(string name, string desc, bool deliver, bool consume)
        {
            Name = name;
            Description = desc;
            IsDeliverable = deliver;
            IsConsumable = consume;
        }

        public void Examine()
        {
            TW.WriteLine($"Item: {Name}\nDescription: {Description}\nDeliverable: {IsDeliverable}\nConsumable: {IsConsumable}");
        }
    }
}
