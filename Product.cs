using System;
using System.Collections.Generic;
using System.Text;

namespace Advanced_Session02
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
        
        public static List<Product> SearchProducts(Product Constrain,List<Product> Products,Func<Product, Product, bool> Match)
        {
            List<Product> Result=new();
            foreach(var i in Products)
            {
                if (Match(Constrain, i) == true) Result.Add(i);
            }
            return Result;
        }
        public void Summary()
        {
            Console.WriteLine($"{Name}-${Price}(Stock:{Stock})");
        }
        public static void PrintReport(List<Product>Products,Action<Product>Report)
        {
            foreach(var i in Products)
            {
                Report(i);
            }
        }
        public static void TransformProducts(List<Product>Products,Func<Product,string>Transform)
        {
            foreach (var i in Products)
            {
                Console.WriteLine(Transform(i));
            }
        }
        public static void FilterProducts(List<Product>Products,Predicate<int>Filter)
        {
            foreach (Product i in Products)
            {
                if (Filter(i.Stock)) { Console.WriteLine($"[LOW STOCK] {i.Name}: only {i.Stock} left!"); }
            }
        }

    }
}
