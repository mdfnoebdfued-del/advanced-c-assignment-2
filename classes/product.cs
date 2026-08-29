using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace advanced_c__assignment_2.classes
{
    public  class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string category { get; set; }
        public double Price { get; set; }
        public int stock { get; set; }
         public static List<Product> searchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (Product pro in products)
            {
                if (filter(pro))
                {
                    result.Add(pro);
                }
            }
            return result;
        }
        public static void printReport(List<Product>products,Action<Product> a)
        {
            foreach(Product p in products)
            {
                a(p);
            }
        }
        public static List<T> TransformProducts<T>(
    List<Product> products,
    Func<Product, T> func)
        {
            List<T> result = new List<T>();

            foreach (Product product in products)
            {
                result.Add(func(product));
            }

            return result;
        }
        public static List<Product> filterProduct(List<Product> products, Predicate<Product> filter)
        {
            List<Product> result= new List<Product>();
            foreach(Product p in products)
            {
                if (filter(p))
                {
                    result.Add(p);
                }
            }
            return result;

        }
    }
}
        
    
