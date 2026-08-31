namespace Advanced_C__2
{
    internal class Program
    {

        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public double Price { get; set; }
            public int Stock { get; set; }
        }

        static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }

        static void PrintReport(List<Product> products, Action<Product> action)
        {
            foreach (Product product in products)
            {
                action(product);
            }
        }

        static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
        {
            List<string> result = new List<string>();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }

        static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new List<Product>();

            foreach (Product product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }

            return result;
        }




        static void Main(string[] args)
        {

            #region Task 01 

            List<Product> catalog = new()
{
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
    new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
};

            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");

            var cheapProducts = SearchProducts(catalog, p => p.Price < 50);

            var inStock = SearchProducts(catalog, p => p.Stock > 0);

            var clothingUnder100 = SearchProducts(
    catalog,
    p => p.Category == "Clothing" && p.Price < 100
);
            Console.WriteLine("Electronics:");
            foreach (var product in electronics)
            {
                Console.WriteLine(product.Name);
            }


            Console.WriteLine("\nProducts cheaper than $50:");

            foreach (var product in cheapProducts)
            {
                Console.WriteLine($"{product.Name} - ${product.Price}");
            }

            Console.WriteLine("\nProducts in stock:");

            foreach (var product in inStock)
            {
                Console.WriteLine($"{product.Name} - Stock: {product.Stock}");
            }

            Console.WriteLine("\nClothing under $100:");

            foreach (var product in clothingUnder100)
            {
                Console.WriteLine($"{product.Name} - ${product.Price}");
            }


            #endregion


            #region T02 

            Console.WriteLine("\nShort Report:");

            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));


            Console.WriteLine("\nDetailed Report:");

            PrintReport(catalog, p =>
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}")
            );



            Console.WriteLine("\nSummary List:");

            var summary = TransformProducts(
                catalog,
                p => $"{p.Name} (${p.Price})"
            );

            foreach (var item in summary)
            {
                Console.WriteLine(item);
            }



            Console.WriteLine("\nPrice Label:");

            var priceLabels = TransformProducts(
                catalog,
                p => p.Price > 100 ? "Expensive!" : "Affordable"
            );

            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {priceLabels[i]}");
            }



            Console.WriteLine("\nLow-Stock Alert:");

            var lowStockProducts = FilterProducts(
                catalog,
                p => p.Stock < 20
            );

            foreach (var product in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            }







            #endregion




        }
    }
}
