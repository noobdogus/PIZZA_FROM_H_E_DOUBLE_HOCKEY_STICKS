//file for generating environment

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;
using System.Collections.Generic;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public class Dungeon
    {
        public Room[,] Grid { get; }
        public int RequiredDeliveries = 2;
        private Random rand = new Random();

        //builds the dungeon grid 1 UI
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

        public void PlaceItemsAndEnemies()
        {

            //places items required for win condition in grid 1

            Grid[0, 2].Items.Add(new Item("Pizza", "A piping hot, delicious hellfire pizza.", true, false));
            Grid[1, 1].Items.Add(new Item("Soda", "A refreshing Demon-Cola.", true, false));

            //places enemies in grid 1

            Grid[0, 1].Enemies.Add(new Enemy("Imp"));
            Grid[2, 0].Enemies.Add(new Enemy("Imp"));
            Grid[1, 2].Enemies.Add(new Enemy("Goblin"));


            //places both NPCS in grid 1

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

            //places traps in grid 1 at 25% chance per square (procedural generation)

            foreach (Room r in Grid)
            {
                if (rand.NextDouble() < 0.25)
                {
                    r.HasTrap = true;
                    r.TrapTriggered = false;
                }
            }

            //ensures starting room never has trap for balance

            Grid[0, 0].HasTrap = false;
            Grid[0, 0].TrapTriggered = false;
        }

        //ensures the player cannot move outside grid 1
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
