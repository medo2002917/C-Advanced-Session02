namespace Assignment11
{
    #region Product Model

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public double Price { get; set; }
        public int Stock { get; set; }
    }

    #endregion

    internal class Program
    {
        #region Task 01 - Smart Product Search

        // Func<Product, bool> is used because the filter takes a Product
        // and returns true or false.
        static List<Product> SearchProducts(List<Product> products,
                                            Func<Product, bool> filter)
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

        #endregion

        #region Task 03.1 - Print Reports

        // Action<Product> is used because printing does not return a value.
        static void PrintReport(List<Product> products, Action<Product> print)
        {
            foreach (Product product in products)
            {
                print(product);
            }
        }

        #endregion

        #region Task 03.2 - Transform Products

        // Func<Product, TResult> is used to transform a Product into a result.
        // The generic type allows the method to return different result types.
        static List<TResult> TransformProducts<TResult>(List<Product> products,
                                                         Func<Product, TResult> transform)
        {
            List<TResult> result = new List<TResult>();

            foreach (Product product in products)
            {
                result.Add(transform(product));
            }

            return result;
        }

        #endregion

        #region Task 03.3 - Filter Products

        // Predicate<Product> is used because it checks a condition
        // for one Product and returns a bool.
        static List<Product> FilterProducts(List<Product> products,
                                            Predicate<Product> condition)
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

        #endregion

        static void Main(string[] args)
        {
            #region Product Catalog

            List<Product> catalog = new List<Product>()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            #endregion

            #region Task 01 - Smart Product Search

            // Reuse the same print format for all four search results.
            Action<Product> printSearchResult = product =>
                Console.WriteLine($"{product.Name} - ${product.Price} (Stock: {product.Stock})");

            // Search 1: Electronics
            Console.WriteLine("--- Electronics ---");
            List<Product> electronics = SearchProducts(catalog,
                product => product.Category == "Electronics");
            PrintReport(electronics, printSearchResult);

            // Search 2: Products cheaper than $50
            Console.WriteLine("\n--- Under $50 ---");
            List<Product> under50 = SearchProducts(catalog,
                product => product.Price < 50);
            PrintReport(under50, printSearchResult);

            // Search 3: Products in stock
            Console.WriteLine("\n--- In Stock ---");
            List<Product> inStock = SearchProducts(catalog,
                product => product.Stock > 0);
            PrintReport(inStock, printSearchResult);

            // Search 4: Clothing products under $100
            Console.WriteLine("\n--- Clothing Under $100 ---");
            List<Product> clothing = SearchProducts(catalog,
                product => product.Category == "Clothing" && product.Price < 100);
            PrintReport(clothing, printSearchResult);

            #endregion

            #region Task 03.1 - Print Reports

            // Scenario 1: Short Report
            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog, product =>
                Console.WriteLine($"{product.Name} - ${product.Price}"));

            // Scenario 2: Detailed Report
            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog, product =>
                Console.WriteLine($"[{product.Category}] {product.Name} | Price: ${product.Price} | Stock: {product.Stock}"));

            #endregion

            #region Task 03.2 - Transform Products

            // Scenario 3: Summary List
            Console.WriteLine("\n--- Summary List ---");
            List<string> summaries = TransformProducts<string>(catalog,
                product => $"{product.Name} (${product.Price})");

            foreach (string summary in summaries)
            {
                Console.WriteLine(summary);
            }

            // Scenario 4: Price Labels
            Console.WriteLine("\n--- Price Labels ---");
            List<string> labels = TransformProducts<string>(catalog,
                product => product.Price > 100 ? "Expensive!" : "Affordable");

            for (int i = 0; i < catalog.Count; i++)
            {
                Console.WriteLine($"{catalog[i].Name}: {labels[i]}");
            }

            #endregion

            #region Task 03.3 - Filter Products

            // Scenario 5: Low-Stock Alert
            Console.WriteLine("\n--- Low-Stock Alert ---");
            List<Product> lowStock = FilterProducts(catalog,
                product => product.Stock < 20);

            foreach (Product product in lowStock)
            {
                Console.WriteLine($"[LOW STOCK] {product.Name}: only {product.Stock} left!");
            }

            #endregion
        }
    }
}
