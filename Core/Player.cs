//stores player data

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Player
    {
        public string Name { get; }
        public int Health { get; set; }
        public Inventory Inventory { get; }
        public int X { get; set; }
        public int Y { get; set; }
        public int DeliveredItems { get; set; }

        //Constructor with 4 arguments to match the Game.cs

        public Player(string name, int health, int startX, int startY)
        {
            Name = name;
            Health = health;
            Inventory = new Inventory();
            X = startX;
            Y = startY;
            DeliveredItems = 0;
        }

        public void PickupItems(Room room)
        {
            if (room.Items.Count == 0)
            {
                TW.WriteLine("There is nothing to pick up here..");
                return;
            }

            Item item = room.Items[0];
            room.Items.Remove(item);
            Inventory.Add(item);

            TW.WriteLine($"You picked up: {item.Name}");
        }
    }
}
