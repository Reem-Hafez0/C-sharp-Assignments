namespace Advanced_Assignment_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numbers = { 5, 2, 9, 1, 6 };
            //BubbleSort.OptimizedBubbleSort(numbers);
            //Console.WriteLine(string.Join(", ", numbers));

            //string[] names = { "Sara", "Ali", "Ziad", "Basma" };
            //BubbleSort.OptimizedBubbleSort(names);
            //Console.WriteLine(string.Join(", ", names));

            Range<int> r1 = new Range<int>(10, 20);

            Console.WriteLine(r1.IsInRange(15));  // True
            Console.WriteLine(r1.IsInRange(5));   // False

            Console.WriteLine("Length = " + r1.Length()); // 10
        }
    }
}
