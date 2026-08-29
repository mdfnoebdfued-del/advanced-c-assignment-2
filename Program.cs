using advanced_c__assignment_2.classes;

namespace advanced_c__assignment_2
{

    internal class Program
    {
        static void Main(string[] args)
        { 
            List<Product> catalog = new List<Product>()  
            {
                new Product{Id=1,Name="laptop",category="Electronics",Price=1200,stock=10},
                new Product{Id=2,Name="phone",category="Electronics",Price=800,stock=25},
                new Product{Id=3,Name="T-shirt",category="Clothing",Price=30,stock=100},
                new Product{Id=4,Name="jeans",category="Clothing",Price=60,stock=50},
                new Product{Id=5,Name="choco",category="food",Price=5,stock=200},
                new Product{Id=6,Name="rice",category="food",Price=15,stock=80},
                new Product{Id=7,Name="c#",category="books",Price=45,stock=30},
                new Product{Id=8,Name="Cpp",category="books",Price=20,stock=60},
                new Product{Id=9,Name="Headphone",category="Electronics",Price=150,stock=40},
                new Product{Id=10,Name="jacket",category="Clothes",Price=120,stock=15},
            };
            // searchProduct method
            // Func<Product, bool> is used because the condition returns true or false.
            Func<Product, bool> cloth = p => p.category == "Clothing" && p.Price < 100;
            Func<Product, bool> ele = p => p.category == "Electronics";
            Func<Product, bool> stock = p => p.stock > 0;
            Func<Product, bool> price = p => p.Price < 50;
            Console.WriteLine("-----Electronics----");
            List<Product> result = Product.searchProducts(catalog, cloth);
            foreach (Product p in result)
            {
                Console.WriteLine(p.Name+p.Price+"(stock:"+p.stock+")");
            }

            // print_report method
            //Action<Product> act = p => Console.WriteLine($"{p.Name} - ${p.Price}");
            //Product.printReport(catalog, act);
            Console.WriteLine("---Short report---");
            Product.printReport(catalog, p =>
            Console.WriteLine($"{p.Name} - ${p.Price}")
        );
            Console.WriteLine();

            Console.WriteLine("---detalied report---");
            Product.printReport(catalog, p =>
    Console.WriteLine(
        $"[{p.category}] {p.Name} | Price: ${p.Price} | Stock: {p.stock}"
    )
);
            Console.WriteLine();
            // transformproduct

            List<string> summary = Product.TransformProducts(
    catalog,
    p => $"{p.Name} (${p.Price})"
);
            // filterproduct
            // Predicate<Product> is used to check whether a product satisfies a condition.
            List<Product> result2= Product.filterProduct(catalog,p=>p.stock < 20);
            Console.WriteLine("---Low stock alert---");
            foreach(Product p in result2)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.stock} left!");
            }



        }
    }
}
