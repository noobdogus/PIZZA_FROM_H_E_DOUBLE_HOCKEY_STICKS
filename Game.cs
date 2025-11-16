//GAME CLASS

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS
{
    public class Game
    {
        //first method plays background soundtrack as soon as game is ran

        //declare private field variables
        private Player player;
        private Dungeon dungeon;
        private Room currentRoom;

        public void Start()
        {
            //plays background soundtrack before anything else occurs

            AudioManager.PlayIntro("audio/intro.wav");

            //GAME DIALOGUE INTRO

            Console.Clear();
            TW.WriteLine("Welcome, User...   There's something I must ask you..");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("Where do you see yourself in 10 years?");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("Sorry, my apologies, User, wrong question.");
            TW.WriteLine("");
            TW.WriteLine("What is your name?");
            TW.WriteLine("");

            string name = Console.ReadLine();

            Console.Clear();

            //creates the Player

            player = new Player(name, 10, 0, 0);

            TW.WriteLine($"Ah! So what has you interested in the pizza delivery business, {player.Name}?");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("Huh? What do you mean you didn't come in for an interview?");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine($"Well {player.Name}, it says right here you signed up for an interview.");
            TW.WriteLine("I mean, there's your signature right there...");
            TW.WriteLine("");
            TW.WriteLine("*You look at a list of applicants he's holding, pointing at a signature line with your name written..*");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine(".....");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine($"I'm literally holding your résumé in my hands right now, {player.Name}.");
            TW.WriteLine("I really don't see how else you could've ended up here..");
            TW.WriteLine("");
            TW.WriteLine("*You look up from the table and outside the window in pure disbelief..*");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("What? You haven't looked around? We're in the Underworld, the resident Nine Circles of Hell.");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine($"Yes. We still deliver pizza in Hell, {player.Name}. People gotta eat pal.");
            TW.WriteLine("Can you please stop freaking out now? It's getting kind of annoying.");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("Whatever, I really don't care how you ended up here. We need a delivery guy/gal pretty much ASAP.");
            TW.WriteLine("My boss is going to kill me if I can't find someone soon, so are you in or are you out?");
            TW.WriteLine("");
            TW.WriteLine("[Answer YES/NO To Continue]");

            // YES/NO (both progress to next line and force user to play)

            while (true)
            {
                string choice = Console.ReadLine().Trim().ToLower();
                if (choice == "yes" || choice == "y" || choice == "no" || choice == "n")
                    break;

            TW.WriteLine("Please answer YES or NO.");
            }

            Console.Clear();

            TW.WriteLine($"Great! Welcome to the team, {player.Name}! Happy to have you aboard.");
            TW.WriteLine("");
            TW.WriteLine("*He hands you an employee t-shirt and hat that read: \"Satan's Underground Pizza Joint\"*");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("Are you ready for your first delivery? It shouldn't be too challenging..");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("Awesome! I'll provide you with a [MAP] you can view by entering the \"MAP\" command so you don't get lost.");
            TW.WriteLine("Remember to stay on high alert, fish. There are cretins out there who are fiending for just a bite of our pizza.");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("DO NOT, and I mean do not under any circumstances let one steal our product, or else ya fired.");
            TW.WriteLine("If you absolutely have to, you can use the \"FIGHT\" command to take care of one if you run into any problems..");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            TW.WriteLine("What do you mean you didn't want the job in the first place?");
            TW.WriteLine("You know what, how about you stop wasting my precious time and start delivering some pizza.");
            TW.WriteLine("Maybe if you deliver enough you can have your soul back...");
            TW.WriteLine("Maybe.");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            //ASCII DEMON FACE INTRO ART

            TW.WriteLine("");
            Console.WriteLine("");
            
            TW.WriteLine("⠠⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
            Console.WriteLine("⠀⠘⢷⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣴⣿");
            TW.WriteLine("⠀⠀⢸⣿⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⣿⣿");
            Console.WriteLine("⠀⠀⠀⣿⣿⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿");
            TW.WriteLine("⠀⠀⠀⣿⣿⣷⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿");
            Console.WriteLine("⠀⠀⠀⣿⣿⣿⣷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣀⣀⣀⣀⣀⣀⣀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⣿⣿⡿⣏⣿");
            TW.WriteLine("⠀⠀⠀⢻⣿⣿⣿⣿⣷⣦⣀⠀⠀⠀⠀⣀⣤⣴⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣶⣦⣄⣀⠀⠀⠀⣀⣼⣿⣿⣿⣿⣿⣾⡟⠃");
            Console.WriteLine("⠀⠀⠀⠸⣿⣿⣿⣿⣿⣿⣿⣿⣶⣤⣝⣛⡻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⣙⣭⣥⣶⣿⣿⣿⣿⣿⣿⣿⣿⡇");
            TW.WriteLine("⠀⠀⠀⠀⢻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿");
            Console.WriteLine("⠀⠀⠀⠀⠈⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡏⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡇⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠃");
            TW.WriteLine("⠀⠀⠀⠀⠀⢈⢿⣿⣿⣿⣿⣿⣿⣿⣿⢟⣼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣌⢿⣿⣿⣿⣿⣿⣿⣿⡿⢣");
            Console.WriteLine("⠀⠀⠀⠀⢠⣿⣦⣽⣛⣻⠿⠿⣟⣛⣵⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣭⣛⣛⣛⣛⣻⣭⣶⣿⣧");
            TW.WriteLine("⠀⠀⠀⠀⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡆");
            Console.WriteLine("⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡸⣿⡏⢿⣿⣿⣿⡟⣼⣿⢹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷");
            TW.WriteLine("⠀⠀⠀⢸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⠹⣿⡈⢿⣿⠟⢰⣿⢃⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿");
            Console.WriteLine("⠀⠀⠀⢸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡆⠹⣷⡀⠉⢠⣿⠏⣸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿");
            TW.WriteLine("⠀⠀⠀⠀⣿⣿⣿⣿⣯⣍⡛⠻⠿⢿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠀⣿⣷⣶⣿⡟⠀⢿⣿⣿⣿⣿⣿⣿⣿⠿⠿⠛⢋⣩⣵⣾⣿⣿⣿⡟");
            Console.WriteLine("⠀⠀⠀⠀⣿⣿⣜⢿⣿⣿⣿⣿⣶⣶⣤⣤⣤⣉⣉⣉⣁⣀⣠⣴⣿⣿⣿⣿⣿⣤⣄⣀⣀⣀⣠⣤⣤⣴⣶⣾⣿⣿⣿⣿⡿⢋⣾⣿⣇");
            TW.WriteLine("⠀⠀⠀⢰⣿⣿⣿⣷⣮⡝⠻⠿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠿⠟⠛⢩⣾⣿⣿⣿⡿⣄");
            Console.WriteLine("⠀⠀⢰⡏⠘⢿⣿⣿⣿⣇⠀⠀⠀⠀⠉⢭⣭⣽⡟⠛⠛⠛⠋⢁⣿⣿⣿⣿⣷⡈⠉⠉⠉⠉⢭⣭⣭⠵⠀⠀⠀⠀⠀⣼⣿⣿⣿⠟⠀⣽");
            TW.WriteLine("⠀⠀⠀⢿⣄⠀⠻⣿⣿⣿⣆⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⣿⣿⣿⣿⣿⣇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣼⣿⣿⡿⠃⢀⣾⡟");
            Console.WriteLine("⠀⠀⠀⠘⣿⣷⣤⣈⠛⠿⣿⣷⣦⣄⡀⠀⠀⠀⠀⠀⣀⣤⣾⡿⢸⣿⣿⣿⡇⢿⣷⣤⣀⡀⠀⠀⠀⢀⣀⣤⣶⣿⡿⠟⣉⣤⣴⣿⡿");
            TW.WriteLine("⠀⠀⠀⠀⠸⣿⣿⣿⣿⣷⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢃⣾⣿⣿⣿⣷⡈⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣾⣿⣿⣿⣿⡿⠁");
            Console.WriteLine("⠀⠀⠀⠀⠀⢹⣿⣭⡻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣾⣿⣿⣿⣿⣿⣷⣼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⣫⣶⣶⡇");
            TW.WriteLine("⠀⠀⠀⠀⠀⣸⣿⣿⡟⢈⣭⣟⣛⠿⠿⣿⣿⣿⠟⣩⣤⣬⣝⢿⣿⣿⣿⣿⣿⣿⣫⣥⣶⣌⠙⠿⡿⠿⠿⣛⣫⣭⣧⣄⢹⣿⣿⣇");
            Console.WriteLine("⠀⠀⠀⠀⠀⣿⣿⣿⣇⣿⣿⢛⣯⣟⢿⣶⣶⣶⡇⣿⣿⣿⣿⣾⣿⣿⣿⣿⣿⣷⣿⣿⣿⣿⢸⣿⣾⣿⢟⣯⣭⣝⢻⣿⣼⣿⣿⡿");
            TW.WriteLine("⠀⠀⠀⠀⠀⢸⣿⣿⣿⡿⣵⣿⣿⣿⣷⢹⣿⣿⣇⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⣸⣿⣿⡏⣾⣿⣿⣿⣧⡹⣿⣿⣿⠇");
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⢿⡿⢋⣾⣿⣿⣿⣿⠟⢈⢿⣿⣿⣷⣤⣉⠙⠿⣿⣿⣿⣿⣿⠿⠛⣉⣤⣾⣿⣿⡿⡁⠙⢿⣿⣿⣿⣿⣌⠻⡿");
            TW.WriteLine("⠀⠀⠀⠀⠀⢀⣨⣶⣿⣿⡿⢟⠋⠀⠀⢸⡎⠻⣿⣿⣿⣿⣿⣶⣮⣭⣿⣯⣵⣶⣿⣿⣿⣿⡿⢟⠱⡇⠀⠀⠈⣙⡻⠿⣿⣿⣦⣄⡀");
            Console.WriteLine("⠀⠀⠀⠀⠒⠛⠛⠉⣽⣶⣾⣿⣧⠀⠀⠈⠃⣿⣶⣶⢰⣮⡝⣛⣻⢿⣿⣿⢿⣛⡫⣵⣶⢲⣾⣿⠀⠃⠀⠀⣸⣿⣿⣿⣶⠂⠈⠉⠉");
            TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⣿⡄⠀⠀⠀⢿⡿⠁⠈⠛⠷⠿⠿⠿⠿⠿⠸⠿⠇⠛⠁⠀⢹⣿⠀⠀⠀⠀⠈⣿⣿⣿⢿⠃");
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⡇⠀⠀⠀⠘⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠋⠀⠀⠀⠀⠀⣾⣿⣿⡿");
            TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⣿⣿⡇⣠⣶⠀⠀⠀⠀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⡀⠀⠀⢰⣦⠀⠀⢠⣿⣿⣿⠃");
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⣿⣿⣿⡙⠇⣰⡇⢰⣿⡁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣽⣷⢀⣀⡜⢋⣶⣿⣿⣿⡏");
            TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢻⣿⣿⣿⣇⢿⠗⣿⣿⣷⡄⣴⣶⣴⡆⣶⡆⣶⣰⣶⡄⣾⣿⣿⡞⢿⣣⣿⣿⣿⣿");
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⢿⣿⣿⣿⣷⣧⡻⡿⢟⣣⣛⣣⠻⣃⡻⣣⣛⣣⣛⣡⣛⡻⡿⣱⣷⣿⣿⣿⣿⠃");
            TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠻⣿⣿⣿⣿⣷⣾⣿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⣿⣶⣿⣿⣿⣿⡿⠁");
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠻⢿⣿⣿⣭⣶⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣶⣶⣽⣿⣿⠟⠉");
            TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠁");
            Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠛⠿⠛⠋⠉⠁⠀⠀⠀⠀⠈⠉⠙⠛⠛⠋");
            TW.WriteLine("");
            Console.WriteLine("");
            TW.WriteLine("Welcome to—");
            TW.WriteLine("");
            Color.Red("   (PIZZA FROM H E DOUBLE HOCKEY STICKS)");
            TW.WriteLine("");
            TW.WriteLine("[Press Enter To Continue]");
            Console.ReadLine();

            Console.Clear();

            //begin actual game

            dungeon = new Dungeon(3, 3);
            dungeon.PlaceItemsAndEnemies();

            currentRoom = dungeon.GetCurrentRoom(player);
            currentRoom.Visited = true;

            //initial information shown to user upon start of game

            TW.WriteLine($"\nTime to deliver some pizza fish!");
            TW.WriteLine($"You have {player.Health} HP.\n");

            DisplayRoomInfo();
            RunGameLoop();
        }

        //game loop method
        private void RunGameLoop()
        {
            while (true)
            {
                TW.Write("\nEnter command (NORTH, SOUTH, EAST, WEST, PICKUP, FIGHT, TALK, LIST, EXAMINE <item>, DELIVER <item>, MAP, QUIT): ");
                string command = Console.ReadLine().Trim();

                //processes movement

                if (ProcessMovement(command)) continue;

                //pre parse death check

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
                    Color.Red("\nYou died in the Underworld. GAME OVER.");
                    Environment.Exit(0);
                }

                //runs normal commands

                CommandParser.ParseCommand(command, player, currentRoom, dungeon);

                //winning condition check

                if (player.DeliveredItems >= dungeon.RequiredDeliveries)
                {
                    Color.Green("\nYou successfully delivered all required product! CONGRATULATIONS, YOU BEAT -PIZZA FROM H E DOUBLE HOCKEY STICKS-!");
                                    
                    TW.WriteLine("⠠⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀");
                    Console.WriteLine("⠀⠘⢷⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣴⣿");
                    TW.WriteLine("⠀⠀⢸⣿⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⣿⣿");
                    Console.WriteLine("⠀⠀⠀⣿⣿⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿");
                    TW.WriteLine("⠀⠀⠀⣿⣿⣷⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣿⣿");
                    Console.WriteLine("⠀⠀⠀⣿⣿⣿⣷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣀⣀⣀⣀⣀⣀⣀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⣿⣿⡿⣏⣿");
                    TW.WriteLine("⠀⠀⠀⢻⣿⣿⣿⣿⣷⣦⣀⠀⠀⠀⠀⣀⣤⣴⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣶⣦⣄⣀⠀⠀⠀⣀⣼⣿⣿⣿⣿⣿⣾⡟⠃");
                    Console.WriteLine("⠀⠀⠀⠸⣿⣿⣿⣿⣿⣿⣿⣿⣶⣤⣝⣛⡻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⣙⣭⣥⣶⣿⣿⣿⣿⣿⣿⣿⣿⡇");
                    TW.WriteLine("⠀⠀⠀⠀⢻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿");
                    Console.WriteLine("⠀⠀⠀⠀⠈⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡏⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡇⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠃");
                    TW.WriteLine("⠀⠀⠀⠀⠀⢈⢿⣿⣿⣿⣿⣿⣿⣿⣿⢟⣼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣌⢿⣿⣿⣿⣿⣿⣿⣿⡿⢣");
                    Console.WriteLine("⠀⠀⠀⠀⢠⣿⣦⣽⣛⣻⠿⠿⣟⣛⣵⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣭⣛⣛⣛⣛⣻⣭⣶⣿⣧");
                    TW.WriteLine("⠀⠀⠀⠀⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡆");
                    Console.WriteLine("⠀⠀⠀⢰⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡸⣿⡏⢿⣿⣿⣿⡟⣼⣿⢹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷");
                    TW.WriteLine("⠀⠀⠀⢸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣧⠹⣿⡈⢿⣿⠟⢰⣿⢃⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿");
                    Console.WriteLine("⠀⠀⠀⢸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡆⠹⣷⡀⠉⢠⣿⠏⣸⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿");
                    TW.WriteLine("⠀⠀⠀⠀⣿⣿⣿⣿⣯⣍⡛⠻⠿⢿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠀⣿⣷⣶⣿⡟⠀⢿⣿⣿⣿⣿⣿⣿⣿⠿⠿⠛⢋⣩⣵⣾⣿⣿⣿⡟");
                    Console.WriteLine("⠀⠀⠀⠀⣿⣿⣜⢿⣿⣿⣿⣿⣶⣶⣤⣤⣤⣉⣉⣉⣁⣀⣠⣴⣿⣿⣿⣿⣿⣤⣄⣀⣀⣀⣠⣤⣤⣴⣶⣾⣿⣿⣿⣿⡿⢋⣾⣿⣇");
                    TW.WriteLine("⠀⠀⠀⢰⣿⣿⣿⣷⣮⡝⠻⠿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⠿⠟⠛⢩⣾⣿⣿⣿⡿⣄");
                    Console.WriteLine("⠀⠀⢰⡏⠘⢿⣿⣿⣿⣇⠀⠀⠀⠀⠉⢭⣭⣽⡟⠛⠛⠛⠋⢁⣿⣿⣿⣿⣷⡈⠉⠉⠉⠉⢭⣭⣭⠵⠀⠀⠀⠀⠀⣼⣿⣿⣿⠟⠀⣽");
                    TW.WriteLine("⠀⠀⠀⢿⣄⠀⠻⣿⣿⣿⣆⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⣿⣿⣿⣿⣿⣇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣼⣿⣿⡿⠃⢀⣾⡟");
                    Console.WriteLine("⠀⠀⠀⠘⣿⣷⣤⣈⠛⠿⣿⣷⣦⣄⡀⠀⠀⠀⠀⠀⣀⣤⣾⡿⢸⣿⣿⣿⡇⢿⣷⣤⣀⡀⠀⠀⠀⢀⣀⣤⣶⣿⡿⠟⣉⣤⣴⣿⡿");
                    TW.WriteLine("⠀⠀⠀⠀⠸⣿⣿⣿⣿⣷⣾⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢃⣾⣿⣿⣿⣷⡈⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣾⣿⣿⣿⣿⡿⠁");
                    Console.WriteLine("⠀⠀⠀⠀⠀⢹⣿⣭⡻⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣾⣿⣿⣿⣿⣿⣷⣼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⣫⣶⣶⡇");
                    TW.WriteLine("⠀⠀⠀⠀⠀⣸⣿⣿⡟⢈⣭⣟⣛⠿⠿⣿⣿⣿⠟⣩⣤⣬⣝⢿⣿⣿⣿⣿⣿⣿⣫⣥⣶⣌⠙⠿⡿⠿⠿⣛⣫⣭⣧⣄⢹⣿⣿⣇");
                    Console.WriteLine("⠀⠀⠀⠀⠀⣿⣿⣿⣇⣿⣿⢛⣯⣟⢿⣶⣶⣶⡇⣿⣿⣿⣿⣾⣿⣿⣿⣿⣿⣷⣿⣿⣿⣿⢸⣿⣾⣿⢟⣯⣭⣝⢻⣿⣼⣿⣿⡿");
                    TW.WriteLine("⠀⠀⠀⠀⠀⢸⣿⣿⣿⡿⣵⣿⣿⣿⣷⢹⣿⣿⣇⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⣸⣿⣿⡏⣾⣿⣿⣿⣧⡹⣿⣿⣿⠇");
                    Console.WriteLine("⠀⠀⠀⠀⠀⠀⢿⡿⢋⣾⣿⣿⣿⣿⠟⢈⢿⣿⣿⣷⣤⣉⠙⠿⣿⣿⣿⣿⣿⠿⠛⣉⣤⣾⣿⣿⡿⡁⠙⢿⣿⣿⣿⣿⣌⠻⡿");
                    TW.WriteLine("⠀⠀⠀⠀⠀⢀⣨⣶⣿⣿⡿⢟⠋⠀⠀⢸⡎⠻⣿⣿⣿⣿⣿⣶⣮⣭⣿⣯⣵⣶⣿⣿⣿⣿⡿⢟⠱⡇⠀⠀⠈⣙⡻⠿⣿⣿⣦⣄⡀");
                    Console.WriteLine("⠀⠀⠀⠀⠒⠛⠛⠉⣽⣶⣾⣿⣧⠀⠀⠈⠃⣿⣶⣶⢰⣮⡝⣛⣻⢿⣿⣿⢿⣛⡫⣵⣶⢲⣾⣿⠀⠃⠀⠀⣸⣿⣿⣿⣶⠂⠈⠉⠉");
                    TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⣿⡄⠀⠀⠀⢿⡿⠁⠈⠛⠷⠿⠿⠿⠿⠿⠸⠿⠇⠛⠁⠀⢹⣿⠀⠀⠀⠀⠈⣿⣿⣿⢿⠃");
                    Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⡇⠀⠀⠀⠘⠇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠋⠀⠀⠀⠀⠀⣾⣿⣿⡿");
                    TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⣿⣿⡇⣠⣶⠀⠀⠀⠀⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⡀⠀⠀⢰⣦⠀⠀⢠⣿⣿⣿⠃");
                    Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⣿⣿⣿⡙⠇⣰⡇⢰⣿⡁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣽⣷⢀⣀⡜⢋⣶⣿⣿⣿⡏");
                    TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢻⣿⣿⣿⣇⢿⠗⣿⣿⣷⡄⣴⣶⣴⡆⣶⡆⣶⣰⣶⡄⣾⣿⣿⡞⢿⣣⣿⣿⣿⣿");
                    Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⢿⣿⣿⣿⣷⣧⡻⡿⢟⣣⣛⣣⠻⣃⡻⣣⣛⣣⣛⣡⣛⡻⡿⣱⣷⣿⣿⣿⣿⠃");
                    TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠻⣿⣿⣿⣿⣷⣾⣿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⠿⣿⣶⣿⣿⣿⣿⡿⠁");
                    Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠻⢿⣿⣿⣭⣶⣶⣿⣿⣿⣿⣿⣿⣿⣿⣿⣷⣶⣶⣽⣿⣿⠟⠉");
                    TW.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠹⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡿⠁");
                    Console.WriteLine("⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠛⠿⠛⠋⠉⠁⠀⠀⠀⠀⠈⠉⠙⠛⠛⠋");
                    TW.WriteLine("");
                    Console.WriteLine("");
                    
                    Environment.Exit(0);
                }

                //post parse death check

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
                    Color.Red("\nYou died in the Underworld. GAME OVER.");
                    Environment.Exit(0);
                }
            }
        }

        private bool ProcessMovement(string command)
        {
            int newX = player.X, newY = player.Y;

            switch (command.ToLower())
            {
                case "north": newY--; break;
                case "south": newY++; break;
                case "east": newX++; break;
                case "west": newX--; break;
                default: return false;
            }

            currentRoom = dungeon.MovePlayer(player, newX, newY);
            currentRoom.Visited = true;

            DisplayRoomInfo();
            return true;
        }

        private void DisplayRoomInfo()
        {
            TW.WriteLine("\n________________________________");
            TW.WriteLine($"Location: ({currentRoom.X},{currentRoom.Y})");
            TW.WriteLine($"{currentRoom.Description}");

            //if NPC is present in room

            if (currentRoom.NPCs.Count > 0)
            {
                Color.Cyan($"You see {currentRoom.NPCs[0].Name} here..");
            }

            //if enemies are present in room

            if (currentRoom.Enemies.Count > 0)
            {
                Enemy e = currentRoom.Enemies[0];

                string danger = e.Name.ToLower() switch
                {
                    "imp" => "A spiteful imp snarls at you! He looks quite hungry...",
                    "goblin" => "A goblin wields a crude shank made of Underworld Rock!",
                    _ => $"A {e.Name} faces you!"
                };

                Color.Red($"Enemy spotted: {danger} (HP: {e.HP})");
            }

            //items 

            if (currentRoom.Items.Count > 0)
            {
                Item item = currentRoom.Items[0];

                string shine = item.Name.ToLower() switch
                {
                    "pizza" => "The pizza glows beneath your feet, you have a strong urge to deliver it...",
                    "soda" => "A Demon-Cola can fizzes on the ground..",
                    "demon shard" => "The shard pulses with energy.",
                    _ => "Something lies here."
                };

                Color.Yellow($"Item found: {item.Name} — {shine}");
            }

            //traps with currentRoom.TrapTriggered which ensures traps cannot trigger multiple times.

            if (currentRoom.HasTrap)
            {
                if (!currentRoom.TrapTriggered)
                {
                    Color.Red("A trap snaps beneath your feet!");
                    Color.Red("You lost 5 HP!");
                    player.Health -= 5;

                    currentRoom.TrapTriggered = true;
                }
                else
                {
                    Color.Magenta("You see the remains of a spring-trap.");
                }
            }
            else if (currentRoom.TrapTriggered)
            {
                Color.Magenta("You see the remains of a spring-trap.");
            }

            //user hud

            TW.WriteLine($"HP: {player.Health}    Delivered: {player.DeliveredItems}/{dungeon.RequiredDeliveries}");
            TW.WriteLine("________________________________\n");
        }

        //displays the primitive 3x3 minimap UI

        public static void PrintMap(Dungeon dungeon, Player player)
        {
            TW.WriteLine("\n< SEWER DUNGEON MAP >");

            for (int y = 0; y < 3; y++)
            {
                for (int x = 0; x < 3; x++)
                {
                    Room r = dungeon.Grid[x, y];

                    if (player.X == x && player.Y == y)
                        TW.Write("[ P ]");                  //write player location square as P
                    else if (!r.Visited)
                        TW.Write("[ ? ]");                  //write unexplored square as ?
                    else
                        TW.Write("[   ]");                  //write explored square as nothing
                }
                TW.WriteLine();
            }
        }
    }
}
