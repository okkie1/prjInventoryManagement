using System;
using System.Collections.Generic;

namespace prjInventoryManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Quantity = 10, Price = 800 },
                new Product { Id = 2, Name = "Mouse", Quantity = 3, Price = 20 },
                new Product { Id = 3, Name = "Keyboard", Quantity = 2, Price = 30 },
                new Product { Id = 4, Name = "Monitor", Quantity = 7, Price = 150 }
            };

            
            var total = products.TotalValue();
            var lowStockProducts = products.LowStock(); 

            Console.WriteLine($"Total value: {total}");
            Console.WriteLine("Low stock products:");
            foreach (var product in lowStockProducts)
            {
                Console.WriteLine($"{product.Name} (Quantity: {product.Quantity})");
            }

            var productInfo = products.Select(p => new { p.Name, p.Price });

            Console.WriteLine("Product names and prices:");
            foreach (var info in productInfo)
            {
                Console.WriteLine($"Name: {info.Name}, Price: {info.Price}");
            }

        }
    }
}

