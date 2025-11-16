//creates unique room data
using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;
using System.Collections.Generic;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Room
    {
        public int X { get; }
        public int Y { get; }

        public string Description { get; set; } = "A disgusting, sewer chamber with cretins afoot..";

        public List<Item> Items { get; }
        public List<Enemy> Enemies { get; }
        public List<NPC> NPCs { get; }

        public bool HasTrap { get; set; } = false;
        public bool TrapTriggered { get; set; } = false;

        public bool Visited { get; set; } = false;

        public Room(int x, int y)
        {
            X = x;
            Y = y;

            Items = new List<Item>();
            Enemies = new List<Enemy>();
            NPCs = new List<NPC>();
        }
    }
}
