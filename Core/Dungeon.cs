//file for generating environment

using System;
using System.Collections.Generic;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Dungeon
    {
        public Room[,] Grid { get; }
        public int RequiredDeliveries { get; private set; } = 2;

        private readonly Random rand = new Random();
        private bool hasBoss = false;

        public int Width  => Grid.GetLength(0);
        public int Height => Grid.GetLength(1);

        //builds the dungeon grid
        public Dungeon(int width, int height)
        {
            Grid = new Room[width, height];

            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    Grid[x, y] = new Room(x, y);
        }

        public Room GetCurrentRoom(Player player)
        {
            return Grid[player.X, player.Y];
        }

        // ----------------- STAGE SETUPS -----------------

        // Stage 1: your original 3x3 layout
        public void SetupStage1()
        {
            RequiredDeliveries = 2;
            hasBoss = false;

            // items (win-condition)
            Grid[0, 2].Items.Add(new Item("Pizza", "A piping hot, delicious hellfire pizza.", true, false));
            Grid[1, 1].Items.Add(new Item("Soda", "A refreshing Demon-Cola.", true, false));

            // enemies
            Grid[0, 1].Enemies.Add(new Enemy("Imp"));
            Grid[2, 0].Enemies.Add(new Enemy("Imp"));
            Grid[1, 2].Enemies.Add(new Enemy("Goblin"));

            // NPCs
            Grid[2, 2].NPCs.Add(new NPC("Soul Collector", new string[]
            {
                "Bring me what the masses of the underworld desire...",
                "The way out lies in what you deliver, boy.",
                "Fetch me their SOULS!",
                "Cretins may distrub, but pizzas will get delivered.."
            }));

            Grid[1, 0].NPCs.Add(new NPC("Skeleton Clerk", new string[]
            {
                "Welcome to the Underworld Postal Service.",
                "Try not to get stabbed out there, lotta cretins..",
                "Your delivery route looks rough today eh."
            }));

            // traps
            foreach (Room r in Grid)
            {
                if (rand.NextDouble() < 0.25)
                {
                    r.HasTrap = true;
                    r.TrapTriggered = false;
                }
            }

            // ensure spawn safe
            Grid[0, 0].HasTrap = false;
            Grid[0, 0].TrapTriggered = false;
        }

        // Stage 2: 5x5 – more deliveries + random enemies
        public void SetupStage2()
        {
            RequiredDeliveries = 3;
            hasBoss = false;

            int w = Width;
            int h = Height;

            // traps (slightly more dangerous)
            foreach (Room r in Grid)
            {
                if (r.X == 0 && r.Y == 0) continue; // leave spawn safe

                if (rand.NextDouble() < 0.25)
                {
                    r.HasTrap = true;
                    r.TrapTriggered = false;
                }
            }

            // random enemies
            foreach (Room r in Grid)
            {
                if (r.X == 0 && r.Y == 0) continue; // no enemies at spawn

                // 30% chance for an Imp
                if (rand.NextDouble() < 0.30)
                    r.Enemies.Add(new Enemy("Imp"));

                // 15% chance for a Goblin
                if (rand.NextDouble() < 0.15)
                    r.Enemies.Add(new Enemy("Goblin"));
            }

            // required delivery items (make the player explore)
            Grid[0, h - 1].Items.Add(new Item("Pizza", "An order destined for the lower sewer levels.", true, false));
            Grid[w / 2, h / 2].Items.Add(new Item("Soda", "A Demon-Cola for a thirsty soul.", true, false));
            Grid[w - 1, 1].Items.Add(new Item("Pizza", "A dangerously hot specialty pie.", true, false));

            // NPCs in deeper spots
            Grid[w - 1, h - 1].NPCs.Add(new NPC("Soul Collector", new string[]
            {
                "Deeper you go, the hungrier they get...",
                "Deliver quickly. The Underworld does not tip.",
                "The exit is always just one more route away."
            }));

            Grid[1, 0].NPCs.Add(new NPC("Skeleton Clerk", new string[]
            {
                "You made it to the next route? Not bad, fish.",
                "Heard the cretins down here really LOVE Demon-Cola.",
                "If you get lost, just check that [MAP] I gave you."
            }));
        }

        // Stage 3: 10x10 – most deliveries + boss in far corner
        public void SetupStage3()
        {
            RequiredDeliveries = 4;
            hasBoss = true;

            int w = Width;
            int h = Height;

            // traps (still dangerous)
            foreach (Room r in Grid)
            {
                if (r.X == 0 && r.Y == 0) continue;

                if (rand.NextDouble() < 0.20)
                {
                    r.HasTrap = true;
                    r.TrapTriggered = false;
                }
            }

            // heavier enemy density
            foreach (Room r in Grid)
            {
                if (r.X == 0 && r.Y == 0) continue;

                double roll = rand.NextDouble();

                if (roll < 0.35)
                    r.Enemies.Add(new Enemy("Imp"));

                if (roll > 0.40 && roll < 0.65)
                    r.Enemies.Add(new Enemy("Goblin"));
            }

            // boss room in bottom-right corner
            Room bossRoom = Grid[w - 1, h - 1];
            bossRoom.Enemies.Add(new Enemy("Boss"));
            bossRoom.Description = "A massive chamber reeks of brimstone: The boss of Satan's Underground Pizza Joint stands before you.";

            // required delivery items spread around the map
            Grid[0, h - 1].Items.Add(new Item("Pizza", "A cursed family-size hellfire pizza.", true, false));
            Grid[w / 3, h / 3].Items.Add(new Item("Soda", "A carbonated brew fizzing with demonic energy.", true, false));
            Grid[2 * w / 3, h / 4].Items.Add(new Item("Pizza", "A double-topping nightmare special.", true, false));
            Grid[w / 2, 3 * h / 4].Items.Add(new Item("Soda", "Deliver this quickly before it totally melts.", true, false));

            // one NPC somewhere mid-way
            Grid[w / 2, h / 2].NPCs.Add(new NPC("Overworked Manager", new string[]
            {
                "If you survive this route, maybe I'll promote you from 'fish' to 'tadpole'.",
                "That thing waiting at the far end? Yeah, that's technically my boss.",
                "The more orders you deliver, the closer you get to your soul. Maybe.."
            }));
        }

        // Check if boss is dead (for final stage win condition)
        public bool IsBossDefeated()
        {
            if (!hasBoss) return true;

            foreach (Room r in Grid)
            {
                foreach (Enemy e in r.Enemies)
                {
                    if (e.Name.Equals("Boss", StringComparison.OrdinalIgnoreCase))
                        return false;
                }
            }
            return true;
        }

        //ensures the player cannot move outside the grid
        public Room MovePlayer(Player player, int newX, int newY)
        {
            if (newX < 0 || newX >= Grid.GetLength(0) ||
                newY < 0 || newY >= Grid.GetLength(1))
            {
                TW.WriteLine("You cannot move in that direction..");
                return GetCurrentRoom(player);
            }

            player.X = newX;
            player.Y = newY;

            return GetCurrentRoom(player);
        }
    }
}
