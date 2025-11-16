//command parser (commands that affect player, room, and dungeon)

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;


namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public static class CommandParser
    {
        public static void ParseCommand(string command, Player player, Room room, Dungeon dungeon)
        {
            if (player.Health <= 0)
            {
                TW.WriteLine("You are dead and can no longer move.. :[ ");
                return;
            }

            string[] parts = command.Split(' ', 2);
            string action = parts[0].ToLower();
            string target = parts.Length > 1 ? parts[1] : "";

            switch (action)
            {
                //pickup command

                case "pickup":
                    player.PickupItems(room);
                    break;

                //list command

                case "list":
                    player.Inventory.ListItems();
                    break;

                //examine command

                case "examine":
                    if (string.IsNullOrEmpty(target))
                    {
                        TW.WriteLine("Examine what..?");
                        return;
                    }

                    Item item = player.Inventory.Find(target);
                    if (item != null) item.Examine();
                    else TW.WriteLine("You do not have that item..");
                    break;

                //deliver command (only delivers items if player.x and player.y are each 0, otherwise displays first message)

                case "deliver":
                    if (player.X != 0 || player.Y != 0)
                    {
                        TW.WriteLine("You can only deliver items at the Delivery Hub (0,0)..");
                        break;
                    }

                    if (target == "")
                    {
                        TW.WriteLine("Deliver what..?");
                        break;
                    }

                    if (player.Inventory.Deliver(target))
                    {
                        player.DeliveredItems++;
                        TW.WriteLine($"You successfully delivered the {target}!");
                    }
                    else
                    {
                        TW.WriteLine("You cannot deliver that item..");
                    }
                    break;

                //fight command

                case "fight":
                    if (room.Enemies.Count == 0)
                    {
                        TW.WriteLine("There is nothing here to fight..");
                        break;
                    }

                    Enemy e = room.Enemies[0];

                    TW.WriteLine($"\nYou engage the {e.Name}!!");

                    Random rng = new Random();

                    //runs while loop until enemy or player health = 0 

                    while (!e.IsDead && player.Health > 0)
                    {
                        //Player dmg calculator

                        int crit = rng.Next(100);
                        int dmg = (crit < 10) ? 6 : 3;             //(10% crit chance)

                        e.HP -= dmg;
                        TW.WriteLine(crit < 15
                            ? $"CRITICAL HIT!!! You dealt {dmg} damage!.."
                            : $"You dealt {dmg} damage..");

                        if (e.IsDead)
                        {
                            TW.WriteLine($"The {e.Name} has been defeated...");
                            room.Enemies.Remove(e);

                            if (e.DropsLoot())
                            {
                                var loot = new Item("Demon Shard", "A glowing soul fragment.", false, false);
                                room.Items.Add(loot);
                                TW.WriteLine("The enemy dropped a DEMON SHARD..");
                            }
                            break;
                        }

                        //Enemy counterattack 

                        int hitChance = rng.Next(100);
                        if (hitChance < 80)
                        {
                            player.Health -= e.Damage;
                            TW.WriteLine($"The {e.Name} hit you for {e.Damage} damage!");
                        }
                        else
                        {
                            TW.WriteLine($"The {e.Name} missed.");
                        }

                        if (player.Health <= 0)
                        {
                            TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⢀⡠⠤⠄⠠⠤⢄⡀");
                            Console.WriteLine("⠀⠀⠀⠀⠀⢀⠞⠁⠀⠀⠀⠀⠀⠀⠈⠳⡀");
                            TW.WriteLine("⠀⠀⠀⠀⠀⡎⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢱");
                            Console.WriteLine("⠀⠀⠀⠀⠀⡇⢠⣴⣶⣦⠀⠀⣴⣶⣦⡄⢸");
                            TW.WriteLine("⠀⠀⠀⠀⠀⢱⠸⣿⣿⡿⠀⠀⢿⣿⣿⠇⡜");
                            Console.WriteLine("⠀⠀⠀⠀⠀⠀⡇⠈⠉⠀⣾⣷⡀⠉⠁⢰⠁");
                            TW.WriteLine("⠀⡴⡖⠲⡀⠀⠣⡄⠀⠀⠉⠉⠁⠀⢀⠜⠀⢀⠴⡒⢦");
                            Console.WriteLine("⡠⠓⠋⠀⠳⢄⡀⠸⠄⣂⣃⣘⣘⡠⠃⢀⡠⠞⠀⠙⠚⢄");
                            TW.WriteLine("⢧⡀⣀⡤⣀⡀⠈⠑⠲⠤⣀⣀⠤⠖⠊⠁⢀⣀⠤⣀⢀⡼");
                            Console.WriteLine("⠀⠀⠀⠀⠀⠈⢑⡢⢄⣀⠀⠉⠒⠤⢔⡊⠁");
                            TW.WriteLine("⡴⠊⠒⠦⠖⠋⠁⠀⣀⠤⠛⠒⠤⣀⠀⠈⠑⠒⠤⢚⠑⢦");
                            Console.WriteLine("⠳⡞⠀⠀⡠⠔⠊⠁⠀⠀⠀⠀⠀⠀⠈⠑⠢⣄⠀⠀⢓⠞");
                            TW.WriteLine("⠀⠧⣀⣠⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⣄⣀⠼");
                            Console.WriteLine("");
                            Color.Red("\nYou were defeated in battle... GAME OVER.");
                            Environment.Exit(0);
                        }
                    }
                    break;

                //talk command

                case "talk":
                if (room.NPCs.Count == 0)
                {
                    TW.WriteLine("There is no one to talk to..");
                    break;
                }

                NPC npcTalk = room.NPCs[0];

                //NPC Dialogue print

                TW.WriteLine($"{npcTalk.Name} says: \"{npcTalk.GetRandomLine()}\"");

                //singular oppertunity for healing for game balance

                int healed = npcTalk.TryHealPlayer();

                if (healed > 0)
                {
                    player.Health += healed;
                    TW.WriteLine($"{npcTalk.Name} offers you aid.");
                    TW.WriteLine($"You are HEALED for {healed} HP!");
                }
                else
                {
                    TW.WriteLine($"{npcTalk.Name} has nothing more to give right now..");
                }

                    break;

                //map command

                case "map":
                    Game.PrintMap(dungeon, player);
                    break;

                //quit command

                case "quit":
                    Environment.Exit(0);
                    break;

                //else

                default:
                    TW.WriteLine("Unknown command.");
                    break;
            }
        }
    }
}
