using System;

class Program
{
    static void Main(string[] args)
    {
        Chatbot bot = new Chatbot();

        bot.Start();

        while (true)
        {
            Console.Write("\nYou: ");
            string input = Console.ReadLine();

            bot.ProcessInput(input);
        }
    }
}