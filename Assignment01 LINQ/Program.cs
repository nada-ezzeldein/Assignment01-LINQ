namespace Assignment01_LINQ
{
    public class Order {
        public int OrderID { get; set; }
        public decimal Total { get; set; }
        public DateTime OrderDate { get; set; }

    }


    public class Customer
    {
        public string CustomerID { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string Country { get; set; } = "";
        public List<Order> Orders { get; set; } = new();
    }

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
        public override string ToString() =>
            $"{ProductID} - {ProductName} ({Category}) ${UnitPrice} stock:{UnitsInStock}";
    }

    public static class ListGenerator
    {
        public static List<Product> ProductList = new()
    {
        new() { ProductID = 1,  ProductName = "Fish",         Category = "Seafood",      UnitPrice = 18m,  UnitsInStock = 39 },
        new() { ProductID = 2,  ProductName = "Sopeit",       Category = "Seafood",   UnitPrice = 19m,  UnitsInStock = 17 },
        new() { ProductID = 3,  ProductName = "Soia Sauce",   Category = "Food",      UnitPrice = 10m,  UnitsInStock = 13 },
        new() { ProductID = 4,  ProductName = "Turkey",       Category = "Food",      UnitPrice = 31m,  UnitsInStock = 31 },
        new() { ProductID = 5,  ProductName = "Chips",        Category = "Food",      UnitPrice = 6m,   UnitsInStock = 24 },
        new() { ProductID = 6,  ProductName = "Bride",        Category = "Produce",   UnitPrice = 23.25m, UnitsInStock = 35 },
        new() { ProductID = 7,  ProductName = "Apples",       Category = "Fruites",   UnitPrice = 263.5m, UnitsInStock = 17 },
        new() { ProductID = 8,  ProductName = "Strawberries", Category = "Fruites",   UnitPrice = 123.79m, UnitsInStock = 0 },
        new() { ProductID = 9,  ProductName = "Bananas",      Category = "Fruites",   UnitPrice = 97m,  UnitsInStock = 29 },
        new() { ProductID = 10, ProductName = "Oranges",      Category = "Fruites",   UnitPrice = 62.5m, UnitsInStock = 42 },
        new() { ProductID = 18, ProductName = "Pizza",        Category = "Fast Food", UnitPrice = 81m,  UnitsInStock = 40 },
        new() { ProductID = 20, ProductName = "Pasta",        Category = "Fast Food", UnitPrice = 17.45m, UnitsInStock = 29 },
    };

        public static List<Customer> CustomerList = new()
    {
        new() { CustomerID = "ALFKI", CompanyName = "Amazon", Country = "Germany",
                Orders = new() { new() { OrderID = 1, Total = 800m }, new() { OrderID = 2, Total = 450m } } },
        new() { CustomerID = "ANATR", CompanyName = "Noun",        Country = "Egypt",
                Orders = new() { new() { OrderID = 3, Total = 320m } } },
        new() { CustomerID = "BLAUS", CompanyName = "Karfour", Country = "Germany",
                Orders = new() { new() { OrderID = 4, Total = 1500m } } },
        new() { CustomerID = "BONAP", CompanyName = "Bon app'",            Country = "France",
                Orders = new() { new() { OrderID = 5, Total = 99m } } },
    };
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            #endregion



            #region Q1
            //var seafoodProducts = ListGenerator.ProductList
            //.Where(p => p.Category == "Seafood");

            //foreach (var p in seafoodProducts)
            //{
            //    Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice}");
            //}
            #endregion

            #region Q2
            //var productNames = ListGenerator.ProductList
            //.Select(p => p.ProductName);
            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion

            #region Q3
            //var sortedProducts = ListGenerator.ProductList
            // .OrderBy(p => p.UnitPrice);
            //foreach (var p in sortedProducts)
            //{
            //    Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice}");
            //}
            #endregion

            #region Q4
            // var products = ListGenerator.ProductList
            //.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            // foreach (var p in products)
            // {
            //     Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice}");
            // }
            #endregion

            #region Q5
            //var products = ListGenerator.ProductList
            //.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice}");
            //}
            #endregion

            #region Q6
            //var products = ListGenerator.ProductList
            //.Select(p => new
            // {
            //  Name = p.ProductName,
            //  Price = p.UnitPrice,
            //  StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //     });
            //     foreach (var p in products)
            //     {
            //    Console.WriteLine($"Name: {p.Name}, Price: {p.Price}, Status: {p.StockStatus}");
            //     }
            #endregion

            #region Q7
            //var products = ListGenerator.ProductList
            // .Select((p, index) => new
            //     {
            //      Position = index + 1,
            //      Name = p.ProductName
            //         });
            //         foreach (var p in products)
            //     {
            //    Console.WriteLine($"{p.Position}. {p.Name}");
            //          }
            #endregion

            #region Q8
            //var products = ListGenerator.ProductList
            //  .OrderBy(p => p.Category)
            //  .ThenByDescending(p => p.UnitPrice);
            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            //}
            #endregion

            #region Q9
            //var products = ListGenerator.ProductList
            //.Where(p => p.Category == "Beverages")
            //.OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.ProductName} - Stock: {p.UnitsInStock}");
            //}
            #endregion

            #region Q10
            //var orders =
            //  from c in ListGenerator.CustomerList
            //  from o in c.Orders
            //  where o.OrderDate.Year >= 1997
            //  select new
            // {
            //   c.CustomerID,
            //   o.OrderDate
            // };

            //foreach (var o in orders)
            //{
            //    Console.WriteLine($"CustomerID: {o.CustomerID}, OrderDate: {o.OrderDate:d}");
            //}
            #endregion

            #region Q11
            //var products = ListGenerator.ProductList
            //  .Select((p, index) => new
            //     {
            //   Position = index + 1,
            //     ProductName = p.ProductName
            //    });
            //foreach (var p in products)
            //{
            //    Console.WriteLine($"{p.Position}. {p.ProductName}");
            //}
            #endregion

            #region Q12
            //string[] Arr = {
            //  "aPPLE", "AbAcUs", "bRaNcH",
            //     "BlUeBeRrY", "ClOvEr", "cHeRry"
            //        };

            //var sortedWords = Arr
            // .OrderBy(w => w.Length)
            //     .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion

            #region Q13
            //string[] Arr = {
            //  "aPPLE", "AbAcUs", "bRaNcH",
            //  "BlUeBeRrY", "ClOvEr", "cHeRry"
            //    };
            //  var result = Arr
            //  .Where(w => w.Length > 1 &&
            //    char.ToLower(w[1]) == 'i')
            //    .Reverse();

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion

        }
    }
}
