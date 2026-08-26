using System;
using OOPSConcepts;
using CSharp_Snippets_Practice.Demos;
// using Microsoft.AspNetCore.Builder;
// using Microsoft.AspNetCore.Http;
// using Microsoft.Extensions.DependencyInjection;

namespace CSharp_Snippets_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // REGISTER SERVICES HERE
            // This tells the app: "Whenever a class asks for ILoggerService, give it a ConsoleLoggerService"
            builder.Services.AddScoped<ILoggerService, ConsoleLoggerService>();
            builder.Services.AddScoped<ProductService>(); // Registering the client class itself
            builder.Services.AddTransient<IMyService, MyService>();
            builder.Services.AddScoped<IMyService, MyService>();
            builder.Services.AddSingleton<IMyService, MyService>();

            var app = builder.Build();

            app.MapPost("/products", (string name, ProductService productService) =>
            {
                productService.CreateProduct(name);
                return Results.Ok();
            });
            while (true)
            {
                SafeClearConsole();
                Console.WriteLine("==================================================");
                Console.WriteLine("     C# SNIPPETS & PRACTICE CONSOLE APP           ");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Hello World Demo");
                Console.WriteLine("2. 4 Pillars of OOP Demo");
                Console.WriteLine("3. SOLID Principles Demo");
                Console.WriteLine("4. Dependency Injection Demo");
                Console.WriteLine("0. Exit");
                Console.WriteLine("==================================================");
                Console.Write("Select an option (0-4): ");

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
                    case "4":
                        DependencyInjectionDemo.Run(app.Services);
                        break;
                    case "0":
                        Console.WriteLine("Exiting application. Good luck with your C# practice!");
                        return;
                    default:
                        Console.WriteLine("Invalid selection. Please try again.");
                        break;
                }

                SafeWaitForKey();
            }
        }

        private static void SafeClearConsole()
        {
            try
            {
                if (!Console.IsOutputRedirected && !Console.IsInputRedirected)
                {
                    Console.Clear();
                }
            }
            catch (System.IO.IOException)
            {
                // Ignore when output/input handle is invalid
            }
        }

        private static void SafeWaitForKey()
        {
            Console.WriteLine("\nPress any key to return to the main menu...");
            try
            {
                if (!Console.IsInputRedirected)
                {
                    Console.ReadKey();
                }
            }
            catch (System.IO.IOException)
            {
                // Ignore when input handle is invalid
            }
        }
    }
}
