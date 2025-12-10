//enemy class file

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;


namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Enemy
    {
        public string Name { get; }
        public int HP { get; set; }
        public int Damage { get; }
        public int LootDropChance { get; }

        private Random rand = new Random();

        public Enemy(string name)
        {
            Name = name;
            string lower = name.ToLower();

            //adds characteristics to enemy based on type
            if (lower == "goblin")
            {
                HP = 12;
                Damage = 4;
                LootDropChance = 50;
            }
            else if (lower == "boss")
            {
                HP = 30;
                Damage = 6;
                LootDropChance = 0;   // no random junk drop
            }
            else
            {
                // Imp (default)
                HP = 8;
                Damage = 3;
                LootDropChance = 30;
            }
        }


        public bool IsDead => HP <= 0;

        public bool DropsLoot()
        {
            return rand.Next(100) < LootDropChance;
        }
    }
}
