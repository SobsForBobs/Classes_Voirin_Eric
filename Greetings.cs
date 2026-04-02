using System;
using System.Collections.Generic;
using System.Text;

namespace Classes_Voirin_Eric
{
    class Greetings
    {
        /// <summary>
        /// 
        /// </summary>
        public void Welcome()
            {
            // This method displays a welcome message to the user
            Console.WriteLine("Welcome Lone Adventurer, enjoy your stay.");
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="name"></param>
        public void Hello(string name)
        {
            // This method takes a name as a parameter and displays a personalized greeting
            Console.WriteLine($"{name}, we appreciate you joining our little gathering.");
        }
    }
}
