using System;
using OOPSConcepts;
using CSharp_Snippets_Practice.Demos;

namespace CSharp_Snippets_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("     C# SNIPPETS & PRACTICE CONSOLE APP           ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Hello World Demo");
                Console.WriteLine("2. 4 Pillars of OOP Demo");
                Console.WriteLine("3. SOLID Principles Demo");
                Console.WriteLine("0. Exit");
                Console.WriteLine("==================================================");
                Console.Write("Select an option (0-3): ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        HelloWorldDemo.Run();
                        break;
                    case "2":
                        OopsDemo.Run();
                        break;
                    case "3":
                        SolidPrinciplesDemo.Run();
                        break;
                    case "0":
                        Console.WriteLine("Exiting application. Good luck with your C# practice!");
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }
        }
    }
}
