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
            };//List to allow us to have a array of different id and prodicts in each array also aloows to search up by int name or string name.

            
            var total = products.TotalValue();//calls the method
            var lowStockProducts = products.LowStock(); //calls the method

            Console.WriteLine($"Total value: {total}");
            Console.WriteLine("Low stock products:");
            foreach (var product in lowStockProducts)
            {
                Console.WriteLine($"{product.Name} (Quantity: {product.Quantity})");
            }//goes thru all the things and compares it to lowstockproduct to make sure it meets the requirements

            var productInfo = products.Select(p => new { p.Name, p.Price , p.Id, p.Quantity }); //Linq to select the product name and price and id and quantity

            Console.WriteLine("Product names and prices:");
            foreach (var info in productInfo)//Linq for the code
            {
                Console.WriteLine($"Id: {info.Id}, Name: {info.Name}, Price: {info.Price}, Quantity: {info.Quantity}");
            }

        }
    }
}

