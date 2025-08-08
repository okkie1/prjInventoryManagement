using System.Collections.Generic;
using System.Linq;

namespace prjInventoryManagement
{
    public static class ProductListExtensions
    {
       
        public static int TotalValue(this List<Product> products)
        {
            return products.Sum(p => p.Quantity * p.Price);
        }// calculates the total value of all products in the list by multiplying quantity and price for each product and summing them up.


        public static List<Product> LowStock(this List<Product> products, int threshold = 5)
        {
            return products.Where(p => p.Quantity < threshold).ToList();
        }// filters the list of products to find those with a quantity below a specified threshold (default is 5) and returns them as a new list.

    }
}

