using System;

namespace Classes_Voirin_Eric
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create an instance of the Greetings class
            Greetings greetings = new Greetings();
            // Call the Welcome method to display a welcome message
            greetings.Welcome();
            // Ask the user for their name and read the input
            Console.WriteLine("What is your name adventurer?");
            // Store the user's input in a variable
            string userName = Console.ReadLine();
            // Call the Hello method with the user's name to display a personalized greeting
            greetings.Hello(userName);
        }
    }
   

}
