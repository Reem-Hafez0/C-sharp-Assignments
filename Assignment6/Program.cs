namespace Assignment6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //// Q1
            //int x=1 , y=2 ;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            //swap(ref x, ref y);
            //Console.WriteLine(x);
            //Console.WriteLine(y);

            //// Q2
            //int[] numbers = { 1, 2, 3 };
            //ModifyArray(numbers);
            //Console.WriteLine(numbers[0]);  // 99 
            //ReplaceArray(ref numbers);
            //Console.WriteLine(numbers[0]);  // 10

            //// Q3
            //int x = 3, y = 1, sumresult, subresult;
            //sumsub(x, y, out sumresult, out subresult);
            //Console.WriteLine($"sum = {sumresult}", sumresult);
            //Console.WriteLine($"sub = {subresult}", subresult);

            //// Q4
            //Console.Write("Enter a number: ");
            //int x = int.Parse(Console.ReadLine());
            //Console.WriteLine($"The sum of the digits of the number {x} is: " + sumnum(x));

            //// Q5
            //Console.WriteLine(IsPrime(5));

            //// Q6
            //int min = 0, max = 0;
            //int[] arr = { 1, 2, 3, 4, 5, 10, 7 };
            //MinMaxArray(arr,ref max,ref min);
            //Console.WriteLine("min = "+ min +" / max = "+ max);

            //// Q7
            //Console.WriteLine(fact(3));

            //// Q8
            //string str = "reem";
            //int position = 2;
            //char ch = 'm';
            //Console.WriteLine(ChangeChar(str,position,ch));
        }

        #region Q1
        //// Value type parameters store the actual data directly in memory.
        /// 
        /// Passing by value :-
        /// A copy of the value is passed to the function.
        /// Changes inside the function do not affect the original variable.
        public static void swap(int x, int y) 
        { 
            int temp=x;
            x=y;
            y=temp;
        }
        ///
        /// Passing by ref :-
        /// The memory address of the variable is passed.
        /// Changes inside the function affect the original variable.
        public static void swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }
        /// 
        #endregion

        #region Q2
        //// Reference type parameters store a reference(Address) to where the data in memory
        ///
        /// Passing by value :-
        /// A copy of the reference (not the object) is passed.
        /// You can modify the contents of the object, but not replace the original reference.
        public static void ModifyArray(int[] arr)
        {
            arr[0] = 99;                    
            arr = new int[] { 5, 5, 5 };   
        }
        /// 
        /// Passing by ref :-
        /// The reference itself is passed by reference.
        /// You can modify both the object’s content and the reference itself.
        static void ReplaceArray(ref int[] arr)
        {
            arr = new int[] { 10, 20, 30 };
        }
        /// 
        #endregion

        #region Q3
        public static void sumsub(int x, int y, out int sum, out int sub)
        {
            sum = x + y;   
            sub = x - y;
        }
        #endregion

        #region Q4
        public static int sumnum(int num)
        {
            int sum = 0;
            while (num != 0)
            {
                int digit = num % 10;
                sum += digit;
                num /= 10;
            }
            return sum;
        }
        #endregion

        #region Q5
        public static bool IsPrime(int num)
        {
            if ( num <=1 )
                return false;
            for( int i=2; i<=Math.Sqrt(num); i++)
            {
                if(num % i == 0 )
                    return false;
            }
            return true;
        }
        #endregion

        #region Q6
        public static void MinMaxArray(int[] arr, ref int max, ref int min)
        {
            min = arr[0];
            max = arr[0];
            for(int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                    max=arr[i];
                if (arr[i] < min)
                    min = arr[i];
            }
        }
        #endregion

        #region Q7
        public static int fact(int num)
        {
            int product = 1;
            for(int i = num; i > 1; i--)
            {
                product *= i;
            }
            return product; 
        }
        #endregion

        #region Q8
        public static string ChangeChar(string str, int position, char ch)
        {
            if(position<0 || position>= str.Length)
            {
                Console.WriteLine("invalid position");
                return str;
            }
            char[] chars = str.ToCharArray();
            chars[position] = ch;
            return new string(chars);
        }
        #endregion
    }
}
