//file for adding 8 colors to text for additive immersion

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;


namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public static class Color
    {
        public static void Red(string text)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void Yellow(string text)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void Green(string text)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void Cyan(string text)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void Magenta(string text)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void Blue(string text)
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void White(string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            TW.WriteLine(text);
            Console.ResetColor();
        }

        public static void Gray(string text)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            TW.WriteLine(text);
            Console.ResetColor();
        }
    }
}
