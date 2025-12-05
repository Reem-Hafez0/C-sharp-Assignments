using System.Linq.Expressions;
using System.Xml.Linq;
using static LinQ1.ListGenerator;

namespace LinQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {
         
            #region ElementOperators

            #region 1) First product with zero stock
            //var firstOutOfStock = ProductList
            //                       .First(p => p.UnitsInStock == 0);
            //Console.WriteLine(firstOutOfStock);
            #endregion

            #region 2) First product with price > 1000 OR null
            //var highPrice = ProductList
            //                .FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(highPrice);
            #endregion

            #region 3) Second number greater than 5
            //int[] values = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var second = values.Where(v => v > 5)
            //                   .OrderBy(v => v)
            //                   .Skip(1)
            //                   .First();
            //Console.WriteLine(second);
            #endregion

            #endregion


            #region AggregateOps

            #region 1) Count of odd numbers
            //int[] nums = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var oddCount = nums.Count(x => (x & 1) == 1);
            //Console.WriteLine(oddCount);
            #endregion

            #region 2) Customers with number of orders
            //var custWithOrders = CustomerList
            //                     .Select(c => new { c.CustomerName, Orders = c.Orders.Count });
            //foreach (var c in custWithOrders) Console.WriteLine(c);
            #endregion

            #region 3) Categories with number of products
            //var catCounts = ProductList
            //                .GroupBy(p => p.Category)
            //                .Select(g => new { Category = g.Key, Count = g.Count() });
            //foreach (var g in catCounts) Console.WriteLine(g);
            #endregion

            #region 4) Sum of array
            //int[] items = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var sum = items.Aggregate((acc, nxt) => acc + nxt);
            //Console.WriteLine(sum);
            #endregion

            #region 5) Total characters in dictionary file
            string[] dictionary = File.ReadAllLines("dictionary_english.txt");
            //var totalChars = dictionary.Sum(w => w.Length);
            //Console.WriteLine(totalChars);
            #endregion

            #region 6) Shortest word length
            //var shortest = dictionary.Min(w => w.Length);
            //Console.WriteLine(shortest);
            #endregion

            #region 7) Longest word length
            //var longest = dictionary.Max(w => w.Length);
            //Console.WriteLine(longest);
            #endregion

            #region 8) Average word length
            //var avgLen = dictionary.Average(w => w.Length);
            //Console.WriteLine(avgLen);
            #endregion

            #region 9) Total units in stock per category
            //var stockTotals = ProductList
            //                  .GroupBy(p => p.Category)
            //                  .Select(g => new { g.Key, Total = g.Sum(p => p.UnitsInStock) });
            //foreach (var x in stockTotals) Console.WriteLine(x);
            #endregion

            #region 10) Cheapest price in each category
            //var cheap = ProductList
            //            .GroupBy(p => p.Category)
            //            .Select(g => new { g.Key, Cheapest = g.Min(p => p.UnitPrice) });
            //foreach (var x in cheap) Console.WriteLine(x);
            #endregion

            #region 11) Products with cheapest price in each category
            //var cheapestProducts =
            //    from p in ProductList
            //    group p by p.Category into grp
            //    let minP = grp.Min(v => v.UnitPrice)
            //    from item in grp
            //    where item.UnitPrice == minP
            //    select new { item.Category, item.ProductName, item.UnitPrice };

            //foreach (var item in cheapestProducts) Console.WriteLine(item);
            #endregion

            #region 12) Most expensive price per category
            //var maxPrices = ProductList
            //                .GroupBy(p => p.Category)
            //                .Select(g => new { g.Key, MaxPrice = g.Max(p => p.UnitPrice) });
            //foreach (var m in maxPrices) Console.WriteLine(m);
            #endregion

            #region 13) Products with max price in each category
            //var maxProducts =
            //    from p in ProductList
            //    group p by p.Category into grp
            //    let mx = grp.Max(v => v.UnitPrice)
            //    from item in grp
            //    where item.UnitPrice == mx
            //    select item;

            //foreach (var x in maxProducts) Console.WriteLine(x);
            #endregion

            #region 14) Average price per category
            //var avgPrices = ProductList
            //                .GroupBy(p => p.Category)
            //                .Select(g => new { g.Key, Avg = g.Average(p => p.UnitPrice) });
            //foreach (var a in avgPrices) Console.WriteLine(a);
            #endregion

            #endregion


            #region OrderingOps

            #region 1) Sort products by name
            //var orderedByName = ProductList.OrderBy(p => p.ProductName);
            //foreach (var p in orderedByName) Console.WriteLine(p);
            #endregion

            #region 2) Case-insensitive word sort
            //string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sorted = arr.OrderBy(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var s in sorted) Console.WriteLine(s);
            #endregion

            #region 3) Products sorted by stock descending
            //var sortedStock = ProductList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var p in sortedStock) Console.WriteLine(p);
            #endregion

            #region 4) Sort digits by length then alphabetically
            //string[] digits = { "zero","one","two","three","four","five","six","seven","eight","nine" };
            //var sortedDigits = digits.OrderBy(d => d.Length)
            //                         .ThenBy(d => d);
            //foreach (var d in sortedDigits) Console.Write(d + " ");
            #endregion

            #endregion


            #region TransformationOps

            #region 1) Return product names
            //var names = ProductList.Select(p => p.ProductName);
            //foreach (var n in names) Console.WriteLine(n);
            #endregion

            #region 2) Uppercase/Lowercase pairs
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var pairs = words.Select(w => new { Lower = w.ToLower(), Upper = w.ToUpper() });
            //foreach (var p in pairs) Console.WriteLine(p);
            #endregion

            #region 3) Select some product properties
            //var props = ProductList.Select(p => new { p.ProductID, p.ProductName, Price = p.UnitPrice });
            //foreach (var p in props) Console.WriteLine(p);
            #endregion

            #region 4) Number equals its index?
            //int[] numsA = { 5,4,1,3,9,8,6,7,2,0 };
            //var check = numsA.Select((v, i) => $"{v}: {(v == i)}");
            //foreach (var c in check) Console.WriteLine(c);
            #endregion

            #region 5) Pairs where a < b
            //int[] A = { 0,2,4,5,6,8,9 };
            //int[] B = { 1,3,5,7,8 };
            //var pairsAB = A.SelectMany(a => B.Where(b => a < b),
            //                           (a, b) => $"{a} < {b}");
            //foreach (var p in pairsAB) Console.WriteLine(p);
            #endregion

            #region 6) Select orders < 500
            //var smallOrders = CustomerList.SelectMany(c => c.Orders.Where(o => o.Total < 500));
            //foreach (var s in smallOrders) Console.WriteLine(s);
            #endregion

            #region 7) Select orders from 1998+
            var recentOrders =
                CustomerList.SelectMany(c => c.Orders.Where(o => o.OrderDate >= new DateTime(1998, 1, 1)));

            foreach (var ord in recentOrders)
                Console.WriteLine(ord);
            #endregion

            #endregion
        }
    }
}
