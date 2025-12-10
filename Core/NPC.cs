//NPC behavior file

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class NPC
    {
        private static readonly Random rng = new Random();

        public string Name { get; set; }

        //all potential NPC lines
        public string[] Lines { get; set; }

        public NPC(string name, string[] lines)
        {
            Name = name;
            Lines = lines ?? Array.Empty<string>();
        }

        //ensures one random NPC line is returned
        public string GetRandomLine()
        {
            if (Lines == null || Lines.Length == 0)
            {
                return "...(they stare at you in silence)";
            }

            int index = rng.Next(Lines.Length);
            return Lines[index];
        }

        //NPC has 50% chance to heal the player for 5–15 HP (more for balance)
        public int TryHealPlayer()
        {
            bool willHeal = rng.NextDouble() < 0.50;

            if (!willHeal)
                return 0;

            return rng.Next(5, 15); //range
        }

        //method for calling npc.Talk() directly (located in dungeon cs)
        public void Talk()
        {
            TW.WriteLine($"{Name} says: \"{GetRandomLine()}\"");
        }
    }
}
