using System;
using Microsoft.AspNetCore.Mvc;

namespace CSharp_Snippets_Practice.Demos
{
    public interface ILoggerService
    {
        void Log(string message);
    }

    public class ConsoleLoggerService : ILoggerService
    {
        public void Log(string message)
        {
            Console.WriteLine($"[LOG]: {message}");
        }
    }

    public class ProductService
    {
        private readonly ILoggerService _logger;

        // The DI container automatically injects the registered ILoggerService here
        public ProductService(ILoggerService logger)
        {
            _logger = logger;
        }

        public void CreateProduct(string productName)
        {
            // Business logic here
            _logger.Log($"Product '{productName}' created successfully.");
        }
    }

    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        [HttpPost]
        public IActionResult Create(string name, [FromServices] ProductService productService)
        {
            productService.CreateProduct(name);
            return Ok();
        }
    }

    public interface IMyService
    {
        Guid InstanceId { get; }
        void DoWork();
    }

    public class MyService : IMyService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();

        public void DoWork()
        {
            Console.WriteLine($"[MyService ID: {InstanceId}] Service operation completed.");
        }
    }

    public class DependencyInjectionDemo
    {
        public static void Run(IServiceProvider serviceProvider)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("    DEPENDENCY INJECTION DEMO           ");
            Console.WriteLine("========================================");

            using (var scope = serviceProvider.CreateScope())
            {
                var productService = scope.ServiceProvider.GetRequiredService<ProductService>();
                var myService = scope.ServiceProvider.GetRequiredService<IMyService>();

                productService.CreateProduct("Gaming Laptop");
                myService.DoWork();
            }
            Console.WriteLine();
        }
    }
}
