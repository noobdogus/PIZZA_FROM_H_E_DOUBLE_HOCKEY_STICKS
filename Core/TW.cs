//class for typewriter effect for better text flow and timing capabilities

using System;
using PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core;
using System.Threading;

namespace PIZZA_FROM_H_E_DOUBLE_HOCKEY_STICKS.Core
{
    public static class TW
    {
        public static int Speed = 10;

        public static void Write(string text)
        {
            foreach (char c in text)
            {
                Console.Write(c);       //writes the character
                Thread.Sleep(Speed);    //delays for typewriter effect
            }
        }

        public static void WriteLine(string text = "")
        {
            Write(text);                //prints the text with the typewriter effect
            Console.WriteLine();        //finishes with a new line
        }
    }
}
