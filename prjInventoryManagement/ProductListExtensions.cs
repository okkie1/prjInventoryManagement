using System.Collections.Generic;
using System.Linq;

namespace prjInventoryManagement
{
    public static class ProductListExtensions
    {
       
        public static int TotalValue(this List<Product> products)
        {
            return products.Sum(p => p.Quantity * p.Price);
        }

       
        public static List<Product> LowStock(this List<Product> products, int threshold = 5)
        {
            return products.Where(p => p.Quantity < threshold).ToList();
        }

    }
}

