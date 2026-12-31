using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_Session02
{
    public class Delegates
    {
        public static Func<Product, Product, bool> Match = (Constrain, product) => {
            if ((Constrain.Name == null || Constrain.Name == product.Name) && (Constrain.Category == null || Constrain.Category == product.Category) &&
            (Constrain.Id == 0 || Constrain.Id == product.Id) && (Constrain.Price == 0 || Constrain.Price > product.Price) &&
            (Constrain.Stock == 0 || Constrain.Stock <= product.Stock)) return true;
            return false;
        };

        public static Action<Product> ShortReport = (Product) => Console.WriteLine($"{Product.Name} - ${Product.Price}");
        public static Action<Product> DetailedReport = (Product) => Console.WriteLine($"[{Product.Category}] {Product.Name} | Price:${Product.Price} | Stock: {Product.Stock}");
        public static Func<Product, string> SummaryList = (product) => $"{product.Name} (${product.Price})";
        public static Func<Product, string> PriceLabel = (product) => {
            if (product.Price > 100) return $"{product.Name}: Expensive!";
            return $"{product.Name}: Affordable";
        };
        public static Predicate<int> Filter = (stock) =>
        {
            if (stock < 20) return true;
            return false;
        };
    }
}
