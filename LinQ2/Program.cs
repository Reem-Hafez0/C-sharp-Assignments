using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Xml.Linq;
using static LinQ2.ListGenerators;

namespace LinQ2
{
    class AnagramComparer : IEqualityComparer<string>
    {
        public bool Equals(string? first, string? second)
        {
            if (first is null || second is null)
                return false;

            var sortedA = string.Concat(first.OrderBy(c => c));
            var sortedB = string.Concat(second.OrderBy(c => c));

            return sortedA == sortedB;
        }

        public int GetHashCode([DisallowNull] string value)
        {
            var normalized = new string(value.OrderBy(c => c).ToArray());
            return normalized.GetHashCode();
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
    
            #region Set Operators

            #region 1) Distinct category names
            //var distinctCategories = ProductList
            //                         .Select(p => p.Category)
            //                         .Distinct();

            //foreach (var cat in distinctCategories)
            //    Console.WriteLine(cat);
            #endregion

            #region 2) Unique first letters from products + customers
            //var initials = ProductList.Select(p => p.ProductName[0])
            //               .Union(CustomerList.Select(c => c.CustomerName[0]));

            //foreach (var x in initials) Console.WriteLine(x);
            #endregion

            #region 3) First letters appearing in BOTH product & customer names
            //var mutualLetters =
            //    ProductList.Select(p => p.ProductName[0])
            //    .Intersect(CustomerList.Select(c => c.CustomerName[0]));

            //foreach (var ch in mutualLetters) Console.WriteLine(ch);
            #endregion

            #region 4) Letters in product names NOT found in customer names
            //var diffLetters =
            //    ProductList.Select(p => p.ProductName[0])
            //    .Except(CustomerList.Select(c => c.CustomerName[0]));

            //foreach (var v in diffLetters) Console.WriteLine(v);
            #endregion

            #region 5) Last 3 characters of product & customer names
            //var tail3 =
            //    ProductList.Select(p => p.ProductName[^3..])
            //               .Concat(CustomerList.Select(c => c.CustomerName[^3..]));

            //foreach (var part in tail3) Console.WriteLine(part);
            #endregion

            #endregion



            #region Quantifiers

            string[] dict = File.ReadAllLines("dictionary_english.txt");

            #region 1) Any word contains “ei”?
            //var containsEi = dict.Any(w => w.Contains("ei"));
            //Console.WriteLine(containsEi);
            #endregion

            #region 2) Categories with AT LEAST one out-of-stock product
            //var categoriesWithMissing =
            //    from p in ProductList
            //    group p by p.Category into grp
            //    where grp.Any(x => x.UnitsInStock == 0)
            //    select new { grp.Key, Items = grp };

            //foreach (var item in categoriesWithMissing)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var x in item.Items) Console.WriteLine("  " + x);
            //}
            #endregion

            #region 3) Categories where ALL products are in stock
            //var fullyAvailable =
            //    from p in ProductList
            //    group p by p.Category into grp
            //    where grp.All(x => x.UnitsInStock > 0)
            //    select new { grp.Key, Items = grp };

            //foreach (var item in fullyAvailable)
            //{
            //    Console.WriteLine(item.Key);
            //    foreach (var x in item.Items) Console.WriteLine("  " + x);
            //}
            #endregion

            #endregion



            #region Grouping Operators

            #region 1) Group numbers by remainder when divided by 5
            //var numbers = Enumerable.Range(0, 16).ToList();
            //var grouped =
            //    numbers.GroupBy(n => n % 5)
            //           .Select(g => new { g.Key, Values = g });

            //foreach (var grp in grouped)
            //{
            //    Console.WriteLine($"Remainder {grp.Key}:");
            //    foreach (var n in grp.Values) Console.WriteLine("  " + n);
            //}
            #endregion

            #region 2) Group words by first letter (dictionary)
            //var wordGroups =
            //    dict.GroupBy(w => w[0])
            //        .Select(g => new { g.Key, Words = g });

            //foreach (var grp in wordGroups)
            //{
            //    Console.WriteLine($"Words starting with '{grp.Key}':");
            //    foreach (var w in grp.Words) Console.WriteLine("  " + w);
            //}
            #endregion

            #region 3) Group anagrams using custom comparer
            string[] data = { "from", "salt", "earn", "last", "near", "form" };

            var anaGroups = data
                            .GroupBy(s => s, new AnagramComparer())
                            .Select(g => new { Word = g.Key, Group = g });

            foreach (var cluster in anaGroups)
            {
                foreach (var w in cluster.Group)
                    Console.WriteLine(w);

                Console.WriteLine("-----");
            }
            #endregion

            #endregion
        }
    }
}
