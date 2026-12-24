using LINQ.DataSources;
namespace LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            var seafood = Source.ProductList.Where(p => p.Category == "Seafood");

            foreach (var p in seafood)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Q2
            var names = Source.ProductList.Select(p => p.ProductName);

            foreach (var name in names)
            {
                Console.WriteLine(name);
            }
            #endregion

            #region Q3
            var sortedByPrice = Source.ProductList.OrderBy(p => p.UnitPrice);

            foreach (var p in sortedByPrice)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Q4
            var between10And30 = Source.ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in between10And30)
            {
                Console.WriteLine(p);
            }
            #endregion

            #region Q5
            var condiments = Source.ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Spices & Condiments");

            foreach (var p in condiments)
            {
                Console.WriteLine(p);
            }
            #endregion

            #region Q6
            var productsStatus = Source.ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in productsStatus)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q7
            var numberedNames = Source.ProductList.Select((p, i) => $"{i + 1}. {p.ProductName}");

            foreach (var item in numberedNames)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q8
            var sortedByCategory = Source.ProductList.OrderBy(p => p.Category)
                                                     .ThenByDescending(p => p.UnitPrice);

            foreach (var p in sortedByCategory)
            {
                Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            }
            #endregion

            #region Q9
            var beverages = Source.ProductList.Where(p => p.Category == "Beverages")
                                              .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in beverages)
            {
                Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            }
            #endregion


            #region Q10
            var orders = from c in Source.CustomerList
                         from o in c.Orders
                         where o.OrderDate.Year >= 1997
                         select new
                         {
                             c.CustomerID,
                             o.OrderDate
                         };

            foreach (var item in orders)
            {
                Console.WriteLine($"{item.CustomerID} - {item.OrderDate:d}");
            }
            #endregion

            #region Q11
            var positions = Source.ProductList.Select((p, i) => new
            {
                Position = i + 1,
                p.ProductName
            });

            foreach (var item in positions)
            {
                Console.WriteLine(item);
            }
            #endregion

            #region Q12
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = Arr.OrderBy(w => w.Length)
                                 .ThenBy(w => w.ToLower());

            foreach (var word in sortedWords)
            {
                Console.WriteLine(word);
            }
            #endregion

            #region Q13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var reversedDigits = digits.Where(d => d[1] == 'i')
                                       .Reverse()
                                       .ToList();

            foreach (var digit in reversedDigits)
            {
                Console.WriteLine(digit);
            }
            #endregion

        }
    }
}
