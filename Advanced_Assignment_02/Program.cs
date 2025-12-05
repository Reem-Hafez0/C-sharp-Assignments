using System.Collections;
using System.Security.Cryptography.X509Certificates;

namespace Advanced_Assignment_02
{
    class Program
    {
        public static void ReverseArray(ArrayList list)
        {
            int left = 0;
            int right = list.Count-1;
            while (left < right)
            {
                object temp = list[left];
                list[left] = list[right];
                list[right] = temp;
                left++;
                right--;
            }
        }

        public static List<int> GetEven(List<int> num)
        {
            List<int> Evens = new List<int>();
            foreach (int i in num)
            {
                if (i % 2 == 0)
                    Evens.Add(i);
            }
            return Evens;
        }

        public static List<int> CountGreater(int[] arr, int[] queries)
        {
            List<int> result = new List<int>();

            foreach (int x in queries)
            {
                int count = 0;

                foreach (int num in arr)
                {
                    if (num > x)
                        count++;
                }

                result.Add(count);
            }

            return result;
        }
        public static bool IsPalindrome(int[] arr)
        {
            int left = 0;
            int right = arr.Length - 1;

            while (left < right)
            {
                if (arr[left] != arr[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
        public static int[] RemoveDuplicates(int[] arr)
        {
            HashSet<int> set = new HashSet<int>();

            foreach (int x in arr)
                set.Add(x);

            return new List<int>(set).ToArray();
        }
        public static void RemoveOdd(ArrayList list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                int val = (int)list[i];

                if (val % 2 != 0)
                    list.RemoveAt(i);
            }
        }
        static void Main(string[] args)
        {
            //ArrayList list = new ArrayList() { 1,2,3,4,5 };
            //ReverseArray(list);
            //foreach(int item in list)
            //{
            //    Console.WriteLine($"{item}");
            //}

            //List<int> oldlist = new List<int>() { 1,2,3,4,5,6,7,8};
            //List<int> newlist = new List<int>();
            //newlist = GetEven(oldlist);
            //foreach (int item in newlist)
            //{
            //    Console.WriteLine($"{item}");
            //}

            //int[] arr = { 11, 5, 3 };
            //int[] queries = { 1, 5, 13 };
            //List<int> ans = CountGreater(arr, queries);
            //foreach (int item in ans)
            //{
            //    Console.WriteLine($"{item}");
            //}
        }
    }
}
