using System.Data;
using System.Threading.Channels;

namespace Advanced_Session02;
class Program
{
    static void Main()
    {
        List<Product> Catalog = new()
        {
            new Product(){Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10},
            new Product(){Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25},
            new Product(){Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100},
            new Product(){Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50},
            new Product(){Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200},
            new Product(){Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80},
            new Product(){Id=7, Name="C# Book", Category="Books", Price=45, Stock=30},
            new Product(){Id=8, Name="Novel", Category="Books", Price=20, Stock=60},
            new Product(){Id=9, Name="Head Phones", Category="Electronics", Price=150, Stock=40},
            new Product(){Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15},
        };
        
        Product Constain = new Product() {Category= "Electronics" };
        List<Product> Result = Product.SearchProducts(Constain, Catalog, Delegates.Match);
        Console.WriteLine("------------------------Electronics---------------------------");
        foreach (var i in Result)
        {
            i.Summary();
        }
        Console.WriteLine("-------------------------Under $50-----------------------------");
        Constain.Category = null;
        Constain.Price = 50;
        Result = Product.SearchProducts(Constain, Catalog, Delegates.Match);
        foreach (var i in Result)
        {
            i.Summary();
        }
        Console.WriteLine("---------------------------In Stock-----------------------------");
        Constain.Price = 0;
        Constain.Stock = 1;
        Result = Product.SearchProducts(Constain, Catalog, Delegates.Match);
        foreach (var i in Result)
        {
            i.Summary();
        }
        Console.WriteLine("-------------------Clothing Under $100-----------------------");
        Constain.Category = "Clothing";
        Constain.Price = 100;
        Result = Product.SearchProducts(Constain, Catalog, Delegates.Match);
        foreach (var i in Result)
        {
            i.Summary();
        }
        Console.WriteLine("----------------------ShortReport---------------------------------");
        Product.PrintReport(Catalog, Delegates.ShortReport);
        Console.WriteLine("----------------------Detailed Report-----------------------------");
        Product.PrintReport(Catalog,Delegates.DetailedReport);
        Console.WriteLine("----------------------Summary List--------------------------------");
        Product.TransformProducts(Catalog,Delegates.SummaryList);
        Console.WriteLine("----------------------Price Label--------------------------------");
        Product.TransformProducts(Catalog, Delegates.PriceLabel);
        Console.WriteLine("----------------------Low-Stock Alert-----------------------------");
        Product.FilterProducts(Catalog, Delegates.Filter);
      

        //use func => when you need to retun data type and pass many parameters
        //use predicate => when you need to return bool and pass only one parameter
        //use action => when you do not need to return anything 
    }
}